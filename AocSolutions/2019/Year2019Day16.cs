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
    [AdventOfCode(Year = 2019, Day = 16)]
    public class Year2019Day16 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2019, 16, attribute.OverrideTestFile ?? path);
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
                string signal = string.Concat(input).Trim();
                Report(1, Transform(signal, 100), "First eight digits after one hundred FFT phases");
                int offset = int.Parse(signal.Substring(0, 7));
                Report(2, Message(signal, 100, 10000, offset), "Eight-digit message in the repeated signal");
            }
            finally { _SW.Stop(); }
        }
        private static int[] Digits(string signal)
        {
            if (signal.Length == 0 || signal.Any(c => c < '0' || c > '9')) throw new FormatException("Expected decimal signal digits.");
            return signal.Select(c => c - '0').ToArray();
        }
        private static int[] Phase(int[] values, int offset, int totalLength)
        {
            // Every output at position p depends only on inputs at p and later.
            var prefix = new long[values.Length + 1];
            for (int i = 0; i < values.Length; i++) prefix[i + 1] = prefix[i] + values[i];
            var next = new int[values.Length];
            for (int i = 0; i < values.Length; i++)
            {
                long width = (long)offset + i + 1, sum = 0;
                for (long start = (long)offset + i; start < totalLength; start += 4 * width)
                {
                    sum += prefix[(int)(Math.Min(start + width, totalLength) - offset)] - prefix[(int)(start - offset)];
                    long negative = start + 2 * width;
                    if (negative < totalLength) sum -= prefix[(int)(Math.Min(negative + width, totalLength) - offset)] - prefix[(int)(negative - offset)];
                }
                next[i] = (int)(Math.Abs(sum) % 10);
            }
            return next;
        }
        private static string Transform(string signal, int phases)
        {
            int[] values = Digits(signal);
            for (int phase = 0; phase < phases; phase++) values = Phase(values, 0, values.Length);
            return string.Concat(values.Take(8));
        }
        private static string Message(string signal, int phases, int repeats, int offset)
        {
            int[] original = Digits(signal); int length = checked(original.Length * repeats);
            if (offset < 0 || offset > length - 8) throw new ArgumentOutOfRangeException(nameof(offset), "The message offset is outside the repeated signal.");
            int[] values = Enumerable.Range(offset, length - offset).Select(i => original[i % original.Length]).ToArray();
            for (int phase = 0; phase < phases; phase++)
            {
                if (offset < length / 2) values = Phase(values, offset, length);
                else { int sum = 0; for (int i = values.Length - 1; i >= 0; i--) { sum = (sum + values[i]) % 10; values[i] = sum; } }
            }
            return string.Concat(values.Take(8));
        }
    }
}
