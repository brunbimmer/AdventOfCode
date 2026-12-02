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
    [AdventOfCode(Year = 2018, Day = 22)]
    public class Year2018Day22 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2018, 22, attribute.OverrideTestFile ?? path);
            string[] input = File.ReadAllLines(file);
            void Report(int part, object answer, string description)
            {
                _SW.Stop();
                output.WritePart(part, answer, trackTime ? _SW.Elapsed : null, description);
                if (part == 1) _SW.Restart();
            }
            _SW.Restart();
            int depth = IntUtilities.ExtractIntegers(input[0])[0]; int[] target = IntUtilities.ExtractIntegers(input[1]);
            var cave = new Cave(depth, new Coordinate2D(target[0], target[1]));
            long risk = 0;
            for (int y = 0; y <= target[1]; y++) for (int x = 0; x <= target[0]; x++) risk += cave.Region(new Coordinate2D(x, y));
            Report(1, risk, "Risk level of the rectangle to the target");
            Report(2, cave.RescueTime(), "Fastest rescue time with the torch");
        }
        private readonly record struct State(Coordinate2D Position, int Tool);
        private sealed class Cave
        {
            private readonly int depth; private readonly Coordinate2D target;
            private readonly Dictionary<Coordinate2D, int> erosion = new();
            public Cave(int depth, Coordinate2D target)
            {
                if (depth < 0 || target.X < 0 || target.Y < 0) throw new ArgumentOutOfRangeException();
                this.depth = depth; this.target = target;
            }
            private int Erosion(Coordinate2D p)
            {
                if (erosion.TryGetValue(p, out int value)) return value;
                long geological = p == new Coordinate2D(0, 0) || p == target ? 0 : p.Y == 0 ? (long)p.X * 16807 : p.X == 0 ? (long)p.Y * 48271
                    : (long)Erosion(new Coordinate2D(p.X - 1, p.Y)) * Erosion(new Coordinate2D(p.X, p.Y - 1));
                return erosion[p] = (int)((geological + depth) % 20183);
            }
            public int Region(Coordinate2D p) => Erosion(p) % 3;
            private IEnumerable<(State Next, long Cost)> Neighbors(State state)
            {
                for (int tool = 0; tool < 3; tool++)
                    if (tool != state.Tool && tool != Region(state.Position)) yield return (new State(state.Position, tool), 7);
                foreach (var p in state.Position.Neighbours())
                    if (p.X >= 0 && p.Y >= 0 && state.Tool != Region(p)) yield return (new State(p, state.Tool), 1);
            }
            public long RescueTime()
            {
                var start = new Coordinate2D(0, 0);
                if (Region(start) == 1 || Region(target) == 1) throw new InvalidOperationException("The torch is not allowed at the mouth or target.");
                return GraphAlgorithms.ShortestPathCost(new State(start, 1), s => s.Position == target && s.Tool == 1,
                    Neighbors, s => s.Position.ManhattenDistance(target) + (s.Tool == 1 ? 0 : 7));
            }
        }
    }
}
