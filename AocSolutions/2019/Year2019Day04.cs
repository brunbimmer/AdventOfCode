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
    [AdventOfCode(Year = 2019, Day = 4)]
    public class Year2019Day04 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2019, 4, attribute.OverrideTestFile ?? path);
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
                var range = Regex.Match(input[0].Trim(), @"^(\d+)-(\d+)$");
                if (!range.Success) throw new FormatException("Expected an inclusive password range.");
                int lower = int.Parse(range.Groups[1].Value), upper = int.Parse(range.Groups[2].Value);
                int first = 0, second = 0;
                for (int value = Math.Max(100000, lower); value <= Math.Min(999999, upper); value++)
                { var valid = Password(value); if (valid.Pair) first++; if (valid.ExactPair) second++; }
                Report(1, first, "Passwords with an adjacent repeated digit");
                Report(2, second, "Passwords with a group of exactly two digits");
            }
            finally { _SW.Stop(); }
        }
        private static (bool Pair, bool ExactPair) Password(int value)
        {
            string digits = value.ToString();
            if (digits.Length != 6) return (false, false);
            for (int i = 1; i < digits.Length; i++) if (digits[i] < digits[i - 1]) return (false, false);
            int[] counts = digits.GroupBy(c => c).Select(g => g.Count()).ToArray();
            return (counts.Any(n => n >= 2), counts.Contains(2));
        }
    }
}
