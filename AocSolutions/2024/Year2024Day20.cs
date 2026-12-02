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
    [AdventOfCode(Year = 2024, Day = 20)]
    public class Year2024Day20 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2024, 20, attribute.OverrideTestFile ?? path);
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
                var race = Race(input);
                Report(1, CountCheats(race, 2, 100), "Cheats Up to 2 ps Saving at Least 100 ps");
                Report(2, CountCheats(race, 20, 100), "Cheats Up to 20 ps Saving at Least 100 ps");
            }
            finally { _SW.Stop(); }
        }
        private sealed record RaceMap(Dictionary<Coordinate2D, int> FromStart, Dictionary<Coordinate2D, int> ToEnd, int Baseline);
        private static RaceMap Race(string[] input)
        {
            var tiles = input.SelectMany((row, y) => row.Select((c, x) => (p: new Coordinate2D(x, y), c))).Where(p => p.c != '#').ToArray();
            var floor = tiles.Select(p => p.p).ToHashSet(); var start = tiles.Single(p => p.c == 'S').p; var end = tiles.Single(p => p.c == 'E').p;
            IEnumerable<Coordinate2D> Neighbors(Coordinate2D p) => p.Neighbours().Where(floor.Contains);
            var fromStart = GraphAlgorithms.BreadthFirstDistances(start, Neighbors); var toEnd = GraphAlgorithms.BreadthFirstDistances(end, Neighbors);
            if (!fromStart.TryGetValue(end, out int baseline)) throw new InvalidOperationException("The racetrack has no normal route to the finish.");
            return new RaceMap(fromStart, toEnd, baseline);
        }
        private static long CountCheats(RaceMap race, int duration, int minimumSaving)
        {
            long count = 0;
            foreach (var start in race.FromStart)
                for (int dy = -duration; dy <= duration; dy++)
                    for (int dx = -(duration - Math.Abs(dy)); dx <= duration - Math.Abs(dy); dx++)
                    {
                        int distance = Math.Abs(dx) + Math.Abs(dy); if (distance == 0) continue;
                        var end = start.Key + new Coordinate2D(dx, dy);
                        if (race.ToEnd.TryGetValue(end, out int remaining) && (long)race.Baseline - start.Value - distance - remaining >= minimumSaving) count++;
                    }
            return count;
        }
    }
}
