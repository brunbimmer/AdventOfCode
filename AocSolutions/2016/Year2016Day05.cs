using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode
{
    [AdventOfCode(Year = 2016, Day = 5)]
    public class Year2016Day05 : IAdventOfCode
    {
        private const int MaxIndexDigits = 10;

        public Stopwatch _SW { get; set; } = new Stopwatch();

        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            FindPasswords("abbhdwsy", trackTime, output);
        }

        private void FindPasswords(string doorId, bool trackTime, IPuzzleOutput output)
        {
            const int passwordLength = 8;
            const string hexDigits = "0123456789abcdef";

            Span<char> password = stackalloc char[passwordLength];
            Span<char> complexPassword = stackalloc char[passwordLength];
            complexPassword.Clear();

            int passwordChars = 0;
            int filledPositions = 0;
            _SW.Restart();
            foreach (var (sixthDigit, seventhDigit) in FindMatches(Encoding.UTF8.GetBytes(doorId)))
            {
                if (passwordChars < passwordLength)
                {
                    password[passwordChars++] = hexDigits[sixthDigit];
                    if (passwordChars == passwordLength)
                    {
                        _SW.Stop();
                        output.WritePart(1, new string(password), trackTime ? _SW.Elapsed : null, "Password in Hash Order");
                        _SW.Restart();
                    }
                }

                if (sixthDigit < passwordLength && complexPassword[sixthDigit] == '\0')
                {
                    complexPassword[sixthDigit] = hexDigits[seventhDigit];
                    filledPositions++;
                }

                if (passwordChars == passwordLength && filledPositions == passwordLength)
                {
                    _SW.Stop();
                    output.WritePart(2, new string(complexPassword), trackTime ? _SW.Elapsed : null, "Password by Hash-Specified Position");
                    return;
                }
            }

            _SW.Stop();
            throw new InvalidOperationException("The passwords were not found within the supported index range.");
        }

        private static IEnumerable<(int SixthDigit, int SeventhDigit)> FindMatches(byte[] door)
        {
            const int candidatesPerRange = 32_768;
            const int rangeCount = (int)((1L << 32) / candidatesPerRange);

            bool useVector = Year2016Day05Md5.CanScan(door.Length + MaxIndexDigits);
            int workers = Math.Min(Environment.ProcessorCount, 8);
            var options = new ParallelOptions { MaxDegreeOfParallelism = workers };
            var matches = new List<(int SixthDigit, int SeventhDigit)>[workers];

            for (int firstRange = 0; firstRange < rangeCount; firstRange += workers)
            {
                int ranges = Math.Min(workers, rangeCount - firstRange);
                Parallel.For(0, ranges, options, range =>
                {
                    uint start = (uint)(firstRange + range) * candidatesPerRange;
                    matches[range] = useVector
                        ? Year2016Day05Md5.Scan(door, start, candidatesPerRange)
                        : ScanScalar(door, start, candidatesPerRange);
                });

                // The puzzle uses the first match at each position, so consume ranges in index order.
                for (int range = 0; range < ranges; range++)
                    foreach (var match in matches[range])
                        yield return match;
            }
        }

        private static List<(int SixthDigit, int SeventhDigit)> ScanScalar(byte[] door, uint start, int count)
        {
            var matches = new List<(int, int)>();
            Span<byte> input = new byte[door.Length + MaxIndexDigits];
            door.CopyTo(input);
            Span<byte> suffix = input[door.Length..];
            Span<byte> hash = stackalloc byte[MD5.HashSizeInBytes];
            for (uint offset = 0; offset < count; offset++)
            {
                Utf8Formatter.TryFormat(start + offset, suffix, out int indexLength);
                MD5.HashData(input[..(door.Length + indexLength)], hash);
                if (hash[0] == 0 && hash[1] == 0 && hash[2] < 0x10)
                    matches.Add((hash[2], hash[3] >> 4));
            }

            return matches;
        }
    }
}
