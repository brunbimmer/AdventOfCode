using System;
using System.Buffers.Text;
using System.Diagnostics;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode
{
    [AdventOfCode(Year = 2016, Day = 14)]
    public class Year2016Day14 : IAdventOfCode
    {
        private const int Lookahead = 1000;
        private const int StretchRounds = 2016;
        private const int BatchSize = 512;
        private const int ChunkSize = 32;

        private readonly record struct HashFeatures(int FirstTriplet, uint Quintuples);

        public Stopwatch _SW { get; set; } = new Stopwatch();

        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            const string key = "zpqevtbw";

            _SW.Restart();
            int part1 = FindIndexOf64thKey(key, false);
            _SW.Stop();
            output.WritePart(1, part1, trackTime ? _SW.Elapsed : null, "Index of the 64th Key");

            _SW.Restart();
            int part2 = FindIndexOf64thKey(key, true);
            _SW.Stop();
            output.WritePart(2, part2, trackTime ? _SW.Elapsed : null, "64th Key Index with Key Stretching");
        }

        private static int FindIndexOf64thKey(string key, bool useStretching)
        {
            byte[] salt = Encoding.UTF8.GetBytes(key);
            var batch = new HashFeatures[BatchSize];
            var options = new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount };

            // Keep candidates until their full lookahead window has been processed.
            Span<int> pendingTriplets = stackalloc int[Lookahead];
            Span<int> latestQuintuple = stackalloc int[16];
            latestQuintuple.Fill(-1);

            int keysFound = 0;
            for (int batchStart = 0; ; batchStart = checked(batchStart + BatchSize))
            {
                if (useStretching)
                {
                    Parallel.For(0, BatchSize / ChunkSize, options, chunk =>
                    {
                        int offset = chunk * ChunkSize;
                        FillBatch(salt, batchStart + offset, StretchRounds, batch.AsSpan(offset, ChunkSize));
                    });
                }
                else
                {
                    FillBatch(salt, batchStart, 0, batch);
                }

                for (int offset = 0; offset < batch.Length; offset++)
                {
                    int index = batchStart + offset;
                    var hash = batch[offset];
                    for (uint quintuples = hash.Quintuples; quintuples != 0; quintuples &= quintuples - 1)
                        latestQuintuple[BitOperations.TrailingZeroCount(quintuples)] = index;

                    int slot = index % Lookahead;
                    if (index >= Lookahead)
                    {
                        int candidate = index - Lookahead;
                        int triplet = pendingTriplets[slot];
                        if (triplet >= 0 && latestQuintuple[triplet] > candidate && ++keysFound == 64)
                            return candidate;
                    }

                    pendingTriplets[slot] = hash.FirstTriplet;
                }
            }
        }

        private static void FillBatch(ReadOnlySpan<byte> salt, int firstIndex, int stretchRounds, Span<HashFeatures> batch)
        {
            Span<byte> input = new byte[salt.Length + 10];
            salt.CopyTo(input);
            Span<byte> suffix = input[salt.Length..];
            Span<byte> digest = stackalloc byte[MD5.HashSizeInBytes];
            Span<byte> hex = stackalloc byte[MD5.HashSizeInBytes * 2];
            ReadOnlySpan<byte> digits = "0123456789abcdef"u8;

            for (int offset = 0; offset < batch.Length; offset++)
            {
                Utf8Formatter.TryFormat(firstIndex + offset, suffix, out int written);
                MD5.HashData(input[..(salt.Length + written)], digest);

                for (int round = 0; round < stretchRounds; round++)
                {
                    for (int i = 0; i < digest.Length; i++)
                    {
                        byte value = digest[i];
                        hex[2 * i] = digits[value >> 4];
                        hex[2 * i + 1] = digits[value & 0xf];
                    }

                    MD5.HashData(hex, digest);
                }

                batch[offset] = GetHashFeatures(digest);
            }
        }

        private static HashFeatures GetHashFeatures(ReadOnlySpan<byte> digest)
        {
            int previous = -1;
            int runLength = 0;
            int firstTriplet = -1;
            uint quintuples = 0;
            for (int i = 0; i < digest.Length * 2; i++)
            {
                byte value = digest[i / 2];
                int digit = i % 2 == 0 ? value >> 4 : value & 0xf;
                runLength = digit == previous ? runLength + 1 : 1;
                previous = digit;

                if (runLength == 3 && firstTriplet < 0)
                    firstTriplet = digit;
                if (runLength == 5)
                    quintuples |= 1u << digit;
            }

            return new HashFeatures(firstTriplet, quintuples);
        }
    }
}
