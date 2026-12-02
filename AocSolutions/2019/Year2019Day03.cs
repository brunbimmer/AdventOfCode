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
    [AdventOfCode(Year = 2019, Day = 3)]
    public class Year2019Day03 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2019, 3, attribute.OverrideTestFile ?? path);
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
                var first = Trace(input[0]); var second = Trace(input[1]);
                var intersections = first.Keys.Intersect(second.Keys).Where(p => p != new Coordinate2D(0, 0)).ToArray();
                if (intersections.Length == 0) throw new InvalidOperationException("The wires do not intersect away from the central port.");
                Report(1, intersections.Min(p => p.Magnitude()), "Distance to the closest wire intersection");
                Report(2, intersections.Min(p => first[p] + second[p]), "Fewest combined steps to an intersection");
            }
            finally { _SW.Stop(); }
        }
        private static Dictionary<Coordinate2D, long> Trace(string wire)
        {
            var visited = new Dictionary<Coordinate2D, long>(); var position = new Coordinate2D(0, 0); long steps = 0;
            foreach (string move in wire.Split(',', StringSplitOptions.TrimEntries))
            {
                var delta = move[0] switch { 'U' => new Coordinate2D(0, -1), 'D' => new Coordinate2D(0, 1),
                    'L' => new Coordinate2D(-1, 0), 'R' => new Coordinate2D(1, 0), _ => throw new FormatException("Unknown wire direction.") };
                int distance = int.Parse(move.Substring(1));
                if (distance < 0) throw new FormatException("Negative wire length.");
                for (int step = 0; step < distance; step++) { position += delta; steps++; visited.TryAdd(position, steps); }
            }
            return visited;
        }
    }
}
