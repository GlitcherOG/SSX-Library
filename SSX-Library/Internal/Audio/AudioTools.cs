using System.Diagnostics;

namespace SSXLibrary.Internal.Audio;

internal static class AudioTools
{
    public static string AudioToolsPath
    {
        get
        {
            return _audioToolsPath;
        }
        set {
            _audioToolsPath = value;
            _sx_2002 = Path.Combine(_audioToolsPath, "sx_2002.exe");
        }
    }
    private static string _audioToolsPath = "";
    private static string _sx_2002 = "";

    public static Process? MusToWav(string musPath, string wavPath)
    {
        if (_audioToolsPath == "")
        {
            throw new Exception("AudioToolsPath is empty");
        }

        var startInfo = new ProcessStartInfo
        {
            CreateNoWindow = true,
            UseShellExecute = false,
            FileName = _sx_2002,
        };
        if (OperatingSystem.IsLinux())
        {
            startInfo.FileName = "wine";
            startInfo.Environment["WINEDEBUG"] = "-all";
            startInfo.ArgumentList.Add(_sx_2002);
        }
        startInfo.ArgumentList.Add("-wave");
        startInfo.ArgumentList.Add("-s16l_int");
        startInfo.ArgumentList.Add("-playlocmaincpu");
        startInfo.ArgumentList.Add(musPath);
        startInfo.ArgumentList.Add($"-={wavPath}");
        return Process.Start(startInfo);
    }

    public static Process? WavToMus(string wavPath, string musPath)
    {
        if (_audioToolsPath == "")
        {
            throw new Exception("AudioToolsPath is empty");
        }

        var startInfo = new ProcessStartInfo
        {
            CreateNoWindow = true,
            UseShellExecute = false,
            FileName = _sx_2002,
        };
        if (OperatingSystem.IsLinux())
        {
            startInfo.FileName = "wine";
            startInfo.Environment["WINEDEBUG"] = "-all";
            startInfo.ArgumentList.Add(_sx_2002);
        }
        startInfo.ArgumentList.Add("-ps2stream");
        startInfo.ArgumentList.Add("-eaxa_blk");
        startInfo.ArgumentList.Add("-playlocmaincpu");
        startInfo.ArgumentList.Add("-removeuserall");
        startInfo.ArgumentList.Add(wavPath);
        startInfo.ArgumentList.Add($"-={musPath}");
        startInfo.ArgumentList.Add("-v3");
        return Process.Start(startInfo);
    }

    public static bool IsAudioToolsFolderValid()
    {
        return File.Exists(_sx_2002);
    }

    public static bool IsWineInstalled()
    {
        if (!OperatingSystem.IsLinux()) return false;
        var pathEnv = Environment.GetEnvironmentVariable("PATH");
        if (string.IsNullOrEmpty(pathEnv)) return false;
        var paths = pathEnv.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries);
        foreach (var dir in paths)
        {
            var fullPath = Path.Combine(dir, "wine");
            if (File.Exists(fullPath)) return true;
        }
        return false;
    }
}