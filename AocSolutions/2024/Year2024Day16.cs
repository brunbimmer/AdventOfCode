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
    [AdventOfCode(Year = 2024, Day = 16)]
    public class Year2024Day16 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2024, 16, attribute.OverrideTestFile ?? path);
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
                var result = Maze(input);
                Report(1, result.Score, "Lowest reindeer-maze score");
                Report(2, result.Tiles, "Tiles on at least one optimal route");
            }
            finally { _SW.Stop(); }
        }
        private readonly record struct ReindeerState(Coordinate2D Position, int Facing);
        private static (long Score, int Tiles) Maze(string[] input)
        {
            var cells = input.SelectMany((row, y) => row.Select((c, x) => (p: new Coordinate2D(x, y), c))).Where(p => p.c != '#').ToArray();
            var floor = cells.Select(p => p.p).ToHashSet(); var start = cells.Single(p => p.c == 'S').p; var end = cells.Single(p => p.c == 'E').p;
            var directions = new[] { new Coordinate2D(1, 0), new Coordinate2D(0, 1), new Coordinate2D(-1, 0), new Coordinate2D(0, -1) };
            IEnumerable<(ReindeerState Next, long Cost)> Neighbors(ReindeerState state, bool reverse)
            {
                yield return (state with { Facing = (state.Facing + 1) % 4 }, 1000);
                yield return (state with { Facing = (state.Facing + 3) % 4 }, 1000);
                var next = state.Position + (reverse ? -directions[state.Facing] : directions[state.Facing]);
                if (floor.Contains(next)) yield return (state with { Position = next }, 1);
            }
            var fromStart = GraphAlgorithms.ShortestDistances(new[] { new ReindeerState(start, 0) }, s => Neighbors(s, false));
            var goals = Enumerable.Range(0, 4).Select(facing => new ReindeerState(end, facing)).ToArray();
            long best = goals.Where(fromStart.ContainsKey).Select(s => fromStart[s]).DefaultIfEmpty(long.MaxValue).Min();
            if (best == long.MaxValue) throw new InvalidOperationException("The reindeer cannot reach the end.");
            var toEnd = GraphAlgorithms.ShortestDistances(goals, s => Neighbors(s, true));
            int tiles = fromStart.Where(p => toEnd.TryGetValue(p.Key, out long remaining) && p.Value + remaining == best).Select(p => p.Key.Position).Distinct().Count();
            return (best, tiles);
        }
    }
}
