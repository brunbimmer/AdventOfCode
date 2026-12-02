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
    [AdventOfCode(Year = 2024, Day = 18)]
    public class Year2024Day18 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2024, 18, attribute.OverrideTestFile ?? path);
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
                var bytes = input.Where(s => s.Length > 0).Select(IntUtilities.ExtractIntegers).Select(n => new Coordinate2D(n[0], n[1])).ToArray();
                Report(1, Distance(bytes, 71, 1024), "Shortest escape after the first 1024 bytes");
                var blocking = FirstBlocking(bytes, 71);
                Report(2, $"{blocking.X},{blocking.Y}", "First byte that blocks every escape route");
            }
            finally { _SW.Stop(); }
        }
        private static int Distance(Coordinate2D[] bytes, int size, int count)
        {
            var blocked = bytes.Take(count).ToHashSet(); var start = new Coordinate2D(0, 0); var end = new Coordinate2D(size - 1, size - 1);
            if (blocked.Contains(start) || blocked.Contains(end)) throw new InvalidOperationException("A falling byte blocks the entrance or exit.");
            var distances = GraphAlgorithms.BreadthFirstDistances(start, p => p.Neighbours().Where(n => n.X >= 0 && n.X < size && n.Y >= 0 && n.Y < size && !blocked.Contains(n)));
            return distances.TryGetValue(end, out int distance) ? distance : throw new InvalidOperationException("No escape route remains.");
        }
        private static Coordinate2D FirstBlocking(Coordinate2D[] bytes, int size)
        {
            if (size < 1 || bytes.Any(p => p.X < 0 || p.X >= size || p.Y < 0 || p.Y >= size)) throw new ArgumentOutOfRangeException(nameof(size));
            var occurrences = new int[size * size]; foreach (var p in bytes) occurrences[p.Y * size + p.X]++;
            var sets = new DisjointSet(size * size); var open = occurrences.Select(n => n == 0).ToArray();
            void Connect(Coordinate2D p)
            {
                int index = p.Y * size + p.X;
                foreach (var n in p.Neighbours())
                    if (n.X >= 0 && n.X < size && n.Y >= 0 && n.Y < size && open[n.Y * size + n.X]) sets.Union(index, n.Y * size + n.X);
            }
            for (int y = 0; y < size; y++) for (int x = 0; x < size; x++) if (open[y * size + x]) Connect(new Coordinate2D(x, y));
            bool Connected() => open[0] && open[^1] && sets.Find(0) == sets.Find(open.Length - 1);
            if (Connected()) throw new InvalidOperationException("None of the falling bytes blocks every escape route.");
            for (int i = bytes.Length - 1; i >= 0; i--)
            {
                var p = bytes[i]; int index = p.Y * size + p.X;
                if (--occurrences[index] == 0) { open[index] = true; Connect(p); }
                if (Connected()) return p;
            }
            throw new InvalidOperationException("The empty memory grid is disconnected.");
        }
    }
}
