// using SSX_Library.Internal;
using Xunit;
using SSXLibrary;

namespace SSX_Library.Tests;

public class UnitTest1
{

    [Fact]
    public void Test1()
    {
        string originalBig = "/var/home/eric/Downloads/ssx3_english.big";
        string extractionFolder = "/var/home/eric/Downloads/Extraction/";
        string audioTools = "/var/home/eric/Downloads/audio_tools";

        SoundPack.Extract(originalBig, extractionFolder, audioTools, Game.SSX3);


    }
}