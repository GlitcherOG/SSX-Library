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
        // Exract the header big into the header folder.
        // Delete the header .big from the data folder to cleanup.
        BIGF4.Extract(bigFile, dataFolder);
        var headerBig = Directory.GetFiles(dataFolder, "*.big", _caseInsensitiveRecursive);
        if (headerBig.Length != 1)
        {
            throw new Exception("More than one or no BIG header file was found in the extracted BIG file.");
        }
        BIGF4.Extract(headerBig[0], headerFolder);
        File.Delete(headerBig[0]);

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

    /*
    static async Task ExtractPrcoess(string DATFile, string MUSFolder, string ExtractFolder)
    {
        await semaphore.WaitAsync();

        try
        {
            await Task.Run(() =>
            {
                Console.WriteLine("Extracting DAT TO MUS - " + MUSFolder);

                Process cmd = new();
                cmd.StartInfo.FileName = "cmd.exe";
                cmd.StartInfo.RedirectStandardInput = true;
                cmd.StartInfo.RedirectStandardOutput = true;
                cmd.StartInfo.CreateNoWindow = true;
                cmd.StartInfo.UseShellExecute = false;
                cmd.Start();

                FileInfo f = new(MUSFolder);
                string? drive = Path.GetPathRoot(f.FullName[..2]);

                cmd.StandardInput.WriteLine(drive);
                cmd.StandardInput.WriteLine("cd " + MUSFolder);

                // MUSFolderName is the name of the folder for the extracted MUS file
                string MUSFolderName = DATFile.Replace(".dat", "").Replace("DATFolder", "MUSFolder");

                // Where the WAV files are placed
                string ExtractMUSFolder = MUSFolderName.Replace("OriginalData\\MUSFolder", "");

                Directory.CreateDirectory(MUSFolderName);
                List<string> MUSFiles = [];

                using (Stream stream = File.Open(DATFile, FileMode.Open))
                {
                    List<long> Offsets = [];

                    while (true)
                    {
                        long Offset = ByteUtil.FindPosition(stream, "SCHl"u8.ToArray(), -1, -1);

                        if (Offset != -1)
                        {
                            Offsets.Add(Offset);
                        }
                        else
                        {
                            break;
                        }
                    }

                    for (int a = 0; a < Offsets.Count; a++)
                    {
                        stream.Position = Offsets[a];
                        long ByteSize = 0;
                        if (a == Offsets.Count - 1)
                        {
                            ByteSize = stream.Length - Offsets[a];
                        }
                        else
                        {
                            ByteSize = Offsets[a + 1] - Offsets[a];
                        }
                        MemoryStream StreamMemory = new MemoryStream();
                        byte[] Data = StreamUtil.ReadBytes(stream, (int)ByteSize);
                        StreamUtil.WriteBytes(StreamMemory, Data);
                        string NewPath = MUSFolderName + $"\\{a:000}.mus";
                        MUSFiles.Add(NewPath);
                        Console.WriteLine(a.ToString() + "/" + Offsets.Count + " Creating MUS File - " + NewPath);
                        var file = File.Create(NewPath);
                        StreamMemory.Position = 0;
                        StreamMemory.CopyTo(file);
                        StreamMemory.Dispose();
                        file.Close();
                    }
                }

                Console.WriteLine("Starting MUS TO WAV CONVERSION - " + ExtractMUSFolder);
                Directory.CreateDirectory(ExtractMUSFolder);
                string[] HASHText = new string[MUSFiles.Count];

                //Extract to WAVs
                for (int j = 0; j < MUSFiles.Count; j++)
                {
                    string LoadPath = MUSFiles[j].Replace(MUSFolder, "");
                    string ExtractPath = ExtractFolder + LoadPath.Replace(".mus", ".wav");

                    Console.WriteLine(j.ToString() + "/" + MUSFiles.Count + " Starting Conversion - " + ExtractPath);
                    cmd.StandardInput.WriteLine("sx.exe -wave -s16l_int -playlocmaincpu  \"" + MUSFiles[j] + "\" -=\"" + ExtractPath + "\"");
                    string marker = "__DONE__";
                    cmd.StandardInput.WriteLine($"echo {marker}");

                    // Read output until the marker appears
                    string line;
                    while ((line = cmd.StandardOutput.ReadLine()) != null)
                    {
                        if (line.Trim() == marker)
                            break;
                    }

                    //Generate HASH for WAVs and save next to MUS
                    ulong Data = XxHash64.HashToUInt64(File.ReadAllBytes(ExtractPath));
                    HASHText[j] = Data.ToString();
                }

                File.WriteAllLines(MUSFolderName + "\\WAVHashSet.Hash", HASHText);
                Console.WriteLine("Pending Window Finish");
                cmd.StandardInput.WriteLine("exit");
                cmd.WaitForExit();
            });
        }
        finally
        {
            semaphore.Release();
        }
    }

    public static async Task FullRebuild(string MainFolder, string MainBig, string SXDirectory)
    {
        // Validate MainBig file exists
        if (!File.Exists(MainBig))
        {
            throw new FileNotFoundException($"MainBig file not found: {MainBig}");
        }

        // Validate MainFolder exists
        if (!Directory.Exists(MainFolder))
        {
            throw new DirectoryNotFoundException($"MainFolder not found: {MainFolder}");
        }

        // Validate SXDirectory exists
        if (!Directory.Exists(SXDirectory))
        {
            throw new DirectoryNotFoundException($"SXDirectory not found: {SXDirectory}");
        }

        // Check if sx_2002.exe exists in SXDirectory
        string sx2002Path = Path.Combine(SXDirectory, "sx_2002.exe");
        if (!File.Exists(sx2002Path))
        {
            throw new FileNotFoundException($"sx_2002.exe not found in SXDirectory: {sx2002Path}");
        }
        Console.WriteLine("Starting Audio Rebuild");
        //Extract Mainbig to the temp folder
        string HiddenFolder = MainFolder + "\\OriginalData";
        string HDRFolder = HiddenFolder + "\\HDRFolder";
        string DATFolder = HiddenFolder + "\\DATFolder";
        string MUSFolder = HiddenFolder + "\\MUSFolder";

        File.Copy(sx2002Path, MUSFolder + "/sx.exe", true);

        //Get all HDR files
        string[] HDRFiles = Directory.GetFiles(HDRFolder, "*.hdr", SearchOption.AllDirectories);

        //Do a quick verify that original data hasnt been messed with
        //Verify big file exists in DATFolder
        //Verify Folders match between HDR, MUS and Main set of data

        //Using each HDR file indivdually check each folder and there are matching wavs to confirm hash matches
        //If not matching update with new hash and convert Wav to Mus
        //Mark File as needing rebuild
        //Once entire file checked if marked rebuild file into single DAT File
        Console.WriteLine("Starting Rebuilding Each File");
        Console.WriteLine("Using " + maxProcesses.ToString() + " Threads");
        List<Task> tasks = new List<Task>();
        for (int i = 0; i < HDRFiles.Length; i++)
        {
            tasks.Add(RebuildProcess(HDRFiles[i], MUSFolder, SXDirectory));
        }

        await Task.WhenAll(tasks);

        string[] BigFile = Directory.GetFiles(DATFolder, "*.big", SearchOption.AllDirectories);

        BIG.Create(BigType.BIG4, HDRFolder, BigFile[0], false, true);
        BIG.Create(BigType.BIG4, DATFolder, MainBig, false, true);
    }

    static async Task RebuildProcess(string HDRFile, string MUSFolder, string SXDirectory)
    {
        await semaphore.WaitAsync();
        try
        {
            await Task.Run(() =>
            {
                Console.WriteLine("Extracting MUS TO DAT - " + MUSFolder);
            Process cmd = new Process();
            cmd.StartInfo.FileName = "cmd.exe";
            cmd.StartInfo.RedirectStandardInput = true;
            cmd.StartInfo.RedirectStandardOutput = true;
            cmd.StartInfo.CreateNoWindow = true;
            cmd.StartInfo.UseShellExecute = false;
            cmd.Start();

            FileInfo f = new FileInfo(MUSFolder);
            string drive = System.IO.Path.GetPathRoot(f.FullName.Substring(0, 2));

            cmd.StandardInput.WriteLine(drive);
            cmd.StandardInput.WriteLine("cd " + MUSFolder);


            bool Updated = false;

            string DATFile = HDRFile.Replace("HDRFolder", "DATFolder").Replace(".hdr", ".dat");
            string HDRMusFile = HDRFile.Replace("HDRFolder", "MUSFolder").Replace(".hdr", "");
            string MainWavFolder = HDRMusFile.Replace("OriginalData\\MUSFolder\\", "");

            string[] HashFiles = Directory.GetFiles(HDRMusFile, "*.hash", SearchOption.AllDirectories);
            string[] WAVFiles = Directory.GetFiles(MainWavFolder, "*.wav", SearchOption.AllDirectories);
            string[] MUSFiles = Directory.GetFiles(HDRMusFile, "*.mus", SearchOption.AllDirectories);

            string[] Hash = File.ReadAllLines(HashFiles[0]);
            string[] HASHText = new string[WAVFiles.Length];
                //May need to add alphabetaical sort for stinky linux users to ensure it doesnt die

                for (int j = 0; j < WAVFiles.Length; j++)
                {
                    Console.WriteLine("Checking Hash " + WAVFiles[j]);
                    //Generate HASH for WAVs and save next to MUS
                    ulong Data = XxHash64.HashToUInt64(File.ReadAllBytes(WAVFiles[j]));

                    HASHText[j] = Data.ToString();

                    try
                    {
                        if (HASHText[j] != Hash[j])
                        {
                            Console.WriteLine("Rebuilding File" + WAVFiles[j]);
                            cmd.StandardInput.WriteLine("sx.exe -ps2stream -eaxa_blk -playlocmaincpu -removeuserall \"" + WAVFiles[j] + "\" -=\"" + MUSFiles[j] + "\" -v3");
                            string marker = "__DONE__";
                            cmd.StandardInput.WriteLine($"echo {marker}");

                            // Read output until the marker appears
                            string line;
                            while ((line = cmd.StandardOutput.ReadLine()) != null)
                            {
                                if (line.Trim() == marker)
                                    break;
                            }

                            Updated = true;
                        }
                    }
                    catch
                    {
                        Console.WriteLine("More Files Then Expected");
                        break;
                    }
                }

            //Rebuild DAT File if changed
            if (Updated)
            {
                Console.WriteLine("DAT File" + HDRMusFile);
                File.WriteAllLines(HDRMusFile + "\\WAVHashSet.Hash", HASHText);

                string marker = HDRFile;
                cmd.StandardInput.WriteLine($"echo {marker}");

                // Read output until the marker appears
                string line;
                while ((line = cmd.StandardOutput.ReadLine()) != null)
                {
                    if (line.Trim() == marker)
                        break;
                }

                long CurrentOffset = 0;

                if (File.Exists(DATFile))
                {
                    File.Delete(DATFile);
                }
                while (File.Exists(DATFile))
                {

                }

                using (Stream stream = File.Create(DATFile))
                {
                    HDRHandler hdrHandler = new HDRHandler();
                    hdrHandler.Load(HDRFile);

                    //Recalculate Offsets
                    for (int a = 0; a < MUSFiles.Length; a++)
                    {
                        var TempHolder = File.Open(MUSFiles[a], FileMode.Open);

                        var TempHdrHeader = hdrHandler.fileHeaders[a];
                        TempHolder.Position = TempHolder.Length;

                        StreamUtil.AlignBy(TempHolder, 0x100 * (hdrHandler.LongFileMode + 1));
                        long FixedLength = TempHolder.Position;
                        TempHolder.Close();
                        TempHdrHeader.OffsetInt = (int)(CurrentOffset / (0x100 * (hdrHandler.LongFileMode + 1)));
                        CurrentOffset += FixedLength;

                        hdrHandler.fileHeaders[a] = TempHdrHeader;

                        using (Stream stream1 = File.Open(MUSFiles[a], FileMode.Open))
                        {
                            stream.Position = (hdrHandler.fileHeaders[a].OffsetInt * 0x100) * (hdrHandler.LongFileMode + 1);

                            StreamUtil.WriteStreamIntoStream(stream, stream1);
                        }

                    }

                    hdrHandler.Save(HDRFile);
                }
            }
            Console.WriteLine("File Check Done " + HDRFile);
            cmd.StandardInput.Close();
            cmd.WaitForExit();
            });
        }
        finally
        {
            semaphore.Release();
        }
    }
    */

    public static void Build(string folderToBuild, string bigFileOutput, string sxAudioToolsFolder)
    {
    }
}