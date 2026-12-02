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
    [AdventOfCode(Year = 2019, Day = 10)]
    public class Year2019Day10 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2019, 10, attribute.OverrideTestFile ?? path);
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
                var asteroids = ParseMap(input);
                var station = asteroids.Select(p => (Position: p, Count: asteroids.Where(q => q != p).Select(q => p.Vector(q).PrimitiveDirection()).Distinct().Count()))
                    .OrderByDescending(p => p.Count).First();
                Report(1, station.Count, "Asteroids visible from the best monitoring station");
                var target = Vaporize(asteroids, station.Position).Skip(199).FirstOrDefault()
                    ?? throw new InvalidOperationException("There are fewer than 200 asteroids to vaporize.");
                Report(2, 100 * target.X + target.Y, "100 × X + Y of the 200th Asteroid Vaporized");
            }
            finally { _SW.Stop(); }
        }
        private static Coordinate2D[] ParseMap(string[] input) => input.SelectMany((row, y) => row.Select((c, x) => (c, x, y)))
            .Where(p => p.c == '#').Select(p => new Coordinate2D(p.x, p.y)).ToArray();
        private static IEnumerable<Coordinate2D> Vaporize(Coordinate2D[] asteroids, Coordinate2D station)
        {
            var rays = asteroids.Where(p => p != station).GroupBy(p => station.Vector(p).PrimitiveDirection())
                .OrderBy(group => (Math.Atan2(group.Key.X, -group.Key.Y) + 2 * Math.PI) % (2 * Math.PI))
                .Select(group => new Queue<Coordinate2D>(group.OrderBy(p => { long x = p.X - station.X, y = p.Y - station.Y; return x * x + y * y; }))).ToArray();
            while (rays.Any(ray => ray.Count > 0))
                foreach (var ray in rays) if (ray.TryDequeue(out var asteroid)) yield return asteroid;
        }
    }
}
