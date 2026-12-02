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
    [AdventOfCode(Year = 2018, Day = 2)]
    public class Year2018Day02 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2018, 2, attribute.OverrideTestFile ?? path);
            string[] input = File.ReadAllLines(file);
            void Report(int part, object answer, string description)
            {
                _SW.Stop();
                output.WritePart(part, answer, trackTime ? _SW.Elapsed : null, description);
                if (part == 1) _SW.Restart();
            }
            _SW.Restart();
            int twice = 0, thrice = 0;
            foreach (string id in input)
            {
                var counts = id.GroupBy(c => c).Select(g => g.Count()).ToHashSet();
                if (counts.Contains(2)) twice++;
                if (counts.Contains(3)) thrice++;
            }
            Report(1, twice * thrice, "Box ID checksum");
            Report(2, CommonLetters(input), "Common letters of the correct box IDs");
        }
        private static string CommonLetters(string[] ids)
        {
            for (int i = 0; i < ids.Length; i++)
                for (int j = i + 1; j < ids.Length; j++)
                {
                    if (ids[i].Length != ids[j].Length) continue;
                    int mismatch = -1, count = 0;
                    for (int k = 0; k < ids[i].Length; k++)
                        if (ids[i][k] != ids[j][k]) { mismatch = k; count++; }
                    if (count == 1) return ids[i].Remove(mismatch, 1);
                }
            throw new InvalidOperationException("No pair of box IDs differs by exactly one character.");
        }
    }
}
