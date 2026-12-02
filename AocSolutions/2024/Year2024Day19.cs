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
    [AdventOfCode(Year = 2024, Day = 19)]
    public class Year2024Day19 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2024, 19, attribute.OverrideTestFile ?? path);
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
                var trie = new PatternTrie(input[0].Split(',', StringSplitOptions.TrimEntries));
                var counts = input.Skip(1).Where(s => !string.IsNullOrWhiteSpace(s)).Select(trie.CountCompositions).ToArray();
                Report(1, counts.Count(n => n > 0), "Designs that can be made from available towels");
                Report(2, counts.Aggregate(BigInteger.Zero, (sum, n) => sum + n), "Total ways to arrange the requested designs");
            }
            finally { _SW.Stop(); }
        }

    }
}
