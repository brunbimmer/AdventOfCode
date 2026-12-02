using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using Lane = System.Runtime.Intrinsics.Vector128<uint>;

namespace AdventOfCode
{
    internal static class Year2016Day05Md5
    {
        private const int BlockSize = 64;
        private const int LengthWord = 14;
        // The first five hex digits occupy two bytes and the high nibble of the third byte.
        private const uint LeadingZeroMask = 0x00f0ffffu;

        internal static bool CanScan(int maxMessageLength) =>
            Vector128.IsHardwareAccelerated && BitConverter.IsLittleEndian && maxMessageLength < LengthWord * sizeof(uint);

        internal static List<(int SixthDigit, int SeventhDigit)> Scan(ReadOnlySpan<byte> door, uint start, int count)
        {
            int width = Lane.Count;
            Debug.Assert(count % width == 0);
            var matches = new List<(int, int)>();
            Span<byte> block = stackalloc byte[BlockSize];
            block.Clear();
            door.CopyTo(block);

            Span<uint> blockWords = MemoryMarshal.Cast<byte, uint>(block);
            Span<Lane> words = stackalloc Lane[BlockSize / sizeof(uint)];
            words.Clear();
            Span<uint> lanes = MemoryMarshal.Cast<Lane, uint>(words);
            Span<byte> suffix = block[door.Length..];
            int firstVariableWord = door.Length / sizeof(uint);
            for (int word = 0; word < firstVariableWord; word++)
                words[word] = Vector128.Create(blockWords[word]);

            // Each vector holds the same block word from four consecutive candidates.
            var mask = Vector128.Create(LeadingZeroMask);
            for (uint offset = 0; offset < count; offset += (uint)width)
            {
                for (int lane = 0; lane < width; lane++)
                {
                    Utf8Formatter.TryFormat(start + offset + (uint)lane, suffix, out int digits);
                    int length = door.Length + digits;
                    block[length] = 0x80;
                    int lastWord = length / sizeof(uint);
                    for (int word = firstVariableWord; word <= lastWord; word++)
                        lanes[word * width + lane] = blockWords[word];
                    lanes[LengthWord * width + lane] = (uint)(length * 8);
                }

                var digest = Hash(words);
                if (!Vector128.EqualsAny(digest & mask, Lane.Zero))
                    continue;

                for (int lane = 0; lane < width; lane++)
                {
                    uint word = digest.GetElement(lane);
                    if ((word & LeadingZeroMask) == 0)
                        matches.Add(((int)((word >> 16) & 0xf), (int)(word >> 28)));
                }
            }

            return matches;
        }

        // MD5 compression and constants from RFC 1321, section 3.4.
        private static Lane Hash(ReadOnlySpan<Lane> words)
        {
            const uint initialA = 0x67452301;
            Lane a = Vector128.Create(initialA);
            Lane b = Vector128.Create(0xefcdab89u);
            Lane c = Vector128.Create(0x98badcfeu);
            Lane d = Vector128.Create(0x10325476u);

            // Round 1.
            Step1(ref a, b, c, d, words[ 0], 0xd76aa478,  7);
            Step1(ref d, a, b, c, words[ 1], 0xe8c7b756, 12);
            Step1(ref c, d, a, b, words[ 2], 0x242070db, 17);
            Step1(ref b, c, d, a, words[ 3], 0xc1bdceee, 22);
            Step1(ref a, b, c, d, words[ 4], 0xf57c0faf,  7);
            Step1(ref d, a, b, c, words[ 5], 0x4787c62a, 12);
            Step1(ref c, d, a, b, words[ 6], 0xa8304613, 17);
            Step1(ref b, c, d, a, words[ 7], 0xfd469501, 22);
            Step1(ref a, b, c, d, words[ 8], 0x698098d8,  7);
            Step1(ref d, a, b, c, words[ 9], 0x8b44f7af, 12);
            Step1(ref c, d, a, b, words[10], 0xffff5bb1, 17);
            Step1(ref b, c, d, a, words[11], 0x895cd7be, 22);
            Step1(ref a, b, c, d, words[12], 0x6b901122,  7);
            Step1(ref d, a, b, c, words[13], 0xfd987193, 12);
            Step1(ref c, d, a, b, words[14], 0xa679438e, 17);
            Step1(ref b, c, d, a, words[15], 0x49b40821, 22);

            // Round 2.
            Step2(ref a, b, c, d, words[ 1], 0xf61e2562,  5);
            Step2(ref d, a, b, c, words[ 6], 0xc040b340,  9);
            Step2(ref c, d, a, b, words[11], 0x265e5a51, 14);
            Step2(ref b, c, d, a, words[ 0], 0xe9b6c7aa, 20);
            Step2(ref a, b, c, d, words[ 5], 0xd62f105d,  5);
            Step2(ref d, a, b, c, words[10], 0x02441453,  9);
            Step2(ref c, d, a, b, words[15], 0xd8a1e681, 14);
            Step2(ref b, c, d, a, words[ 4], 0xe7d3fbc8, 20);
            Step2(ref a, b, c, d, words[ 9], 0x21e1cde6,  5);
            Step2(ref d, a, b, c, words[14], 0xc33707d6,  9);
            Step2(ref c, d, a, b, words[ 3], 0xf4d50d87, 14);
            Step2(ref b, c, d, a, words[ 8], 0x455a14ed, 20);
            Step2(ref a, b, c, d, words[13], 0xa9e3e905,  5);
            Step2(ref d, a, b, c, words[ 2], 0xfcefa3f8,  9);
            Step2(ref c, d, a, b, words[ 7], 0x676f02d9, 14);
            Step2(ref b, c, d, a, words[12], 0x8d2a4c8a, 20);

            // Round 3.
            Step3(ref a, b, c, d, words[ 5], 0xfffa3942,  4);
            Step3(ref d, a, b, c, words[ 8], 0x8771f681, 11);
            Step3(ref c, d, a, b, words[11], 0x6d9d6122, 16);
            Step3(ref b, c, d, a, words[14], 0xfde5380c, 23);
            Step3(ref a, b, c, d, words[ 1], 0xa4beea44,  4);
            Step3(ref d, a, b, c, words[ 4], 0x4bdecfa9, 11);
            Step3(ref c, d, a, b, words[ 7], 0xf6bb4b60, 16);
            Step3(ref b, c, d, a, words[10], 0xbebfbc70, 23);
            Step3(ref a, b, c, d, words[13], 0x289b7ec6,  4);
            Step3(ref d, a, b, c, words[ 0], 0xeaa127fa, 11);
            Step3(ref c, d, a, b, words[ 3], 0xd4ef3085, 16);
            Step3(ref b, c, d, a, words[ 6], 0x04881d05, 23);
            Step3(ref a, b, c, d, words[ 9], 0xd9d4d039,  4);
            Step3(ref d, a, b, c, words[12], 0xe6db99e5, 11);
            Step3(ref c, d, a, b, words[15], 0x1fa27cf8, 16);
            Step3(ref b, c, d, a, words[ 2], 0xc4ac5665, 23);

            // Round 4.
            Step4(ref a, b, c, d, words[ 0], 0xf4292244,  6);
            Step4(ref d, a, b, c, words[ 7], 0x432aff97, 10);
            Step4(ref c, d, a, b, words[14], 0xab9423a7, 15);
            Step4(ref b, c, d, a, words[ 5], 0xfc93a039, 21);
            Step4(ref a, b, c, d, words[12], 0x655b59c3,  6);
            Step4(ref d, a, b, c, words[ 3], 0x8f0ccc92, 10);
            Step4(ref c, d, a, b, words[10], 0xffeff47d, 15);
            Step4(ref b, c, d, a, words[ 1], 0x85845dd1, 21);
            Step4(ref a, b, c, d, words[ 8], 0x6fa87e4f,  6);
            Step4(ref d, a, b, c, words[15], 0xfe2ce6e0, 10);
            Step4(ref c, d, a, b, words[ 6], 0xa3014314, 15);
            Step4(ref b, c, d, a, words[13], 0x4e0811a1, 21);
            Step4(ref a, b, c, d, words[ 4], 0xf7537e82,  6);

            // The first digest word is finalized at step 61. The last three steps update d, c, and b.
            return Vector128.Create(initialA) + a;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void Step1(ref Lane a, Lane b, Lane c, Lane d, Lane word, uint constant, int shift) =>
            a = b + RotateLeft(a + (d ^ (b & (c ^ d))) + word + Vector128.Create(constant), shift);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void Step2(ref Lane a, Lane b, Lane c, Lane d, Lane word, uint constant, int shift) =>
            a = b + RotateLeft(a + (c ^ (d & (b ^ c))) + word + Vector128.Create(constant), shift);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void Step3(ref Lane a, Lane b, Lane c, Lane d, Lane word, uint constant, int shift) =>
            a = b + RotateLeft(a + (b ^ c ^ d) + word + Vector128.Create(constant), shift);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void Step4(ref Lane a, Lane b, Lane c, Lane d, Lane word, uint constant, int shift) =>
            a = b + RotateLeft(a + (c ^ (b | ~d)) + word + Vector128.Create(constant), shift);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static Lane RotateLeft(Lane value, int shift) =>
            (value << shift) | (value >> (32 - shift));
    }
}
