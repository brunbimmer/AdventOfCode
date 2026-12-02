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
    [AdventOfCode(Year = 2018, Day = 1)]
    public class Year2018Day01 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2018, 1, attribute.OverrideTestFile ?? path);
            string[] input = File.ReadAllLines(file);
            void Report(int part, object answer, string description)
            {
                _SW.Stop();
                output.WritePart(part, answer, trackTime ? _SW.Elapsed : null, description);
                if (part == 1) _SW.Restart();
            }
            _SW.Restart();
            long[] changes = input.Where(s => !string.IsNullOrWhiteSpace(s)).Select(long.Parse).ToArray();
            Report(1, changes.Sum(), "Resulting frequency");
            Report(2, FirstRepeat(changes), "First repeated frequency");
        }
        private static long FirstRepeat(long[] changes)
        {
            if (changes.Length == 0) throw new ArgumentException("At least one frequency change is required.");
            long total = changes.Sum(), frequency = 0;
            if (total == 0)
            {
                var seen = new HashSet<long> { 0 };
                foreach (long change in changes) { frequency += change; if (!seen.Add(frequency)) return frequency; }
            }
            var prefix = new long[changes.Length];
            for (int i = 1; i < prefix.Length; i++) prefix[i] = prefix[i - 1] + changes[i - 1];
            long bestTime = long.MaxValue, result = 0;
            for (int i = 0; i < prefix.Length; i++)
                for (int j = 0; j < prefix.Length; j++)
                {
                    long difference = prefix[i] - prefix[j];
                    if (difference % total != 0) continue;
                    long cycles = difference / total;
                    if (cycles * changes.Length + j - i <= 0) continue;
                    long laterCycle = Math.Max(0, cycles), time = laterCycle * changes.Length + j;
                    if (time < bestTime) { bestTime = time; result = laterCycle * total + prefix[j]; }
                }
            if (bestTime == long.MaxValue) throw new InvalidOperationException("The frequency never repeats.");
            return result;
        }
    }
}
