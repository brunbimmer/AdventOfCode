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
    [AdventOfCode(Year = 2019, Day = 20)]
    public class Year2019Day20 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2019, 20, attribute.OverrideTestFile ?? path);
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
                var maze = ParseMaze(input);
                Report(1, MazeDistance(maze, false), "Shortest path through the portal maze");
                Report(2, MazeDistance(maze, true), "Shortest path through recursive portal levels");
            }
            finally { _SW.Stop(); }
        }
        private sealed record Portal(string Label, Coordinate2D Position, bool Outer);
        private sealed record Donut(Portal[] Portals, List<(int Target, int Distance)>[] Corridors, int[] Partners, int Start, int End);
        private readonly record struct PortalState(int Node, int Level);
        private static Donut ParseMaze(string[] input)
        {
            char At(Coordinate2D p) => p.Y < 0 || p.Y >= input.Length || p.X < 0 || p.X >= input[p.Y].Length ? ' ' : input[p.Y][p.X];
            var floor = input.SelectMany((row, y) => row.Select((c, x) => (c, x, y))).Where(p => p.c == '.').Select(p => new Coordinate2D(p.x, p.y)).ToHashSet();
            int minX = floor.Min(p => p.X), maxX = floor.Max(p => p.X), minY = floor.Min(p => p.Y), maxY = floor.Max(p => p.Y);
            var portals = new List<Portal>();
            foreach (var p in floor)
                foreach (var adjacent in p.Neighbours())
                {
                    var delta = adjacent - p; char first = At(adjacent), second = At(adjacent + delta);
                    if (first < 'A' || first > 'Z' || second < 'A' || second > 'Z') continue;
                    string label = delta.X < 0 || delta.Y < 0 ? $"{second}{first}" : $"{first}{second}";
                    portals.Add(new Portal(label, p, p.X == minX || p.X == maxX || p.Y == minY || p.Y == maxY));
                }
            var byPosition = portals.Select((p, i) => (p.Position, i)).ToDictionary(p => p.Position, p => p.i);
            var partners = Enumerable.Repeat(-1, portals.Count).ToArray();
            foreach (var group in portals.Select((p, i) => (p, i)).GroupBy(p => p.p.Label))
            {
                var pair = group.ToArray();
                if (group.Key == "AA" || group.Key == "ZZ") { if (pair.Length != 1) throw new FormatException("Start and end portals must be unique."); }
                else
                {
                    if (pair.Length != 2 || pair[0].p.Outer == pair[1].p.Outer) throw new FormatException("Each portal needs an inner and outer entrance.");
                    partners[pair[0].i] = pair[1].i; partners[pair[1].i] = pair[0].i;
                }
            }
            var corridors = portals.Select(_ => new List<(int Target, int Distance)>()).ToArray();
            for (int source = 0; source < portals.Count; source++)
            {
                var distances = new Dictionary<Coordinate2D, int> { [portals[source].Position] = 0 }; var queue = new Queue<Coordinate2D>(); queue.Enqueue(portals[source].Position);
                while (queue.TryDequeue(out var current))
                    foreach (var next in current.Neighbours())
                    {
                        if (!floor.Contains(next) || !distances.TryAdd(next, distances[current] + 1)) continue;
                        if (byPosition.TryGetValue(next, out int target) && target != source) corridors[source].Add((target, distances[next]));
                        else queue.Enqueue(next);
                    }
            }
            return new Donut(portals.ToArray(), corridors, partners, portals.FindIndex(p => p.Label == "AA"), portals.FindIndex(p => p.Label == "ZZ"));
        }
        private static long MazeDistance(Donut maze, bool recursive)
        {
            if (maze.Start < 0 || maze.End < 0) throw new FormatException("The maze needs AA and ZZ portals.");
            // A shortest balanced route cannot repeat the same entry/exit portal pair at two nested levels:
            // removing that nesting would shorten it. This gives a finite bound even for unsolvable mazes.
            int maxLevel = recursive ? checked(maze.Portals.Length * maze.Portals.Length) : 0;
            bool Allowed(int node, int level) => !recursive || (node == maze.Start || node == maze.End ? level == 0 : !maze.Portals[node].Outer || level > 0);
            IEnumerable<(PortalState Next, long Cost)> Neighbors(PortalState state)
            {
                foreach (var edge in maze.Corridors[state.Node])
                    if (Allowed(edge.Target, state.Level)) yield return (new PortalState(edge.Target, state.Level), edge.Distance);
                int partner = maze.Partners[state.Node];
                if (partner < 0) yield break;
                int level = state.Level + (recursive ? maze.Portals[state.Node].Outer ? -1 : 1 : 0);
                if (level >= 0 && level <= maxLevel && Allowed(partner, level)) yield return (new PortalState(partner, level), 1);
            }
            return GraphAlgorithms.ShortestPathCost(new PortalState(maze.Start, 0), s => s.Node == maze.End && s.Level == 0, Neighbors);
        }
    }
}
