using System.Buffers.Binary;
using SSXLibrary.FileHandlers.Audio;

/*
namespace SSXLibrary.FileHandlers.Audio


/// <summary>
/// Encoder for the PS2 EA-XA v1 stream shape used by SSX Tricky race music
/// [Trailmap: 260-audio-files]. Each mono codec frame is 28 PCM samples in
/// 15 bytes; SCHl wraps stereo frames in streaming SCDl blocks and carries
/// predictor history continuously across those blocks.
/// </summary>
internal static class EaXaStreamEncoder
{
    private static readonly int[] C1 = { 0, 240, 460, 392 };
    private static readonly int[] C2 = { 0, 0, -208, -220 };

    public static byte[] EncodeSchl(short[] interleaved, int channels, int sampleRate, int samplesPerBlock = 2408)
    {
        if (channels is < 1 or > 2) throw new ArgumentOutOfRangeException(nameof(channels));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(sampleRate);
        if (samplesPerBlock <= 0 || samplesPerBlock % 28 != 0)
            throw new ArgumentOutOfRangeException(nameof(samplesPerBlock));
        if (interleaved.Length == 0 || interleaved.Length % channels != 0)
            throw new InvalidDataException("EA-XA input must contain complete, non-empty PCM frames");

        int sampleCount = interleaved.Length / channels;
        var pcm = new short[channels][];
        var encoded = new byte[channels][];
        for (int c = 0; c < channels; c++)
        {
            pcm[c] = new short[sampleCount];
            for (int i = 0; i < sampleCount; i++) pcm[c][i] = interleaved[i * channels + c];
            encoded[c] = new byte[(sampleCount + 27) / 28 * 15];
            int newest = 0, older = 0;
            EncodeChannel(pcm[c], encoded[c], ref newest, ref older);
        }

        int blockCount = (sampleCount + samplesPerBlock - 1) / samplesPerBlock;
        using var output = new MemoryStream();
        byte[] header = BuildHeader(sampleCount, channels, sampleRate);
        output.Write(header);
        WriteAscii(output, "SCCl");
        WriteU32(output, 12);
        WriteU32(output, (uint)blockCount);

        int frameCursor = 0;
        for (int first = 0; first < sampleCount; first += samplesPerBlock)
        {
            int blockSamples = Math.Min(samplesPerBlock, sampleCount - first);
            int frames = (blockSamples + 27) / 28;
            int channelBytes = frames * 15;

            // Retail SCDl blocks are 16-byte sized. With stereo, any alignment bytes sit between
            // the channel runs and are included in channel 1's relative offset.
            int fixedBytes = 8 + (8 + 4 * channels); // SCDl header + count/offsets/unknown payload prefix
            int gap = channels == 2 ? 4 + ((16 - ((fixedBytes + channelBytes * channels + 4) & 15)) & 15) : 0;
            int payloadBytes = 8 + 4 * channels + channelBytes * channels + gap;

            WriteAscii(output, "SCDl");
            WriteU32(output, (uint)(8 + payloadBytes));
            WriteU32(output, (uint)blockSamples);
            for (int c = 0; c < channels; c++)
                WriteU32(output, (uint)(c == 0 ? 0 : channelBytes + gap));
            WriteU32(output, 0); // observed extra EA-XA payload word; zero in shipped streams.

            output.Write(encoded[0], frameCursor * 15, channelBytes);
            if (channels == 2)
            {
                if (gap > 0) output.Write(new byte[gap]);
                output.Write(encoded[1], frameCursor * 15, channelBytes);
            }
            frameCursor += frames;
        }

        WriteAscii(output, "SCEl");
        WriteU32(output, 8);
        while ((output.Length & 127) != 0) output.WriteByte(0); // .mus sample offsets are 128-aligned.
        return output.ToArray();
    }

    /// <summary>Re-encode a retail stereo slot in place, preserving its block boundaries and byte offsets.</summary>
    public static void RewriteStereoSchl(Span<byte> slot, ReadOnlySpan<short> pcm)
    {
        if (slot.Length < 12 || !slot[..4].SequenceEqual("SCHl"u8) || pcm.IsEmpty || pcm.Length % 2 != 0)
            throw new InvalidDataException("invalid stereo EA-XA slot or PCM");
        int start = BinaryPrimitives.ReadInt32LittleEndian(slot[4..]);
        if (start < 12 || start > slot.Length - 12 || !slot.Slice(start, 4).SequenceEqual("SCCl"u8) ||
            BinaryPrimitives.ReadInt32LittleEndian(slot[(start + 4)..]) != 12)
            throw new InvalidDataException("invalid EA-XA block count header");
        int blockCount = BinaryPrimitives.ReadInt32LittleEndian(slot[(start + 8)..]);
        Span<int> hist1 = stackalloc int[2];
        Span<int> hist2 = stackalloc int[2];
        hist1.Clear();
        hist2.Clear();
        var channelPcm = new short[pcm.Length / 2];
        int frame = 0, pos = start + 12;
        for (int i = 0; i < blockCount; i++)
        {
            const int channelBase = 24;
            if (pos > slot.Length - channelBase || !slot.Slice(pos, 4).SequenceEqual("SCDl"u8))
                throw new InvalidDataException("invalid EA-XA data block header");
            int size = BinaryPrimitives.ReadInt32LittleEndian(slot[(pos + 4)..]);
            int frames = BinaryPrimitives.ReadInt32LittleEndian(slot[(pos + 8)..]);
            int left = BinaryPrimitives.ReadInt32LittleEndian(slot[(pos + 12)..]);
            int right = BinaryPrimitives.ReadInt32LittleEndian(slot[(pos + 16)..]);
            if (size < channelBase || size > slot.Length - pos || frames <= 0 || frames > channelPcm.Length - frame)
                throw new InvalidDataException("invalid EA-XA block size or PCM frame count");
            int bytes = (frames + 27) / 28 * 15;
            if (left != 0 || right < bytes + 4 || right > size - channelBase - bytes)
                throw new InvalidDataException("invalid EA-XA stereo data offsets");

            for (int channel = 0; channel < 2; channel++)
            {
                int data = pos + channelBase + (channel == 0 ? left : right);
                // Each channel starts with two predictor samples followed by packed EA-XA frames.
                BinaryPrimitives.WriteInt16LittleEndian(slot[(data - 4)..], (short)hist1[channel]);
                BinaryPrimitives.WriteInt16LittleEndian(slot[(data - 2)..], (short)hist2[channel]);
                for (int sample = 0; sample < frames; sample++)
                    channelPcm[sample] = pcm[(frame + sample) * 2 + channel];
                EncodeChannel(channelPcm.AsSpan(0, frames), slot.Slice(data, bytes),
                    ref hist1[channel], ref hist2[channel]);
            }
            frame += frames;
            pos += size;
        }

        if (frame != channelPcm.Length || pos > slot.Length - 8 || !slot.Slice(pos, 4).SequenceEqual("SCEl"u8))
            throw new InvalidDataException("EA-XA blocks do not cover the slot's declared sample count");
    }

    private static void EncodeChannel(ReadOnlySpan<short> samples, Span<byte> output, ref int h1, ref int h2)
    {
        int frames = (samples.Length + 27) / 28;
        Span<int> trial = stackalloc int[28];
        Span<int> best = stackalloc int[28];

        for (int f = 0; f < frames; f++)
        {
            long bestError = long.MaxValue;
            int bestPredictor = 0, bestShift = 0, bestH1 = h1, bestH2 = h2;
            for (int predictor = 0; predictor < 4; predictor++)
            {
                for (int shift = 0; shift <= 12; shift++)
                {
                    long error = 0;
                    int th1 = h1, th2 = h2;
                    bool pruned = false;
                    int step = 1 << (12 - shift);
                    for (int i = 0; i < 28; i++)
                    {
                        int at = f * 28 + i;
                        int wanted = at < samples.Length ? samples[at] : 0;
                        int predicted = (C1[predictor] * th1 + C2[predictor] * th2 + 128) >> 8;
                        int center = (int)Math.Round((wanted - predicted) / (double)step,
                            MidpointRounding.AwayFromZero);
                        center = Math.Clamp(center, -8, 7);

                        int chosen = center;
                        int reconstructed = DecodeNibble(center, predictor, shift, th1, th2);
                        long localBest = (long)(wanted - reconstructed) * (wanted - reconstructed);
                        for (int n = Math.Max(-8, center - 1); n <= Math.Min(7, center + 1); n++)
                        {
                            int candidate = DecodeNibble(n, predictor, shift, th1, th2);
                            long d = wanted - candidate;
                            long local = d * d;
                            if (local < localBest)
                            {
                                localBest = local;
                                chosen = n;
                                reconstructed = candidate;
                            }
                        }

                        error += localBest;
                        trial[i] = chosen & 0x0f;
                        th2 = th1;
                        th1 = reconstructed; // EA-XA feeds the clamped output back into its predictor.
                        if (error >= bestError) { pruned = true; break; }
                    }

                    if (!pruned && error < bestError)
                    {
                        bestError = error;
                        bestPredictor = predictor;
                        bestShift = shift;
                        bestH1 = th1;
                        bestH2 = th2;
                        trial.CopyTo(best);
                    }
                }
            }

            h1 = bestH1;
            h2 = bestH2;
            int dst = f * 15;
            output[dst] = (byte)((bestPredictor << 4) | bestShift);
            for (int i = 0; i < 14; i++)
                output[dst + 1 + i] = (byte)((best[i * 2] << 4) | best[i * 2 + 1]);
        }
    }

    private static int DecodeNibble(int nibble, int predictor, int shift, int h1, int h2)
    {
        // Match EaXaCodec.DecodeChannel exactly, including v1 rounding and clamped-history feedback.
        int scaled = (nibble << 28) >> (shift + 8);
        int sample = (scaled + C1[predictor] * h1 + C2[predictor] * h2 + 128) >> 8;
        return EaXaCodec.Clamp16(sample);
    }

    private static byte[] BuildHeader(int samples, int channels, int sampleRate)
    {
        using var h = new MemoryStream();
        WriteAscii(h, "SCHl");
        WriteU32(h, 0); // patched after the tag list is 4-aligned
        h.Write(new byte[] { (byte)'P', (byte)'T', 0x05, 0x00 }); // PlayStation 2 platform dword
        WritePatch(h, 0x06, 0x65, 1); // priority, copied from retail race chunks
        WritePatch(h, 0x0b, (uint)channels, 1);
        h.WriteByte(0xfd);
        WritePatch(h, 0x80, 2, 1); // stream header version
        WritePatch(h, 0x85, (uint)samples, samples <= 0x00ff_ffff ? 3 : 4);
        WritePatch(h, 0x82, (uint)channels, 1);
        WritePatch(h, 0x84, (uint)sampleRate, sampleRate <= 0x00ff_ffff ? 3 : 4);
        WritePatch(h, 0xa0, 0x0a, 1); // EA-XA
        WritePatch(h, 0x8c, 4, 1);
        h.WriteByte(0xff);
        while ((h.Length & 3) != 0) h.WriteByte(0);
        byte[] bytes = h.ToArray();
        BitConverter.GetBytes((uint)bytes.Length).CopyTo(bytes, 4);
        return bytes;
    }

    private static void WritePatch(Stream output, byte tag, uint value, int width)
    {
        output.WriteByte(tag);
        output.WriteByte((byte)width);
        for (int shift = (width - 1) * 8; shift >= 0; shift -= 8)
            output.WriteByte((byte)(value >> shift)); // EA patch values are stored big-endian.
    }

    private static void WriteAscii(Stream output, string text) =>
        output.Write(System.Text.Encoding.ASCII.GetBytes(text));

    private static void WriteU32(Stream output, uint value) => output.Write(BitConverter.GetBytes(value));
}

*/