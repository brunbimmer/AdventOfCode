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
    [AdventOfCode(Year = 2019, Day = 24)]
    public class Year2019Day24 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2019, 24, attribute.OverrideTestFile ?? path);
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
                uint initial = ReadBugs(input);
                var seen = new HashSet<uint>(); uint state = initial;
                while (seen.Add(state)) state = BugStep(state);
                Report(1, state, "Biodiversity rating of the first repeated bug layout");
                Report(2, RecursiveBugs(initial, 200), "Bugs after two hundred recursive minutes");
            }
            finally { _SW.Stop(); }
        }
        private static uint ReadBugs(string[] input)
        {
            if (input.Length != 5 || input.Any(row => row.Length != 5)) throw new FormatException("Expected a 5 by 5 bug grid.");
            uint result = 0;
            for (int y = 0; y < 5; y++) for (int x = 0; x < 5; x++)
                if (input[y][x] == '#') result |= 1U << (5 * y + x);
                else if (input[y][x] != '.' && !(x == 2 && y == 2 && input[y][x] == '?')) throw new FormatException("Unknown bug-grid tile.");
            return result;
        }
        private static uint BugStep(uint state)
        {
            uint next = 0;
            for (int y = 0; y < 5; y++) for (int x = 0; x < 5; x++)
            {
                int count = 0;
                foreach (var p in new Coordinate2D(x, y).Neighbours())
                    if (p.X >= 0 && p.X < 5 && p.Y >= 0 && p.Y < 5 && (state & (1U << (p.Y * 5 + p.X))) != 0) count++;
                bool bug = (state & (1U << (y * 5 + x))) != 0;
                if (count == 1 || !bug && count == 2) next |= 1U << (y * 5 + x);
            }
            return next;
        }
        private static IEnumerable<Coordinate3D> RecursiveNeighbors(Coordinate3D p)
        {
            foreach (var next in new Coordinate2D(p.X, p.Y).Neighbours())
            {
                if (next.X < 0) yield return new Coordinate3D(1, 2, p.Z - 1);
                else if (next.X >= 5) yield return new Coordinate3D(3, 2, p.Z - 1);
                else if (next.Y < 0) yield return new Coordinate3D(2, 1, p.Z - 1);
                else if (next.Y >= 5) yield return new Coordinate3D(2, 3, p.Z - 1);
                else if (next.X == 2 && next.Y == 2)
                    for (int offset = 0; offset < 5; offset++)
                        yield return new Coordinate3D(p.X == 1 ? 0 : p.X == 3 ? 4 : offset, p.Y == 1 ? 0 : p.Y == 3 ? 4 : offset, p.Z + 1);
                else yield return new Coordinate3D(next.X, next.Y, p.Z);
            }
        }
        private static int RecursiveBugs(uint initial, int minutes)
        {
            var bugs = new HashSet<Coordinate3D>();
            for (int y = 0; y < 5; y++) for (int x = 0; x < 5; x++)
                if ((x != 2 || y != 2) && (initial & (1U << (y * 5 + x))) != 0) bugs.Add(new Coordinate3D(x, y, 0));
            for (int minute = 0; minute < minutes; minute++)
            {
                var counts = new Dictionary<Coordinate3D, int>();
                foreach (var bug in bugs) foreach (var p in RecursiveNeighbors(bug)) counts[p] = counts.GetValueOrDefault(p) + 1;
                bugs = counts.Where(p => p.Value == 1 || p.Value == 2 && !bugs.Contains(p.Key)).Select(p => p.Key).ToHashSet();
            }
            return bugs.Count;
        }
    }
}
