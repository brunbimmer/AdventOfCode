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
    [AdventOfCode(Year = 2024, Day = 14)]
    public class Year2024Day14 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2024, 14, attribute.OverrideTestFile ?? path);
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
                var robots = input.Where(s => s.Length > 0).Select(IntUtilities.ExtractLongs).ToArray();
                Report(1, SafetyFactor(robots, 101, 103, 100), "Safety factor after one hundred seconds");
                int time = TreeTime(robots, 101, 103);
                Report(2, time, "Seconds until the robot tree formation");
                output.WriteDiagnostic("Tree candidate at second " + time + Environment.NewLine + Render(robots, 101, 103, time));
            }
            finally { _SW.Stop(); }
        }
        private static int Wrap(long value, int size) => (int)((value % size + size) % size);
        private static Coordinate2D Position(long[] robot, int width, int height, int time)
        {
            return new Coordinate2D(Wrap(robot[0] + robot[2] * time, width), Wrap(robot[1] + robot[3] * time, height));
        }
        private static long SafetyFactor(long[][] robots, int width, int height, int time)
        {
            var quadrants = new long[4];
            foreach (var robot in robots)
            {
                var p = Position(robot, width, height, time);
                if (p.X == width / 2 || p.Y == height / 2) continue;
                quadrants[(p.X > width / 2 ? 1 : 0) + (p.Y > height / 2 ? 2 : 0)]++;
            }
            return quadrants.Aggregate(1L, (product, count) => checked(product * count));
        }
        private static int TreeTime(long[][] robots, int width, int height)
        {
            if (robots.Length == 0) throw new ArgumentException("At least one robot is required.");
            int period = checked((int)Numerics.Lcm(width, height)); long bestArea = long.MaxValue; int bestNeighbors = -1, bestTime = 0;
            var occupied = new int[checked(width * height)]; var positions = new int[robots.Length];
            // Every configuration repeats within this period. A tree forms many adjacent pairs;
            // keep the image as a diagnostic because the puzzle defines the pattern visually.
            for (int time = 0; time < period; time++)
            {
                int stamp = time + 1, count = 0, minX = width, maxX = -1, minY = height, maxY = -1;
                foreach (var robot in robots)
                {
                    int x = Wrap(robot[0] + robot[2] * time, width), y = Wrap(robot[1] + robot[3] * time, height), index = y * width + x;
                    if (occupied[index] == stamp) continue;
                    occupied[index] = stamp; positions[count++] = index;
                    minX = Math.Min(minX, x); maxX = Math.Max(maxX, x); minY = Math.Min(minY, y); maxY = Math.Max(maxY, y);
                }
                long area = (long)(maxX - minX + 1) * (maxY - minY + 1); int neighbors = 0;
                for (int i = 0; i < count; i++)
                {
                    int index = positions[i];
                    if (index % width + 1 < width && occupied[index + 1] == stamp) neighbors++;
                    if (index / width + 1 < height && occupied[index + width] == stamp) neighbors++;
                }
                if (neighbors > bestNeighbors || neighbors == bestNeighbors && area < bestArea) { bestArea = area; bestNeighbors = neighbors; bestTime = time; }
            }
            return bestTime;
        }
        private static string Render(long[][] robots, int width, int height, int time)
        {
            var points = robots.Select(r => Position(r, width, height, time)).ToHashSet();
            return string.Join(Environment.NewLine, Enumerable.Range(0, height).Select(y =>
                new string(Enumerable.Range(0, width).Select(x => points.Contains(new Coordinate2D(x, y)) ? '#' : '.').ToArray())));
        }
    }
}
