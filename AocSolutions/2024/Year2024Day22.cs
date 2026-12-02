using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using BigInteger = System.Numerics.BigInteger;
using AdventFileIO;
using Common;
using CommonAlgorithms;

namespace AdventOfCode
{
    [AdventOfCode(Year = 2024, Day = 22)]
    public class Year2024Day22 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2024, 22, attribute.OverrideTestFile ?? path);
            string[] input = File.ReadAllLines(file);
            void Report(int part, object answer, string description)
            {
                _SW.Stop();
                output.WritePart(part, answer, trackTime ? _SW.Elapsed : null, description);
                if (part == 1) _SW.Restart();
            }
            _SW.Restart();
            try
            {
                ulong[] buyers = input.Where(s => s.Length > 0).Select(ulong.Parse).ToArray();
                var result = Market(buyers, 2000);
                Report(1, result.Secrets, "Sum of the two-thousandth secret numbers");
                Report(2, result.Bananas, "Most bananas from one four-change price sequence");
            }
            finally { _SW.Stop(); }
        }
        private static uint NextSecret(uint secret)
        {
            secret = (secret ^ (secret << 6)) & 0xFFFFFF;
            secret = (secret ^ (secret >> 5)) & 0xFFFFFF;
            return (secret ^ (secret << 11)) & 0xFFFFFF;
        }
        private static (long Secrets, long Bananas) Market(ulong[] buyers, int rounds)
        {
            const int sequences = 19 * 19 * 19 * 19, previousThree = 19 * 19 * 19;
            var bananas = new long[sequences]; var seen = new int[sequences]; long secrets = 0;
            for (int buyer = 0; buyer < buyers.Length; buyer++)
            {
                uint secret = (uint)(buyers[buyer] & 0xFFFFFF); int previous = (int)(buyers[buyer] % 10), sequence = 0;
                for (int step = 0; step < rounds; step++)
                {
                    secret = NextSecret(secret); int price = (int)(secret % 10);
                    sequence = (sequence % previousThree) * 19 + price - previous + 9; previous = price;
                    if (step >= 3 && seen[sequence] != buyer + 1) { seen[sequence] = buyer + 1; bananas[sequence] += price; }
                }
                secrets += secret;
            }
            return (secrets, bananas.Max());
        }
    }
}
