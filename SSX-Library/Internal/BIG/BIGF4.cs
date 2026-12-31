using System.Collections.Immutable;
using System.ComponentModel;
using SSXLibrary.Internal.Utilities.StreamExtensions;

namespace SSXLibrary.Internal.BIG;

/// <summary>
/// Handles BIGF and BIG4 type big files.
/// </summary>
internal static class BIGF4
{
    private static readonly ImmutableArray<byte> _magicBigF = [0x42, 0x49, 0x47, 0x46];
    private static readonly ImmutableArray<byte> _magicBig4 = [0x42, 0x49, 0x47, 0x34];

    public static bool IsStreamBIGF(Stream stream)
    {
        byte[] magic = new byte[_magicBigF.Length];
        stream.ReadExactly(magic);
        stream.Position = 0;
        return magic.SequenceEqual(_magicBigF);
    }

    public static bool IsStreamBIG4(Stream stream)
    {
        byte[] magic = new byte[_magicBig4.Length];
        stream.ReadExactly(magic);
        stream.Position = 0;
        return magic.SequenceEqual(_magicBig4);
    }

    /// <summary>
    /// Get a list of info for the member files inside a big file.
    /// </summary>
    public static List<MemberFileInfo> GetMembersInfo(string bigPath)
    {
        //Open the big file
        using var bigStream = File.OpenRead(bigPath);

        // Confirm magic signature is valid
        byte[] magic = new byte[4];
        bigStream.ReadExactly(magic);
        if (!magic.SequenceEqual(_magicBigF) && !magic.SequenceEqual(_magicBig4))
        {
            throw new InvalidDataException("Invalid Big signature.");
        }

        // Read Big Header
        bigStream.Position += 4; // fileSize u32. Not needed.
        uint fileCount = bigStream.ReadUInt32(ByteOrder.BigEndian);
        bigStream.Position += 4; // headerSize u32. Not needed.

        // Read Member file headers
        List<MemberFileInfo> info = [];
        for (int _ = 0; _ < fileCount; _++)
        {
            bigStream.Position += 4; // offset u24. Not needed.
            MemberFileInfo file = new()
            {
                Size = bigStream.ReadUInt32(ByteOrder.BigEndian),
                Path = bigStream.ReadAsciiNullTerminated(),
            };
            info.Add(file);
        }
        return info;
    }

    /// <summary>
    /// Extracts member files into a folder.
    /// </summary>
    public static void Extract(string bigPath, string extractionPath)
    {
        //Open the big file
        using var bigStream = File.OpenRead(bigPath);

        // Confirm magic signature is valid
        byte[] magic = new byte[4];
        bigStream.ReadExactly(magic);
        if (!magic.SequenceEqual(_magicBigF) && !magic.SequenceEqual(_magicBig4))
        {
            throw new InvalidDataException("Invalid Big signature.");
        }

        // Read Big Header
        BIGF4Header header = new()
        {
            FileSize = bigStream.ReadUInt32(ByteOrder.LittleEndian),
            FileCount = bigStream.ReadUInt32(ByteOrder.BigEndian),
            HeaderSize = bigStream.ReadUInt32(ByteOrder.BigEndian),
        };

        // Read Member file headers
        List<MemberFileHeader> memberFileHeaders = [];
        for (int _ = 0; _ < header.FileCount; _++)
        {
            MemberFileHeader file = new()
            {
                Offset = bigStream.ReadUInt32(ByteOrder.BigEndian),
                Size = bigStream.ReadUInt32(ByteOrder.BigEndian),
                Path = bigStream.ReadAsciiNullTerminated(),
            };
            memberFileHeaders.Add(file);
        }

        // Read and create member files
        foreach (var memberFileHeader in memberFileHeaders)
        {
            // Validate files
            if (memberFileHeader.Offset == 0 || memberFileHeader.Path.Contains('*')) continue;

            // Read memberFileHeader data
            bigStream.Position = memberFileHeader.Offset;
            byte[] data = bigStream.ReadBytes((int)memberFileHeader.Size);

            // Check if compressed. If so then decompress
            if (data.Length>=2)
            {
                if (data[1] == 0xFB && data[0] == 0x10) // Refpack flags
                {
                    data = Refpack.Decompress(data);
                }
            }

            // Create file
            string combinedPath = Path.Join(extractionPath, memberFileHeader.Path).Replace('\\', '/');
            if (!Directory.Exists(Path.GetDirectoryName(combinedPath) ?? ""))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(combinedPath) ?? "");
            }
            var file = File.Create(combinedPath);
            file.Write(data);
            file.Close();
        }
    }

    /// <summary>
    /// Create a big file from a folder.
    /// </summary>
    /// /// <param name="bigType">The signature type for the file. In this case BigF or Big4.</param>
    /// <param name="useCompression">Should compress all files with refpack.</param>
    /// <param name="useBackslashes">Should member files store their paths using backslash.</param>
    public static void Create(BigType bigType, string folderPath, string bigOutputPath, bool useCompression, bool useBackslashes = false)
    {
        using var bigStream = File.Create(bigOutputPath);

        // Magic
        if (bigType == BigType.BIGF)
        {
            bigStream.Write([.._magicBigF]);
        } 
        else if (bigType == BigType.BIG4)
        {
            bigStream.Write([.._magicBig4]);
        }
        else
        {
            throw new InvalidEnumArgumentException("Did not pass BigF or Big4 enum types");
        }

        // Store fileSize position for setting later. Set to zero for now.
        long fileSizePosition = bigStream.Position;
        bigStream.WriteUInt32(0, ByteOrder.LittleEndian);

        // Get the path for all the member files relative to the input folder.
        // And replace slashes.
        string[] absoluteFilePaths = Directory.GetFiles(folderPath, "*.*", SearchOption.AllDirectories);
        string[] relativeFilePaths = [.. absoluteFilePaths.Select(path => Path.GetRelativePath(folderPath, path))];

        // Write File count
        int fileCount = relativeFilePaths.Length;
        bigStream.WriteUInt32((uint)fileCount, ByteOrder.BigEndian);

        // Set headerSize to zero for now.
        long headerSizePosition = bigStream.Position;
        bigStream.WriteUInt32(0, ByteOrder.LittleEndian);

        // Store member file header positions for second pass. Set values to zero for now
        // except for the file paths.
        List<long> memberHeaderPositions = [];
        for (int i = 0; i < fileCount; i++)
        {
            memberHeaderPositions.Add(bigStream.Position);
            bigStream.WriteUInt32(0, ByteOrder.BigEndian); // offset
            bigStream.WriteUInt32(0, ByteOrder.BigEndian); // size

            // Select slash type
            string path = useBackslashes switch
            {
                true => relativeFilePaths[i].Replace('/', '\\'),
                false => relativeFilePaths[i].Replace('\\', '/'),
            };
            bigStream.WriteAsciiNullTerminated(path);
        }

        // Rewrite the header size
        long headerSize = bigStream.Position;
        bigStream.Position = headerSizePosition; // header size
        bigStream.WriteUInt32((uint)headerSize, ByteOrder.BigEndian);
        bigStream.Position = headerSize; // Restore to last position

        // Write file data
        for (int i = 0; i < absoluteFilePaths.Length; i++)
        {
            string path = absoluteFilePaths[i];
            byte[] data = File.ReadAllBytes(path);
            if (useCompression)
            {
                data = Refpack.Compress(data);
            }
            bigStream.AlignBy(128);
            long dataOffset = bigStream.Position;
            bigStream.Write(data);

            // Update header
            long dataEndOffset = bigStream.Position;
            bigStream.Position = memberHeaderPositions[i];
            bigStream.WriteUInt32((uint)dataOffset, ByteOrder.BigEndian); // offset
            bigStream.WriteUInt32((uint)data.Length, ByteOrder.BigEndian); // size
            bigStream.Position = dataEndOffset; // Restore to last position
        }

        // Set file size
        long fileSize = bigStream.Seek(0, SeekOrigin.End);
        bigStream.Position = fileSizePosition;
        bigStream.WriteUInt32((uint)fileSize, ByteOrder.LittleEndian);
    }

    private struct BIGF4Header
    {
        public uint FileSize;
        public uint FileCount;
        public uint HeaderSize;
    }

    private struct MemberFileHeader
    {
        public uint Offset; // Position of file data
        public uint Size; // Size of file data
        public string Path; // null terminated
    }
}