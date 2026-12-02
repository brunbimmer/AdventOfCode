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
    [AdventOfCode(Year = 2024, Day = 23)]
    public class Year2024Day23 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2024, 23, attribute.OverrideTestFile ?? path);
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
                var graph = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
                foreach (string line in input.Where(s => s.Length > 0))
                {
                    string[] edge = line.Split('-');
                    if (edge.Length != 2 || edge[0] == edge[1]) throw new FormatException("Invalid LAN connection.");
                    foreach (string node in edge) graph.TryAdd(node, new HashSet<string>(StringComparer.Ordinal));
                    graph[edge[0]].Add(edge[1]); graph[edge[1]].Add(edge[0]);
                }
                string[] nodes = graph.Keys.OrderBy(n => n, StringComparer.Ordinal).ToArray(); long triangles = 0;
                for (int i = 0; i < nodes.Length; i++)
                    foreach (string second in graph[nodes[i]].Where(n => string.CompareOrdinal(n, nodes[i]) > 0))
                        foreach (string third in graph[nodes[i]].Intersect(graph[second]).Where(n => string.CompareOrdinal(n, second) > 0))
                            if (nodes[i].StartsWith('t') || second.StartsWith('t') || third.StartsWith('t')) triangles++;
                Report(1, triangles, "Triangles with a Computer Starting with t");
                Report(2, string.Join(",", GraphAlgorithms.MaximumClique(nodes, n => graph[n], StringComparer.Ordinal)), "Password of the largest fully connected LAN party");
            }
            finally { _SW.Stop(); }
        }

    }
}
