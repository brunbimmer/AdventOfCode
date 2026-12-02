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
    [AdventOfCode(Year = 2018, Day = 18)]
    public class Year2018Day18 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2018, 18, attribute.OverrideTestFile ?? path);
            string[] input = File.ReadAllLines(file);
            void Report(int part, object answer, string description)
            {
                _SW.Stop();
                output.WritePart(part, answer, trackTime ? _SW.Elapsed : null, description);
                if (part == 1) _SW.Restart();
            }
            _SW.Restart();
            Report(1, ResourceValue(input, 10), "Lumber collection resource value after ten minutes");
            Report(2, ResourceValue(input, 1000000000), "Resource value after one billion minutes");
        }
        private static long ResourceValue(string[] input, long minutes)
        {
            var grid = input.Select(s => s.ToCharArray()).ToArray(); int height = grid.Length, width = grid[0].Length;
            if (grid.Any(row => row.Length != width)) throw new FormatException("The lumber area must be rectangular.");
            var cycles = new CycleDetector<string>();
            for (long minute = 0; minute < minutes; minute++)
            {
                string state = string.Concat(grid.Select(row => new string(row)));
                if (cycles.TryFindCycle(state, minute, 0, out long period, out _))
                {
                    minute += (minutes - minute) / period * period;
                    if (minute == minutes) break;
                }
                var next = grid.Select(row => new char[row.Length]).ToArray();
                for (int y = 0; y < height; y++)
                    for (int x = 0; x < width; x++)
                    {
                        int trees = 0, yards = 0;
                        for (int dy = -1; dy <= 1; dy++)
                            for (int dx = -1; dx <= 1; dx++)
                            {
                                if ((dx == 0 && dy == 0) || y + dy < 0 || y + dy >= height || x + dx < 0 || x + dx >= width) continue;
                                if (grid[y + dy][x + dx] == '|') trees++;
                                if (grid[y + dy][x + dx] == '#') yards++;
                            }
                        next[y][x] = grid[y][x] switch { '.' => trees >= 3 ? '|' : '.', '|' => yards >= 3 ? '#' : '|',
                            '#' => yards >= 1 && trees >= 1 ? '#' : '.', _ => throw new FormatException("Unknown acre type.") };
                    }
                grid = next;
            }
            return (long)grid.Sum(row => row.Count(c => c == '|')) * grid.Sum(row => row.Count(c => c == '#'));
        }
    }
}
