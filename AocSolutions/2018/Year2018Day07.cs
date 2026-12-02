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
    [AdventOfCode(Year = 2018, Day = 7)]
    public class Year2018Day07 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2018, 7, attribute.OverrideTestFile ?? path);
            string[] input = File.ReadAllLines(file);
            void Report(int part, object answer, string description)
            {
                _SW.Stop();
                output.WritePart(part, answer, trackTime ? _SW.Elapsed : null, description);
                if (part == 1) _SW.Restart();
            }
            _SW.Restart();
            var edges = input.Where(s => s.Length > 0).Select(s => (Before: s[5], After: s[36])).ToArray();
            var prerequisites = edges.SelectMany(e => new[] { e.Before, e.After }).Distinct()
                .ToDictionary(c => c, c => edges.Where(e => e.After == c).Select(e => e.Before).ToHashSet());
            Report(1, new string(GraphAlgorithms.TopologicalSort(prerequisites.Keys, c => prerequisites[c]).ToArray()), "Steps in dependency order");
            Report(2, Schedule(prerequisites, 5, 60), "Seconds for five workers to finish");
        }
        private static int Schedule(Dictionary<char, HashSet<char>> prerequisites, int workers, int baseTime)
        {
            var completed = new HashSet<char>(); var running = new Dictionary<char, int>(); int time = 0;
            while (completed.Count < prerequisites.Count)
            {
                foreach (char task in prerequisites.Keys.OrderBy(c => c))
                    if (running.Count < workers && !completed.Contains(task) && !running.ContainsKey(task) && prerequisites[task].IsSubsetOf(completed))
                        running[task] = time + baseTime + task - 'A' + 1;
                if (running.Count == 0) throw new InvalidOperationException("The dependency graph contains a cycle.");
                time = running.Values.Min();
                foreach (char task in running.Where(p => p.Value == time).Select(p => p.Key).ToArray()) { completed.Add(task); running.Remove(task); }
            }
            return time;
        }
    }
}
