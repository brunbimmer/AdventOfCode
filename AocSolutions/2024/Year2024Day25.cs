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
    [AdventOfCode(Year = 2024, Day = 25)]
    public class Year2024Day25 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2024, 25, attribute.OverrideTestFile ?? path);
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
                var blocks = new List<string[]>(); var block = new List<string>();
                foreach (string line in input.Append(""))
                {
                    if (string.IsNullOrWhiteSpace(line)) { if (block.Count > 0) { blocks.Add(block.ToArray()); block.Clear(); } }
                    else block.Add(line);
                }
                var locks = new List<int[]>(); var keys = new List<int[]>(); int height = blocks.First().Length, width = blocks.First()[0].Length;
                foreach (var schematic in blocks)
                {
                    if (schematic.Length != height || schematic.Any(row => row.Length != width || row.Any(c => c != '#' && c != '.')))
                        throw new FormatException("Schematics must have equal rectangular dimensions.");
                    bool isLock = schematic[0].All(c => c == '#') && schematic[^1].All(c => c == '.');
                    bool isKey = schematic[0].All(c => c == '.') && schematic[^1].All(c => c == '#');
                    if (!isLock && !isKey) throw new FormatException("Unknown lock or key orientation.");
                    int[] profile = Enumerable.Range(0, width).Select(x => schematic.Count(row => row[x] == '#') - 1).ToArray();
                    (isLock ? locks : keys).Add(profile);
                }
                Report(1, locks.Sum(pin => (long)keys.Count(key => pin.Zip(key).All(pair => pair.First + pair.Second <= height - 2))), "Lock and key pairs that fit without overlapping");
            }
            finally { _SW.Stop(); }
        }

    }
}
