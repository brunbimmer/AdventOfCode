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
    [AdventOfCode(Year = 2018, Day = 6)]
    public class Year2018Day06 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2018, 6, attribute.OverrideTestFile ?? path);
            string[] input = File.ReadAllLines(file);
            void Report(int part, object answer, string description)
            {
                _SW.Stop();
                output.WritePart(part, answer, trackTime ? _SW.Elapsed : null, description);
                if (part == 1) _SW.Restart();
            }
            _SW.Restart();
            var points = input.Where(s => s.Length > 0).Select(IntUtilities.ExtractIntegers).Select(n => new Coordinate2D(n[0], n[1])).ToArray();
            Report(1, LargestArea(points), "Largest finite coordinate area");
            Report(2, SafeRegion(points, 10000), "Region Size with Total Distance Below 10,000");
        }
        private static int LargestArea(Coordinate2D[] points)
        {
            int minX = points.Min(p => p.X), maxX = points.Max(p => p.X), minY = points.Min(p => p.Y), maxY = points.Max(p => p.Y);
            var area = new int[points.Length]; var infinite = new HashSet<int>();
            for (int y = minY; y <= maxY; y++)
                for (int x = minX; x <= maxX; x++)
                {
                    int distance = int.MaxValue, owner = -1;
                    var here = new Coordinate2D(x, y);
                    for (int i = 0; i < points.Length; i++)
                    {
                        int d = here.ManhattenDistance(points[i]);
                        if (d < distance) { distance = d; owner = i; }
                        else if (d == distance) owner = -1;
                    }
                    if (owner < 0) continue;
                    area[owner]++;
                    if (x == minX || x == maxX || y == minY || y == maxY) infinite.Add(owner);
                }
            return Enumerable.Range(0, points.Length).Where(i => !infinite.Contains(i)).Select(i => area[i]).DefaultIfEmpty().Max();
        }
        private static long SafeRegion(Coordinate2D[] points, int threshold)
        {
            int margin = threshold / points.Length + 1;
            long[] sumsY = Enumerable.Range(points.Min(p => p.Y) - margin, points.Max(p => p.Y) - points.Min(p => p.Y) + 2 * margin + 1)
                .Select(y => points.Sum(p => Math.Abs((long)p.Y - y))).OrderBy(n => n).ToArray();
            long count = 0;
            for (int x = points.Min(p => p.X) - margin; x <= points.Max(p => p.X) + margin; x++)
            {
                long limit = threshold - points.Sum(p => Math.Abs((long)p.X - x));
                int low = 0, high = sumsY.Length;
                while (low < high) { int mid = (low + high) / 2; if (sumsY[mid] < limit) low = mid + 1; else high = mid; }
                count += low;
            }
            return count;
        }
    }
}
