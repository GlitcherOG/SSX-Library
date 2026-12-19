using SSXLibrary.Internal.Audio;

namespace SSXLibrary;

/// <summary>
/// SoundPack is an abstraction over HDR, and their DAT files for audio.
/// Since these files are depedant on each other, it's best to treat them as one unit.<br></br>
/// A folder is considered a SoundPack if it has the following:<br></br>
/// - A .big file with the word "head" in it's name. <br></br>
/// - The header archive must contain .hdr files inside it. <br></br>
/// - .dat files, or folders which contain .dat files.<br></br><br></br>
/// 
/// EA Audio tools are REQUIRED to use this class. You can download them from the following mirror:
/// https://github.com/Erickson400/SSX-External-Tools
/// 
/// </summary>
/// <remarks>
/// Wine is required to run on linux.
/// On linux, extracting for the first time might take longer do to wine cache.
/// </remarks>
public static class SoundPack
{
    /// <summary>
    /// Extracts audio files from a .big and converts them to .wav audio files.
    /// Once wavs are exported - they can be replaced with your own sounds. Never delete or add wav files,
    /// keep the amout of files and their names the same.
    /// </summary>
    /// <param name="bigFile">Path to the big file to extract</param>
    /// <param name="extractionFolder">Folder where the Wav files will be placed (The SoundPack folder)</param>
    /// <param name="sxAudioToolsFolder">Folder to the SSX Audio Tools</param>
    /// <remarks>
    /// Do not modify the cache folder if you plan to Rebuild the SoundPack.
    /// </remarks>
    public static async Task Extract(string bigFile, string extractionFolder, string sxAudioToolsFolder, Game game)
    {
        if (game == Game.SSX3)
        {
            await SSX3SoundPack.Extract(bigFile, extractionFolder, sxAudioToolsFolder);
        }
    }

    /// <summary>
    /// Archives a SoundPack folder back to a BIG file.
    /// </summary>
    /// <param name="folderToBuild">The folder containing the wav files and the cache</param>
    /// <param name="bigFileOutput">Path where to place the created BIG file</param>
    /// <param name="sxAudioToolsFolder">Folder to the SSX Audio Tools</param>
    public static async Task Build(string folderToBuild, string bigFileOutput, string sxAudioToolsFolder, Game game)
    {
        if (game == Game.SSX3)
        {
            await SSX3SoundPack.Build(folderToBuild, bigFileOutput, sxAudioToolsFolder);
        }
    }
}