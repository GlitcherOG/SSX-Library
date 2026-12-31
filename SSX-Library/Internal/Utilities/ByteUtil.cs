using SixLabors.ImageSharp.PixelFormats;
using System.Collections;

namespace SSXLibrary.Internal.Utilities;

[Obsolete("This class is obsolete, use ByteConv instead")]
internal class ByteUtil
{
    [Obsolete("Use ByteConv.GetByteNibble instead")]
    public static int ByteToBitConvert(byte Byte, int Start = 0, int End = 3)
    {
        byte[] array = new byte[1] { Byte };
        var bits = new BitArray(array);
        int Point = 1;
        int Number = 0;
        for (int i = Start; i < End + 1; i++)
        {
            Number += (bits[i] ? 1 : 0) * Point;
            Point = Point * 2;
        }
        return Number;
    }
    
    public static int BytesToBitConvert(byte[] Byte, int Start, int End)
    {
        byte[] array =  Byte;
        Array.Reverse(Byte);
        var bits = new BitArray(array);
        int Point = 1;
        int Number = 0;
        for (int i = Start; i < End + 1; i++)
        {
            Number += (bits[i] ? 1 : 0) * Point;
            Point = Point * 2;
        }
        return Number;
    }

    // TODO: Unused.
    public static byte[] FlipBytes(byte[] bytes)
    {
        for (int i = 0; i < bytes.Length; i++)
        {
            byte[] tempbyte = new byte[1];

            tempbyte[0] = bytes[i];

            var bits = new BitArray(tempbyte);

            int length = bits.Length;
            int mid = (length / 2);

            for (int a = 0; a < mid; a++)
            {
                bool bit = bits[a];
                bits[i] = bits[length - a - 1];
                bits[length - a - 1] = bit;
            }

            bits.CopyTo(tempbyte, 0);

            bytes[i] = tempbyte[0];
        }

        return bytes;
    }

    [Obsolete("Use SetByteNibble instead.")]
    public static int BitConbineConvert(byte OneByte, byte TwoByte, int StartPoint = 0, int Length = 4, int Inset=4)
    {
        byte[] arrayOne = new byte[1] { OneByte };
        var bitsOne = new BitArray(arrayOne);
        arrayOne = new byte[1] { TwoByte };
        var bitsTwo = new BitArray(arrayOne);
        
        for (int i = StartPoint; i < Length; i++)
        {
            bitsOne[Inset + i] = bitsTwo[i];
        }


        int Point = 1;
        int Number = 0;
        for (int i = 0; i < 8; i++)
        {
            Number += (bitsOne[i] ? 1 : 0) * Point;
            Point = Point * 2;
        }
        return Number;
    }

    [Obsolete("Use FindBytePattern instead.")]
    public static long FindPosition(Stream stream, byte[] byteSequence, long Start = -1, long End = -1)
    {
        int b;
        long i = 0;
        if (Start != -1)
        {
            stream.Position = Start;
        }
        while ((b = stream.ReadByte()) != -1)
        {
            if (End != -1)
            {
                // Makes sure stream position has not gone over End.
                if (End <= stream.Position)
                {
                    return -1;
                }
            }
            if (b == byteSequence[i++])
            {
                if (i == byteSequence.Length)
                {
                    return stream.Position - byteSequence.Length;
                }
            }
            else
            {
                i = b == byteSequence[0] ? 1 : 0;
            }
        }
        return -1;
    }

    // TODO: Unused.
    public static int simulateSwitching4th5thBit(int nr)
    {
        bool bit4 = (nr % 16) / 8 >= 1;
        bool bit5 = (nr % 32) / 16 >= 1;
        if (bit4 && !bit5)
        {
            return nr + 8;
        }
        if (!bit4 && bit5)
        {
            return nr - 8;
        }
        else
        {
            return nr;
        }
    }

    [Obsolete("Use ByteBitSwap instead")]
    public static int ByteBitSwitch(int Byte, int Bit1 = 3, int Bit2 = 4)
    {
        byte[] array = new byte[1] { (byte)Byte };
        var bits = new BitArray(array);
        bool temp1 = bits[Bit2];
        bits[Bit2] = bits[Bit1];
        bits[Bit1] = temp1;
        int Number = 0;
        int Point = 1;
        for (int i = 0; i < 8; i++)
        {
            Number += (bits[i] ? 1 : 0) * Point;
            Point = Point * 2;
        }
        return Number;
    }

    // TODO: Unused.
    public static int BytesBitSwitch(byte[] Bytes, int Bit1 = 3, int Bit2 = 4)
    {
        byte[] array = Bytes;
        var bits = new BitArray(array);
        bool temp1 = bits[Bit2];
        bits[Bit2] = bits[Bit1];
        bits[Bit1] = temp1;
        int Number = 0;
        int Point = 1;
        for (int i = 0; i < bits.Length; i++)
        {
            Number += (bits[i] ? 1 : 0) * Point;
            Point = Point * 2;
        }
        return Number;
    }

    public static byte[] Swizzle8(byte[] buf, int width, int height)
    {
        byte[] output = new byte[width * height];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                // Swizzle mapping math (same as in Unswizzle)
                int blockLocation = (y & ~0xf) * width + (x & ~0xf) * 2;
                int swapSelector = (((y + 2) >> 2) & 0x1) * 4;
                int posY = (((y & ~3) >> 1) + (y & 1)) & 0x7;
                int columnLocation = posY * width * 2 + ((x + swapSelector) & 0x7) * 4;
                int byteNum = ((y >> 1) & 1) + ((x >> 2) & 2);
                int swizzleId = blockLocation + columnLocation + byteNum;

                // Now swizzle: copy from linear buf into swizzled output
                if (swizzleId < output.Length && y * width + x < buf.Length)
                {
                    output[swizzleId] = buf[y * width + x];
                }
            }
        }

        return output;
    }

    public static byte[] Unswizzle8(byte[] buf, int width, int height)
    {
        byte[] output = new byte[width * height];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                int blockLocation = (y & ~0xf) * width + (x & ~0xf) * 2;
                int swapSelector = (((y + 2) >> 2) & 0x1) * 4;
                int posY = (((y & ~3) >> 1) + (y & 1)) & 0x7;
                int columnLocation = posY * width * 2 + ((x + swapSelector) & 0x7) * 4;
                int byteNum = ((y >> 1) & 1) + ((x >> 2) & 2);
                int swizzleId = blockLocation + columnLocation + byteNum;

                if (swizzleId < buf.Length && y * width + x < output.Length)
                {
                    output[y * width + x] = buf[swizzleId];
                }
            }
        }

        return output;
    }

    public static byte[] Swizzle4bpp(byte[] linearTexels, int width, int height)
    {
        byte[] swizzledTexels = new byte[width * height / 2];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                int index = y * width + x;
                int byteIndex = index >> 1;

                // Extract 4-bit pixel from linear buffer
                int uPen;
                byte pix = linearTexels[byteIndex];

                if ((index & 1) != 0)
                    uPen = (pix >> 4) & 0xF;
                else
                    uPen = pix & 0xF;

                // Swizzle address calculation (same math as Unswizzle)
                int pageX = x & (~0x7f);
                int pageY = y & (~0x7f);

                int pages_horz = (width + 127) / 128;
                int pages_vert = (height + 127) / 128;

                int page_number = (pageY / 128) * pages_horz + (pageX / 128);

                int page32Y = (page_number / pages_vert) * 32;
                int page32X = (page_number % pages_vert) * 64;

                int page_location = page32Y * height * 2 + page32X * 4;

                int locX = x & 0x7f;
                int locY = y & 0x7f;

                int block_location = ((locX & (~0x1f)) >> 1) * height + (locY & (~0xf)) * 2;
                int swap_selector = (((y + 2) >> 2) & 0x1) * 4;
                int posY = (((y & (~3)) >> 1) + (y & 1)) & 0x7;

                int column_location = posY * height * 2 + ((x + swap_selector) & 0x7) * 4;

                int byte_num = (x >> 3) & 3;
                int bits_set = (y >> 1) & 1;

                int pos = page_location + block_location + column_location + byte_num;

                // Write to swizzled texels (pack two 4bpp pixels per byte)
                if (pos < swizzledTexels.Length)
                {
                    byte swizzledByte = swizzledTexels[pos];

                    if ((bits_set & 1) != 0)
                    {
                        // High nibble
                        swizzledTexels[pos] = (byte)((swizzledByte & 0x0F) | (uPen << 4));
                    }
                    else
                    {
                        // Low nibble
                        swizzledTexels[pos] = (byte)((swizzledByte & 0xF0) | (uPen & 0x0F));
                    }
                }
            }
        }

        return swizzledTexels;
    }

    public static byte[] Unswizzle4bpp(byte[] pInTexels, int width, int height)
    {
        byte[] pSwizTexels = new byte[width * height / 2];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                int index = y * width + x;

                // Unswizzling calculations
                int pageX = x & (~0x7f);
                int pageY = y & (~0x7f);

                int pages_horz = (width + 127) / 128;
                int pages_vert = (height + 127) / 128;

                int page_number = (pageY / 128) * pages_horz + (pageX / 128);

                int page32Y = (page_number / pages_vert) * 32;
                int page32X = (page_number % pages_vert) * 64;

                int page_location = page32Y * height * 2 + page32X * 4;

                int locX = x & 0x7f;
                int locY = y & 0x7f;

                int block_location = ((locX & (~0x1f)) >> 1) * height + (locY & (~0xf)) * 2;
                int swap_selector = (((y + 2) >> 2) & 0x1) * 4;
                int posY = (((y & (~3)) >> 1) + (y & 1)) & 0x7;

                int column_location = posY * height * 2 + ((x + swap_selector) & 0x7) * 4;

                int byte_num = (x >> 3) & 3;
                int bits_set = (y >> 1) & 1;

                int pos = page_location + block_location + column_location + byte_num;

                if (pos < pInTexels.Length)
                {
                    int uPen;
                    if ((bits_set & 1) != 0)
                    {
                        uPen = (pInTexels[pos] >> 4) & 0xf;
                    }
                    else
                    {
                        uPen = pInTexels[pos] & 0xf;
                    }

                    int byteIndex = index >> 1;
                    byte pix = pSwizTexels[byteIndex];

                    if ((index & 1) != 0)
                    {
                        pSwizTexels[byteIndex] = (byte)(((uPen << 4) & 0xf0) | (pix & 0x0f));
                    }
                    else
                    {
                        pSwizTexels[byteIndex] = (byte)((pix & 0xf0) | (uPen & 0x0f));
                    }
                }
            }
        }

        return pSwizTexels;
    }

    public static byte[] SwizzlePalette(byte[] palBuffer, int colourCount)
    {
        byte[] swizzled = new byte[colourCount * 4];

        for (int p = 0; p < colourCount; p++)
        {
            int pos = (p & 0xE7) | ((p & 0x08) << 1) | ((p & 0x10) >> 1);

            // Prevent invalid writes for small palettes
            if (pos >= colourCount)
                continue;

            Buffer.BlockCopy(palBuffer, p * 4, swizzled, pos * 4, 4);
        }

        return swizzled;
    }

    public static byte[] UnswizzlePalette(byte[] palBuffer, int colourCount)
    {
        byte[] unswizzled = new byte[colourCount * 4];

        for (int p = 0; p < colourCount; p++)
        {
            int pos = (p & 0xE7) | ((p & 0x08) << 1) | ((p & 0x10) >> 1);

            if (pos >= colourCount)
                continue;

            Buffer.BlockCopy(palBuffer, pos * 4, unswizzled, p * 4, 4);
        }

        return unswizzled;
    }

    public static byte[] N64I8Deswizzle(
        byte[] source,
        int width,
        int height)
    {
        byte[] result = new byte[width * height];

        int src = 0;

        for (int y = 0; y < height; y += 4)
        {
            for (int x = 0; x < width; x += 8)
            {
                for (int row = 0; row < 4; row++)
                {
                    int py = y + row;

                    if (py >= height)
                        continue;

                    for (int col = 0; col < 8; col++)
                    {
                        int px = x + col;

                        if (px >= width)
                            continue;

                        if (src >= source.Length)
                            continue;

                        result[py * width + px] =
                            source[src++];

                    }
                }
            }
        }

        return result;
    }

    public static byte[] N64I8Swizzle(
    byte[] source,
    int width,
    int height)
    {
        byte[] result = new byte[source.Length];

        int dst = 0;

        for (int y = 0; y < height; y += 4)
        {
            for (int x = 0; x < width; x += 8)
            {
                for (int row = 0; row < 4; row++)
                {
                    int py = y + row;

                    if (py >= height)
                        continue;

                    for (int col = 0; col < 8; col++)
                    {
                        int px = x + col;

                        if (px >= width)
                            continue;

                        result[dst++] =
                            source[py * width + px];
                    }
                }
            }
        }

        return result;
    }

    public static byte[] N64_BGR5A3_Deswizzle(
    byte[] data,
    int width,
    int height)
    {
        int tileWidth = 4;
        int tileHeight = 4;
        int bytesPerPixel = 2;
        int tileSize = 32;

        int tilesX = (width + 3) / 4;
        int tilesY = (height + 3) / 4;

        byte[] result = new byte[width * height * 2];

        int src = 0;

        for (int tileY = 0; tileY < tilesY; tileY++)
        {
            for (int tileX = 0; tileX < tilesX; tileX++)
            {
                for (int y = 0; y < tileHeight; y++)
                {
                    for (int x = 0; x < tileWidth; x++)
                    {
                        int px = tileX * tileWidth + x;
                        int py = tileY * tileHeight + y;

                        int localPixel =
                            y * tileWidth + x;

                        int sourceOffset =
                            src + localPixel * bytesPerPixel;

                        if (px >= width || py >= height)
                            continue;

                        int destinationOffset =
                            (py * width + px) * bytesPerPixel;

                        result[destinationOffset] =
                            data[sourceOffset];

                        result[destinationOffset + 1] =
                            data[sourceOffset + 1];
                    }
                }

                src += tileSize;
            }
        }

        return result;
    }


    /// <summary>
    /// Converts normal linear row-major 16-bit texture data
    /// into N64 texture ordering.
    /// </summary>
    public static byte[] N64_BGR5A3_Swizzle(
        byte[] data,
        int width,
        int height)
    {
        int tileWidth = 4;
        int tileHeight = 4;
        int bytesPerPixel = 2;
        int tileSize = 32;

        int tilesX = (width + 3) / 4;
        int tilesY = (height + 3) / 4;

        // GameCube stores complete 4x4 tiles,
        // so the output may be padded to a multiple of 4.
        int paddedWidth = tilesX * tileWidth;
        int paddedHeight = tilesY * tileHeight;

        byte[] result = new byte[paddedWidth * paddedHeight * bytesPerPixel];

        int dst = 0;

        for (int tileY = 0; tileY < tilesY; tileY++)
        {
            for (int tileX = 0; tileX < tilesX; tileX++)
            {
                for (int y = 0; y < tileHeight; y++)
                {
                    for (int x = 0; x < tileWidth; x++)
                    {
                        int px = tileX * tileWidth + x;
                        int py = tileY * tileHeight + y;

                        if (px >= width || py >= height)
                            continue;

                        int sourceOffset =
                            (py * width + px) * bytesPerPixel;

                        int destinationOffset =
                            dst + (y * tileWidth + x) * bytesPerPixel;

                        result[destinationOffset] =
                            data[sourceOffset];

                        result[destinationOffset + 1] =
                            data[sourceOffset + 1];
                    }
                }

                dst += tileSize;
            }
        }

        return result;
    }

    public static float UintByteToFloat(int Int)
    {
        byte[] bytes = BitConverter.GetBytes(Int);
        return BitConverter.ToSingle(bytes, 0);
    }
}

//public struct Point
//{
//    public int x;
//    public int y;
//}
/*Point decodePixelLocation(Dimension imageDimensions, Dimension imageBlockDimensions, Point pxlLocation)
{
    final int pixelLocation = pxlLocation.x * imageDimensions.width + pxlLocation.y;

    int result = pixelLocation;
    if (!rowBit1EqualsRowBit2(imageDimensions, result))
    {
        result = toggleBit(result, 2);  // info += " -neq r1,r2 ? ^c2-> " + asBin(result); // 4,0 -> 4,16 (^b2 <<2)
    }
    result = swapRowBit0Bit1(imageDimensions, result); // info += " -Sw Ro 0,1-> " + asBin(result); // 1,0 -> 2,0

    result = rotateColumnBlockBitsLeft(imageBlockDimensions, result);  // info += " -RL1 c0_c3-> " + asBin(result); // 0,32 -> 32,0

    result = rotateColumnWithOneBitOfRowLeft(imageDimensions, result);  // info += " -RL1 c0_r1-> " + asBin(result); // 0,32 -> 32,0
    return new Point(result / imageDimensions.width, result % imageDimensions.width);
}
*/