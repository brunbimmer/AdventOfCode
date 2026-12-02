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
    [AdventOfCode(Year = 2018, Day = 20)]
    public class Year2018Day20 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2018, 20, attribute.OverrideTestFile ?? path);
            string[] input = File.ReadAllLines(file);
            void Report(int part, object answer, string description)
            {
                _SW.Stop();
                output.WritePart(part, answer, trackTime ? _SW.Elapsed : null, description);
                if (part == 1) _SW.Restart();
            }
            _SW.Restart();
            var distances = Maze(input[0].Trim());
            Report(1, distances.Values.Max(), "Doors to the most distant room");
            Report(2, distances.Values.Count(n => n >= 1000), "Rooms at least one thousand doors away");
        }
        private static Dictionary<Coordinate2D, int> Maze(string expression)
        {
            if (!expression.StartsWith('^') || !expression.EndsWith('$')) throw new FormatException("Maze expression must be anchored.");
            var origin = new Coordinate2D(0, 0); var graph = new Dictionary<Coordinate2D, HashSet<Coordinate2D>> { [origin] = new() };
            var current = new HashSet<Coordinate2D> { origin };
            var branches = new Stack<(HashSet<Coordinate2D> Starts, HashSet<Coordinate2D> Ends)>();
            foreach (char c in expression.Substring(1, expression.Length - 2))
            {
                if (c == '(') branches.Push((new HashSet<Coordinate2D>(current), new HashSet<Coordinate2D>()));
                else if (c == '|')
                {
                    if (branches.Count == 0) throw new FormatException("Alternative outside a group.");
                    var branch = branches.Peek(); branch.Ends.UnionWith(current); current = new HashSet<Coordinate2D>(branch.Starts);
                }
                else if (c == ')')
                {
                    if (branches.Count == 0) throw new FormatException("Unmatched closing group.");
                    var branch = branches.Pop(); branch.Ends.UnionWith(current); current = branch.Ends;
                }
                else
                {
                    var delta = c switch { 'N' => new Coordinate2D(0, -1), 'E' => new Coordinate2D(1, 0),
                        'S' => new Coordinate2D(0, 1), 'W' => new Coordinate2D(-1, 0), _ => throw new FormatException("Unknown maze direction.") };
                    var next = new HashSet<Coordinate2D>();
                    foreach (var position in current)
                    {
                        var destination = position + delta;
                        graph.TryAdd(destination, new HashSet<Coordinate2D>());
                        graph[position].Add(destination); graph[destination].Add(position); next.Add(destination);
                    }
                    current = next;
                }
            }
            if (branches.Count > 0) throw new FormatException("Unclosed maze group.");
            return GraphAlgorithms.BreadthFirstDistances(origin, p => graph[p]);
        }
    }
}
