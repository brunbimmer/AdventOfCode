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
    [AdventOfCode(Year = 2018, Day = 4)]
    public class Year2018Day04 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2018, 4, attribute.OverrideTestFile ?? path);
            string[] input = File.ReadAllLines(file);
            void Report(int part, object answer, string description)
            {
                _SW.Stop();
                output.WritePart(part, answer, trackTime ? _SW.Elapsed : null, description);
                if (part == 1) _SW.Restart();
            }
            _SW.Restart();
            var sleep = new Dictionary<int, int[]>();
            int guard = -1, start = -1;
            foreach (string line in input.OrderBy(s => s, StringComparer.Ordinal))
            {
                int minute = int.Parse(line.Substring(15, 2));
                if (line.Contains("Guard"))
                {
                    guard = int.Parse(Regex.Match(line, @"#(\d+)").Groups[1].Value);
                    sleep.TryAdd(guard, new int[60]);
                }
                else if (line.Contains("falls asleep")) start = minute;
                else if (line.Contains("wakes up"))
                {
                    if (guard < 0 || start < 0 || minute < start) throw new FormatException("Invalid sleep log.");
                    for (int m = start; m < minute; m++) sleep[guard][m]++;
                    start = -1;
                }
            }
            int most = sleep.OrderByDescending(p => p.Value.Sum()).ThenBy(p => p.Key).First().Key;
            int bestMinute = Enumerable.Range(0, 60).OrderByDescending(m => sleep[most][m]).First();
            Report(1, most * bestMinute, "Sleepiest guard times their sleepiest minute");
            var best = sleep.SelectMany(p => Enumerable.Range(0, 60).Select(m => (Guard: p.Key, Minute: m, Count: p.Value[m])))
                .OrderByDescending(p => p.Count).ThenBy(p => p.Guard).ThenBy(p => p.Minute).First();
            Report(2, best.Guard * best.Minute, "Guard times most frequently asleep minute");
        }

    }
}
