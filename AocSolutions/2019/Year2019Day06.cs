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
    [AdventOfCode(Year = 2019, Day = 6)]
    public class Year2019Day06 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2019, 6, attribute.OverrideTestFile ?? path);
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
                var parents = input.Where(s => s.Length > 0).Select(s => s.Split(')')).ToDictionary(p => p[1], p => p[0]);
                var depths = new Dictionary<string, int> { ["COM"] = 0 }; var active = new HashSet<string>();
                int Depth(string node)
                {
                    if (depths.TryGetValue(node, out int depth)) return depth;
                    if (!active.Add(node)) throw new FormatException("The orbit map contains a cycle.");
                    if (!parents.TryGetValue(node, out string parent)) throw new FormatException("An orbit does not lead to COM.");
                    depth = checked(Depth(parent) + 1); active.Remove(node); return depths[node] = depth;
                }
                Report(1, parents.Keys.Sum(node => (long)Depth(node)), "Total direct and indirect orbits");
                if (!parents.ContainsKey("YOU") || !parents.ContainsKey("SAN")) throw new InvalidOperationException("Transfers require YOU and SAN in the orbit map.");
                var graph = parents.Keys.Concat(parents.Values).Distinct().ToDictionary(s => s, _ => new List<string>());
                foreach (var edge in parents) { graph[edge.Key].Add(edge.Value); graph[edge.Value].Add(edge.Key); }
                var distances = GraphAlgorithms.BreadthFirstDistances(parents["YOU"], node => graph[node]);
                Report(2, distances[parents["SAN"]], "Orbital transfers between YOU and SAN");
            }
            finally { _SW.Stop(); }
        }

    }
}
