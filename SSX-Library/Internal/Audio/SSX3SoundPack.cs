using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO.Hashing;
using System.Text.Json;
using SSXLibrary.Internal.BIG;
using SSXLibrary.Internal.Utilities;
using SSXLibrary.Internal.Utilities.StreamExtensions;

namespace SSXLibrary.Internal.Audio;

internal static class SSX3SoundPack
{
    private static readonly EnumerationOptions _caseInsensitiveRecursive = new()
    {
        RecurseSubdirectories = true,
        MatchCasing = MatchCasing.CaseInsensitive
    };

    private static readonly ParallelOptions _coreCountOptions = new()
    {
        MaxDegreeOfParallelism = Environment.ProcessorCount
    };

    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true
    };

    public static async Task Extract(string bigFile, string extractionFolder, string sxAudioToolsFolder)
    {
        if (!File.Exists(bigFile))
        {
            throw new FileNotFoundException($"Big file not found: {bigFile}");
        }
        AudioTools.AudioToolsPath = sxAudioToolsFolder;
        if (!AudioTools.IsAudioToolsFolderValid())
        {
            throw new FileNotFoundException($"sx_2002.exe not found in audio tools: {sxAudioToolsFolder}");
        }
        if (!Directory.Exists(extractionFolder))
        {
            Directory.CreateDirectory(extractionFolder);
        }
        else if (Directory.EnumerateFileSystemEntries(extractionFolder).Any())
        {
            throw new InvalidOperationException($"Extraction folder is not empty: {extractionFolder}. Please use an empty folder.");
        }
        if (OperatingSystem.IsLinux() && !AudioTools.IsWineInstalled())
        {
            throw new Exception("Wine is not installed on your linux machine");
        }

        var cacheFolder = Path.Combine(extractionFolder, "_ssxlib_cache");
        var headerFolder = Path.Combine(cacheFolder, "headers");
        var dataFolder = Path.Combine(cacheFolder, "data");
        var musicFolder = Path.Combine(cacheFolder, "music");
        Directory.CreateDirectory(cacheFolder);
        Directory.CreateDirectory(headerFolder);
        Directory.CreateDirectory(dataFolder);
        Directory.CreateDirectory(musicFolder);

        // Extract the big file to the data folder.
        // Extract the header big into the header folder.
        // Keep the header .big in the data folder, under its original name and path, so Build can create it again.
        BIGF4.Extract(bigFile, dataFolder);
        var headerBig = Directory.GetFiles(dataFolder, "*.big", _caseInsensitiveRecursive);
        if (headerBig.Length != 1)
        {
            throw new Exception("More than one or no BIG header file was found in the extracted BIG file.");
        }
        BIGF4.Extract(headerBig[0], headerFolder);

        // Split every DAT into .mus files.
        var dataFiles = Directory.GetFiles(dataFolder, "*.DAT", _caseInsensitiveRecursive);
        var musFiles = new ConcurrentBag<string>();
        await Parallel.ForEachAsync(dataFiles, _coreCountOptions, (dat, ct) =>
        {
            foreach (var mus in SplitDatToMus(dat, cacheFolder))
            {
                musFiles.Add(mus);
            }
            return ValueTask.CompletedTask;
        });

        // Confirm there are no duplicate WAV file names.
        var duplicateWavNames = musFiles.Select(WavFileName)
            .GroupBy(name => name)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
            .ToList();
        if (duplicateWavNames.Count > 0)
        {
            throw new InvalidOperationException($"Duplicate WAV names: {string.Join(", ", duplicateWavNames)}, Please report.");
        }

        // Convert every .mus to .wav and hash the result, grouped by the folder each DAT's .mus files are in.
        var hashesByFolder = new ConcurrentDictionary<string, ConcurrentDictionary<string, ulong>>();
        await Parallel.ForEachAsync(musFiles, _coreCountOptions, async (mus, ct) =>
        {
            string wav = Path.Combine(extractionFolder, WavFileName(mus));

            using Process p = AudioTools.MusToWav(mus, wav)
                ?? throw new InvalidOperationException($"Could not start sx_2002 for {mus}");
            await p.WaitForExitAsync(ct);
            if (p.ExitCode != 0)
            {
                throw new Exception($"sx_2002 exited with {p.ExitCode} on {mus}");
            }

            var folderHashes = hashesByFolder.GetOrAdd(Path.GetDirectoryName(mus)!, _ => new ConcurrentDictionary<string, ulong>());
            folderHashes[Path.GetFileName(wav)] = XxHash64.HashToUInt64(await File.ReadAllBytesAsync(wav, ct));
        });

        // Save one JSON per DAT folder, keyed by each WAV's file name.
        foreach (var (folder, hashes) in hashesByFolder)
        {
            string json = JsonSerializer.Serialize(new Dictionary<string, ulong>(hashes), _jsonOptions);
            File.WriteAllText(Path.Combine(folder, "wav-hashes.json"), json);
        }
    }

    /// <summary>
    /// The WAV file name for a .mus file, [datFilename]_[musFilename].wav. The DAT is the folder the .mus sits in.
    /// </summary>
    private static string WavFileName(string musPath)
    {
        string datName = Path.GetFileName(Path.GetDirectoryName(musPath)!);
        return $"{datName}_{Path.GetFileNameWithoutExtension(musPath)}.wav";
    }

    /// <summary>
    /// Splits a DAT file into its SCHl streams and writes each stream as a numbered .mus file.
    /// </summary>
    /// <param name="datPath">Path to a DAT file.</param>
    /// <param name="cachePath">The _ssxlib_cache folder, containing the data and music folders.</param>
    /// <returns>The paths of the .mus files written,</returns>
    private static List<string> SplitDatToMus(string datPath, string cachePath)
    {
        var dataFolder = Path.Combine(cachePath, "data");
        var musicFolder = Path.Combine(cachePath, "music");

        // Mirror the DAT's place under the data folder, e.g. data/Sub/x.DAT -> music/Sub/x/000.mus
        string relativePath = Path.GetRelativePath(dataFolder, datPath);
        string musicDir = Path.Combine(musicFolder,
            Path.GetDirectoryName(relativePath) ?? "",
            Path.GetFileNameWithoutExtension(relativePath));
        Directory.CreateDirectory(musicDir);

        var musFiles = new List<string>();
        using Stream stream = File.OpenRead(datPath);

        var offsets = new List<long>();
        long found;
        while ((found = ByteConv.FindBytePattern(stream, "SCHl"u8.ToArray())) != -1)
        {
            offsets.Add(found);
        }
        
        // Write each SCHl stream, from its offset up to the next one (or end of file),
        // as a numbered .mus file.
        for (int i = 0; i < offsets.Count; i++)
        {
            long end = i + 1 < offsets.Count ? offsets[i + 1] : stream.Length;
            stream.Position = offsets[i];
            byte[] data = stream.ReadBytes((int)(end - offsets[i]));

            string musPath = Path.Combine(musicDir, $"{i:000}.mus");
            File.WriteAllBytes(musPath, data);
            musFiles.Add(musPath);
        }
        return musFiles;
    }

    /// <summary>
    /// Rebuilds a DAT from the numbered .mus files in its music folder, then updates the offsets in its header to match.
    /// </summary>
    /// <param name="datPath">Path to a DAT file to replace.</param>
    /// <param name="cachePath">The _ssxlib_cache folder, containing the data, headers and music folders.</param>
    private static void UpdateDat(string datPath, string cachePath)
    {
        var dataFolder = Path.Combine(cachePath, "data");
        var headerFolder = Path.Combine(cachePath, "headers");
        var musicFolder = Path.Combine(cachePath, "music");

        // Mirror the DAT's place under the data folder, the same way SplitDatToMus does.
        string relativePath = Path.GetRelativePath(dataFolder, datPath);
        string musicDir = Path.Combine(musicFolder,
            Path.GetDirectoryName(relativePath) ?? "",
            Path.GetFileNameWithoutExtension(relativePath));
        string headerPath = Path.Combine(headerFolder, Path.ChangeExtension(relativePath, ".hdr"));

        var hdr = new HDR();
        hdr.Load(headerPath);

        // Sort by the number in the name.
        var musPaths = Directory.GetFiles(musicDir, "*.mus")
            .OrderBy(path => int.Parse(Path.GetFileNameWithoutExtension(path)))
            .ToList();
        if (musPaths.Count != hdr.FileHeaders.Count)
        {
            throw new InvalidDataException($"Found {musPaths.Count} .mus files for {datPath}, but its header has {hdr.FileHeaders.Count} entries.");
        }

        // Write the new DAT and header to temp files, then move them into place, so that a failure
        // part way through leaves the original DAT and header untouched.
        string tempDat = datPath + ".tmp";
        string tempHdr = headerPath + ".tmp";
        try
        {
            int alignment = 0x100 * (hdr.AligmentSize + 1);
            var offsets = new List<int>();

            // The block closes the DAT, so it is free to move.
            using (Stream datStream = File.Create(tempDat))
            {
                foreach (string musPath in musPaths)
                {
                    // Each stream starts on an alignment boundary. AlignBy only moves the position,
                    // so the gap is zero-filled when the next write goes past it.
                    datStream.AlignBy(alignment);
                    offsets.Add((int)(datStream.Position / alignment));

                    using Stream musStream = File.OpenRead(musPath);
                    musStream.CopyTo(datStream);
                }
            }

            for (int i = 0; i < offsets.Count; i++)
            {
                var fileHeader = hdr.FileHeaders[i];
                fileHeader.Offset = offsets[i];
                hdr.FileHeaders[i] = fileHeader;
            }
            hdr.Save(tempHdr);

            File.Move(tempDat, datPath, true);
            File.Move(tempHdr, headerPath, true);
        }
        finally
        {
            File.Delete(tempDat);
            File.Delete(tempHdr);
        }
    }

    public static async Task Build(string folderToBuild, string bigFileOutput, string sxAudioToolsFolder)
    {
        if (!Directory.Exists(folderToBuild))
        {
            throw new DirectoryNotFoundException($"Folder to build not found: {folderToBuild}");
        }
        AudioTools.AudioToolsPath = sxAudioToolsFolder;
        if (!AudioTools.IsAudioToolsFolderValid())
        {
            throw new FileNotFoundException($"sx_2002.exe not found in audio tools: {sxAudioToolsFolder}");
        }
        if (OperatingSystem.IsLinux() && !AudioTools.IsWineInstalled())
        {
            throw new Exception("Wine is not installed on your linux machine");
        }

        var cacheFolder = Path.Combine(folderToBuild, "_ssxlib_cache");
        var headerFolder = Path.Combine(cacheFolder, "headers");
        var dataFolder = Path.Combine(cacheFolder, "data");
        var musicFolder = Path.Combine(cacheFolder, "music");
        if (!Directory.Exists(cacheFolder))
        {
            throw new DirectoryNotFoundException($"Cache folder not found: {cacheFolder}");
        }
        if (!Directory.Exists(headerFolder))
        {
            throw new DirectoryNotFoundException($"Header folder not found: {headerFolder}");
        }
        if (!Directory.Exists(dataFolder))
        {
            throw new DirectoryNotFoundException($"Data folder not found: {dataFolder}");
        }
        if (!Directory.Exists(musicFolder))
        {
            throw new DirectoryNotFoundException($"Music folder not found: {musicFolder}");
        }

        // For each music folder. Check the wav-hashes.json.
        // For each key in the wav-hashes, check that the wav file's hash matches.
        // If one of them doesnt match, then add the file path to musFilesChanged to be reconverted
        // and add it's folder to musicFoldersChanged so that the DAT can be updated.
        var musFilesChanged = new List<(string WavPath, string MusPath, ulong Hash)>();
        var musicFoldersChanged = new HashSet<string>();
        foreach (var hashFile in Directory.GetFiles(musicFolder, "wav-hashes.json", SearchOption.AllDirectories))
        {
            var musicDir = Path.GetDirectoryName(hashFile)!;
            var datName = Path.GetFileName(musicDir);
            var hashes = JsonSerializer.Deserialize<Dictionary<string, ulong>>(File.ReadAllText(hashFile))!;
            foreach (var (wavName, expectedHash) in hashes)
            {
                var wavPath = Path.Combine(folderToBuild, wavName);
                if (!File.Exists(wavPath))
                {
                    throw new FileNotFoundException($"WAV file not found: {wavPath}");
                    // It's ok to not check for extra wav files, they'll be ignored
                    // since they wont affect the build.
                }
                var actualHash = XxHash64.HashToUInt64(File.ReadAllBytes(wavPath));
                if (actualHash != expectedHash)
                {
                    // The WAV name is [datName]_[musName].wav, so the mus name is the part after the DAT name.
                    string musName = Path.GetFileNameWithoutExtension(wavName)[(datName.Length + 1)..] + ".mus";
                    musFilesChanged.Add((wavPath, Path.Combine(musicDir, musName), actualHash));
                    musicFoldersChanged.Add(musicDir);
                }
            }
        }

        // Convert the WAVs that changed back to .mus files.
        await Parallel.ForEachAsync(musFilesChanged, _coreCountOptions, async (entry, ct) =>
        {
            using Process p = AudioTools.WavToMus(entry.WavPath, entry.MusPath)
                ?? throw new InvalidOperationException($"Could not start sx_2002 for {entry.WavPath}");
            await p.WaitForExitAsync(ct);
            if (p.ExitCode != 0)
            {
                throw new Exception($"sx_2002 exited with {p.ExitCode} on {entry.WavPath}");
            }
        });

        // Rebuild the DAT, header, and hash file for every DAT whose music folder changed.
        var datFiles = Directory.GetFiles(dataFolder, "*.DAT", _caseInsensitiveRecursive);
        foreach (var musicDir in musicFoldersChanged)
        {
            // Find the DAT whose music folder is musicDir, using the same naming as SplitDatToMus.
            var datPath = datFiles.FirstOrDefault(dat =>
                Path.Combine(musicFolder, Path.GetDirectoryName(Path.GetRelativePath(dataFolder, dat)) ?? "",
                    Path.GetFileNameWithoutExtension(dat)) == musicDir)
                ?? throw new FileNotFoundException($"DAT file not found for music folder: {musicDir}");
            UpdateDat(datPath, cacheFolder);

            // Save the hashes of the WAVs converted into this DAT's .mus files, so the next build sees them as current.
            var hashFile = Path.Combine(musicDir, "wav-hashes.json");
            var hashes = JsonSerializer.Deserialize<Dictionary<string, ulong>>(File.ReadAllText(hashFile))!;
            foreach (var (wavPath, _, hash) in musFilesChanged.Where(c => Path.GetDirectoryName(c.MusPath) == musicDir))
            {
                hashes[Path.GetFileName(wavPath)] = hash;
            }
            File.WriteAllText(hashFile, JsonSerializer.Serialize(hashes, _jsonOptions));
        }

        // Find the header BIG that Extract kept in the data folder. Its name and path are the ones from the original BIG.
        var headerBig = Directory.GetFiles(dataFolder, "*.big", _caseInsensitiveRecursive);
        if (headerBig.Length != 1)
        {
            throw new FileNotFoundException($"Expected exactly one header BIG in the data folder, found {headerBig.Length}.");
        }
        string headerBigRelativePath = Path.GetRelativePath(dataFolder, headerBig[0]);

        // Archive the cache back into the final BIG. The data files are copied into a temp folder. The header BIG
        // is then created again from the headers folder, under the same name and path, replacing the copy from the
        // data folder. The temp folder is archived to bigFileOutput.
        string tempFolder = Path.Combine(Path.GetTempPath(), $"ssxlib-{Guid.NewGuid():N}");
        try
        {
            Directory.CreateDirectory(tempFolder);
            CopyDirectory(dataFolder, tempFolder);
            BIGF4.Create(BigType.BIG4, headerFolder, Path.Combine(tempFolder, headerBigRelativePath), false, true);
            BIGF4.Create(BigType.BIG4, tempFolder, bigFileOutput, false, true);
        }
        finally
        {
            if (Directory.Exists(tempFolder))
            {
                Directory.Delete(tempFolder, true);
            }
        }
    }

    private static void CopyDirectory(string sourceDir, string destinationDir)
    {
        Directory.CreateDirectory(destinationDir);
        foreach (var file in Directory.GetFiles(sourceDir))
        {
            File.Copy(file, Path.Combine(destinationDir, Path.GetFileName(file)));
        }
        foreach (var subDir in Directory.GetDirectories(sourceDir))
        {
            CopyDirectory(subDir, Path.Combine(destinationDir, Path.GetFileName(subDir)));
        }
    }
}