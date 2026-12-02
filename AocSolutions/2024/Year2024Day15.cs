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
    [AdventOfCode(Year = 2024, Day = 15)]
    public class Year2024Day15 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2024, 15, attribute.OverrideTestFile ?? path);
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
                int separator = Array.FindIndex(input, string.IsNullOrWhiteSpace);
                if (separator < 0) throw new FormatException("The warehouse map and movements need a blank separator.");
                string[] map = input.Take(separator).ToArray(); string movements = string.Concat(input.Skip(separator + 1));
                Report(1, Warehouse(map, movements, false), "Sum of box GPS coordinates");
                Report(2, Warehouse(map, movements, true), "Sum of widened-box GPS coordinates");
            }
            finally { _SW.Stop(); }
        }
        private static long Warehouse(string[] map, string movements, bool wide)
        {
            int boxWidth = wide ? 2 : 1; var walls = new HashSet<Coordinate2D>(); var floor = new HashSet<Coordinate2D>(); var boxes = new HashSet<Coordinate2D>();
            Coordinate2D robot = null;
            for (int y = 0; y < map.Length; y++)
                for (int x = 0; x < map[y].Length; x++)
                {
                    var p = new Coordinate2D(x * boxWidth, y); char tile = map[y][x];
                    if (tile != '#' && tile != '.' && tile != '@' && tile != 'O') throw new FormatException("Unknown warehouse tile.");
                    for (int offset = 0; offset < boxWidth; offset++)
                        (tile == '#' ? walls : floor).Add(p + new Coordinate2D(offset, 0));
                    if (tile == 'O') boxes.Add(p);
                    if (tile == '@') { if (robot != null) throw new FormatException("Multiple warehouse robots."); robot = p; }
                }
            if (robot == null) throw new FormatException("No warehouse robot.");
            Coordinate2D BoxAt(Coordinate2D p) => boxes.Contains(p) ? p : wide && boxes.Contains(p + new Coordinate2D(-1, 0)) ? p + new Coordinate2D(-1, 0) : null;
            foreach (char command in movements)
            {
                var delta = command switch { '^' => new Coordinate2D(0, -1), 'v' => new Coordinate2D(0, 1),
                    '<' => new Coordinate2D(-1, 0), '>' => new Coordinate2D(1, 0), _ => throw new FormatException("Unknown warehouse movement.") };
                var destination = robot + delta; if (!floor.Contains(destination)) continue;
                var moving = new HashSet<Coordinate2D>(); var queue = new Queue<Coordinate2D>();
                var first = BoxAt(destination); if (first != null) { moving.Add(first); queue.Enqueue(first); }
                bool blocked = false;
                while (queue.TryDequeue(out var box) && !blocked)
                    for (int offset = 0; offset < boxWidth; offset++)
                    {
                        var next = box + new Coordinate2D(offset, 0) + delta;
                        if (!floor.Contains(next)) { blocked = true; break; }
                        var other = BoxAt(next); if (other != null && other != box && moving.Add(other)) queue.Enqueue(other);
                    }
                if (blocked) continue;
                boxes.ExceptWith(moving); boxes.UnionWith(moving.Select(p => p + delta)); robot = destination;
            }
            return boxes.Sum(p => 100L * p.Y + p.X);
        }
    }
}
