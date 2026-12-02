using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using AdventFileIO;
using Common;
using CommonAlgorithms;

namespace AdventOfCode
{
    [AdventOfCode(Year = 2018, Day = 5)]
    public class Year2018Day05 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2018, 5, attribute.OverrideTestFile ?? path);
            string[] input = File.ReadAllLines(file);
            void Report(int part, object answer, string description)
            {
                _SW.Stop();
                output.WritePart(part, answer, trackTime ? _SW.Elapsed : null, description);
                if (part == 1) _SW.Restart();
            }
            _SW.Restart();
            string polymer = string.Concat(input).Trim();
            Report(1, React(polymer), "Units remaining after reaction");
            Report(2, Enumerable.Range('a', 26).Min(c => React(polymer, (char)c)), "Shortest polymer after removing one unit type");
        }
        private static int React(string polymer, char exclude = '\0')
        {
            var stack = new char[polymer.Length];
            int count = 0;
            foreach (char unit in polymer)
            {
                if (!char.IsAsciiLetter(unit)) throw new FormatException("Polymer units must be ASCII letters.");
                if (char.ToLowerInvariant(unit) == exclude) continue;
                if (count > 0 && (stack[count - 1] ^ unit) == 32) count--;
                else stack[count++] = unit;
            }
            return count;
        }
    }
}
