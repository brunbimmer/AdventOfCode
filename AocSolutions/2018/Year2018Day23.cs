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
    [AdventOfCode(Year = 2018, Day = 23)]
    public class Year2018Day23 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2018, 23, attribute.OverrideTestFile ?? path);
            string[] input = File.ReadAllLines(file);
            void Report(int part, object answer, string description)
            {
                _SW.Stop();
                output.WritePart(part, answer, trackTime ? _SW.Elapsed : null, description);
                if (part == 1) _SW.Restart();
            }
            _SW.Restart();
            var bots = input.Where(s => s.Length > 0).Select(IntUtilities.ExtractLongs)
                .Select(n => new Bot(new Coordinate3DLong(n[0], n[1], n[2]), n[3])).ToArray();
            if (bots.Any(b => b.Radius < 0)) throw new FormatException("Negative nanobot radius.");
            Bot strongest = bots.OrderByDescending(b => b.Radius).First();
            Report(1, bots.Count(b => b.Position.ManhattanDistance(strongest.Position) <= strongest.Radius), "Nanobots in range of the strongest bot");
            Report(2, BestDistance(bots), "Distance from Origin to Best-Covered Point");
        }
        private sealed record Bot(Coordinate3DLong Position, long Radius);
        private static long BestDistance(Bot[] bots)
        {
            var origin = new Coordinate3DLong(0, 0, 0);
            var bounds = new Box3D(bots.Min(b => b.Position.X - b.Radius), bots.Min(b => b.Position.Y - b.Radius), bots.Min(b => b.Position.Z - b.Radius),
                bots.Max(b => b.Position.X + b.Radius), bots.Max(b => b.Position.Y + b.Radius), bots.Max(b => b.Position.Z + b.Radius));
            var queue = new PriorityQueue<Box3D, (int Count, long Distance, long Size)>();
            void Enqueue(Box3D box)
            {
                int count = bots.Count(b => box.DistanceTo(b.Position) <= b.Radius);
                if (count > 0) queue.Enqueue(box, (-count, box.DistanceTo(origin), box.LongestSide));
            }
            Enqueue(bounds);
            while (queue.TryDequeue(out var box, out _))
            {
                if (box.IsPoint) return box.DistanceTo(origin);
                foreach (var child in box.Split()) Enqueue(child);
            }
            throw new InvalidOperationException("No nanobots were supplied.");
        }
    }
}
