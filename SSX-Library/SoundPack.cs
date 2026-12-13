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
    
}