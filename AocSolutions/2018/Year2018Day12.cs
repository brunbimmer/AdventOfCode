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
    [AdventOfCode(Year = 2018, Day = 12)]
    public class Year2018Day12 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2018, 12, attribute.OverrideTestFile ?? path);
            string[] input = File.ReadAllLines(file);
            void Report(int part, object answer, string description)
            {
                _SW.Stop();
                output.WritePart(part, answer, trackTime ? _SW.Elapsed : null, description);
                if (part == 1) _SW.Restart();
            }
            _SW.Restart();
            string initial = input[0].Split(':')[1].Trim();
            var plants = initial.Select((c, i) => (c, i)).Where(p => p.c == '#').Select(p => (long)p.i).ToHashSet();
            var rules = input.Skip(1).Where(s => s.Contains("=>") && s.TrimEnd().EndsWith('#'))
                .Select(s => s.Substring(0, 5).Aggregate(0, (n, c) => (n << 1) | (c == '#' ? 1 : 0))).ToHashSet();
            if (rules.Contains(0)) throw new InvalidOperationException("This rule creates infinitely many plants.");
            Report(1, Grow(plants, rules, 20), "Sum of plant pot numbers after 20 generations");
            Report(2, Grow(plants, rules, 50000000000), "Sum of Pot Numbers After 50 Billion Generations");
        }
        private static long Grow(HashSet<long> initial, HashSet<int> rules, long generations)
        {
            var plants = new HashSet<long>(initial); var cycles = new CycleDetector<string>();
            for (long generation = 0; generation < generations; generation++)
            {
                if (plants.Count == 0) return 0;
                long min = plants.Min(), max = plants.Max();
                string shape = string.Join(",", plants.OrderBy(n => n).Select(n => n - min));
                if (cycles.TryFindCycle(shape, generation, min, out long period, out long drift))
                {
                    long skip = (generations - generation) / period;
                    if (skip > 0)
                    {
                        plants = plants.Select(p => checked(p + skip * drift)).ToHashSet(); generation += skip * period;
                        if (generation == generations) break;
                        min = plants.Min(); max = plants.Max();
                    }
                }
                var next = new HashSet<long>();
                for (long p = min - 2; p <= max + 2; p++)
                {
                    int code = 0;
                    for (int offset = -2; offset <= 2; offset++) code = (code << 1) | (plants.Contains(p + offset) ? 1 : 0);
                    if (rules.Contains(code)) next.Add(p);
                }
                plants = next;
            }
            return plants.Sum();
        }
    }
}
