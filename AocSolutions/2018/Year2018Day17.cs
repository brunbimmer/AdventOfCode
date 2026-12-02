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
    [AdventOfCode(Year = 2018, Day = 17)]
    public class Year2018Day17 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2018, 17, attribute.OverrideTestFile ?? path);
            string[] input = File.ReadAllLines(file);
            void Report(int part, object answer, string description)
            {
                _SW.Stop();
                output.WritePart(part, answer, trackTime ? _SW.Elapsed : null, description);
                if (part == 1) _SW.Restart();
            }
            _SW.Restart();
            var clay = new HashSet<Coordinate2D>();
            foreach (string line in input.Where(s => s.Length > 0))
            {
                int[] n = IntUtilities.ExtractIntegers(line);
                for (int v = n[1]; v <= n[2]; v++) clay.Add(line[0] == 'x' ? new Coordinate2D(n[0], v) : new Coordinate2D(v, n[0]));
            }
            var result = Water(clay);
            Report(1, result.Reached, "Tiles reached by the spring water");
            Report(2, result.Retained, "Tiles containing retained water");
        }
        private static (int Reached, int Retained) Water(HashSet<Coordinate2D> clay)
        {
            int minY = clay.Min(p => p.Y), maxY = clay.Max(p => p.Y);
            var flowing = new HashSet<Coordinate2D>(); var settled = new HashSet<Coordinate2D>();
            bool Fill(int x, int y)
            {
                if (y > maxY) return false;
                var here = new Coordinate2D(x, y);
                if (clay.Contains(here) || settled.Contains(here)) return true;
                if (!flowing.Add(here)) return false;
                if (!Fill(x, y + 1)) return false;
                int left = x, right = x; bool leftWall = false, rightWall = false;
                while (true)
                {
                    if (clay.Contains(new Coordinate2D(left - 1, y))) { leftWall = true; break; }
                    left--; flowing.Add(new Coordinate2D(left, y));
                    if (!Fill(left, y + 1)) break;
                }
                while (true)
                {
                    if (clay.Contains(new Coordinate2D(right + 1, y))) { rightWall = true; break; }
                    right++; flowing.Add(new Coordinate2D(right, y));
                    if (!Fill(right, y + 1)) break;
                }
                if (!leftWall || !rightWall) return false;
                for (int column = left; column <= right; column++)
                { var p = new Coordinate2D(column, y); flowing.Remove(p); settled.Add(p); }
                return true;
            }
            Fill(500, 0);
            return (flowing.Concat(settled).Count(p => p.Y >= minY && p.Y <= maxY), settled.Count(p => p.Y >= minY && p.Y <= maxY));
        }
    }
}
