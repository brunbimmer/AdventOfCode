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
    [AdventOfCode(Year = 2019, Day = 18)]
    public class Year2019Day18 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2019, 18, attribute.OverrideTestFile ?? path);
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
                Report(1, CollectKeys(input, false), "Fewest steps to collect all vault keys");
                Report(2, CollectKeys(input, true), "Fewest steps with four vault robots");
            }
            finally { _SW.Stop(); }
        }
        private readonly record struct VaultState(ulong Robots, uint Keys);
        private readonly record struct KeyEdge(int Target, int Distance, uint Doors);
        private static long CollectKeys(string[] input, bool splitEntrance)
        {
            var grid = input.SelectMany((row, y) => row.Select((c, x) => (Position: new Coordinate2D(x, y), c)))
                .Where(p => p.c != '#' && p.c != ' ').ToDictionary(p => p.Position, p => p.c);
            var starts = grid.Where(p => p.Value == '@').Select(p => p.Key).OrderBy(p => p.Y).ThenBy(p => p.X).ToArray();
            if (splitEntrance && starts.Length == 1)
            {
                var center = starts[0]; grid.Remove(center); foreach (var p in center.Neighbours()) grid.Remove(p);
                starts = new[] { center + new Coordinate2D(-1, -1), center + new Coordinate2D(1, -1), center + new Coordinate2D(-1, 1), center + new Coordinate2D(1, 1) };
                foreach (var p in starts) grid[p] = '@';
            }
            if (starts.Length != 1 && starts.Length != 4) throw new FormatException("Expected one or four vault entrances.");
            var keys = grid.Where(p => p.Value >= 'a' && p.Value <= 'z').OrderBy(p => p.Value).ToArray();
            var nodes = starts.Concat(keys.Select(p => p.Key)).ToArray(); var nodeAt = nodes.Select((p, i) => (p, i)).ToDictionary(p => p.p, p => p.i);
            uint all = keys.Aggregate(0U, (mask, p) => mask | (1U << (p.Value - 'a')));
            var keyAt = nodes.Select(p => grid[p] >= 'a' && grid[p] <= 'z' ? 1U << (grid[p] - 'a') : 0U).ToArray();
            var edges = nodes.Select(_ => new List<KeyEdge>()).ToArray();
            for (int source = 0; source < nodes.Length; source++)
            {
                var queue = new Queue<(Coordinate2D Position, int Distance, uint Doors)>(); queue.Enqueue((nodes[source], 0, 0));
                var seen = new Dictionary<Coordinate2D, List<(int Distance, uint Doors)>> { [nodes[source]] = new() { (0, 0) } };
                while (queue.TryDequeue(out var current))
                    foreach (var next in current.Position.Neighbours())
                    {
                        if (!grid.TryGetValue(next, out char tile)) continue;
                        uint doors = current.Doors | (tile >= 'A' && tile <= 'Z' ? 1U << (tile - 'A') : 0U); int distance = current.Distance + 1;
                        if (!seen.TryGetValue(next, out var visits)) seen[next] = visits = new();
                        if (visits.Any(v => v.Distance <= distance && (v.Doors & doors) == v.Doors)) continue;
                        visits.RemoveAll(v => distance <= v.Distance && (doors & v.Doors) == doors); visits.Add((distance, doors));
                        if (nodeAt.TryGetValue(next, out int target) && target != source)
                        { edges[source].Add(new KeyEdge(target, distance, doors)); continue; }
                        queue.Enqueue((next, distance, doors));
                    }
            }
            var cache = new Dictionary<(int Node, uint Keys), List<(int Target, int Distance)>>();
            List<(int Target, int Distance)> Reachable(int node, uint held)
            {
                if (cache.TryGetValue((node, held), out var found)) return found;
                var result = new List<(int, int)>(); var distances = new Dictionary<int, int> { [node] = 0 };
                var pending = new PriorityQueue<int, int>(); pending.Enqueue(node, 0);
                while (pending.TryDequeue(out int current, out int distance))
                {
                    if (distances[current] != distance) continue;
                    if (keyAt[current] != 0 && (held & keyAt[current]) == 0) { result.Add((current, distance)); continue; }
                    foreach (var edge in edges[current])
                    {
                        if ((edge.Doors & held) != edge.Doors) continue;
                        int nextDistance = distance + edge.Distance;
                        if (distances.TryGetValue(edge.Target, out int best) && best <= nextDistance) continue;
                        distances[edge.Target] = nextDistance; pending.Enqueue(edge.Target, nextDistance);
                    }
                }
                return cache[(node, held)] = result;
            }
            IEnumerable<(VaultState Next, long Cost)> Neighbors(VaultState state)
            {
                for (int robot = 0; robot < starts.Length; robot++)
                {
                    int shift = robot * 6, node = (int)(state.Robots >> shift & 63);
                    foreach (var next in Reachable(node, state.Keys))
                        yield return (new VaultState((state.Robots & ~(63UL << shift)) | ((ulong)next.Target << shift), state.Keys | keyAt[next.Target]), next.Distance);
                }
            }
            ulong initial = 0; for (int robot = 0; robot < starts.Length; robot++) initial |= (ulong)robot << (6 * robot);
            return GraphAlgorithms.ShortestPathCost(new VaultState(initial, 0), s => s.Keys == all, Neighbors);
        }
    }
}
