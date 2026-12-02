using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using AdventFileIO;

namespace AdventOfCode
{
    [AdventOfCode(Year = 2023, Day = 5)]
    public class Year2023Day05 : IAdventOfCode
    {
        private readonly AdventOfCodeAttribute puzzle;
        public Stopwatch _SW { get; set; } = new Stopwatch();

        // Ranges include Start and exclude End, so a length of n covers exactly n values.
        private readonly record struct SeedRange(long Start, long End);
        private readonly record struct Mapping(SeedRange Source, long Destination);
        private static readonly string[] MapOrder =
        {
            "seed-to-soil", "soil-to-fertilizer", "fertilizer-to-water", "water-to-light",
            "light-to-temperature", "temperature-to-humidity", "humidity-to-location"
        };

        public Year2023Day05()
        {
            puzzle = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
        }

        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var files = FileIOHelper.getInstance();
            string file = files.InitFileInput(puzzle.Year, puzzle.Day, puzzle.OverrideTestFile ?? path);
            var (seeds, maps) = ParseInput(files.ReadDataAsLines(file));

            _SW.Restart();
            long part1 = FindLowestLocation(seeds.Select(seed => new SeedRange(seed, checked(seed + 1))), maps);
            _SW.Stop();
            output.WritePart(1, part1, trackTime ? _SW.Elapsed : null, "Lowest Location");

            _SW.Restart();
            var seedRanges = seeds.Chunk(2)
                .Where(pair => pair[1] > 0)
                .Select(pair => new SeedRange(pair[0], checked(pair[0] + pair[1])));
            long part2 = FindLowestLocation(seedRanges, maps);
            _SW.Stop();
            output.WritePart(2, part2, trackTime ? _SW.Elapsed : null, "Lowest Location from Seed Ranges");
        }

        private static (long[] Seeds, Mapping[][] Maps) ParseInput(string[] lines)
        {
            const string mapSuffix = " map:";
            long[] seeds = ParseNumbers(lines[0][(lines[0].IndexOf(':') + 1)..]);
            var maps = new Dictionary<string, List<Mapping>>();
            List<Mapping> current = null;
            foreach (string rawLine in lines.Skip(1))
            {
                string line = rawLine.Trim();
                if (line.Length == 0)
                    continue;

                if (line.EndsWith(mapSuffix, StringComparison.Ordinal))
                {
                    current = new List<Mapping>();
                    maps.Add(line[..^mapSuffix.Length], current);
                }
                else
                {
                    long[] values = ParseNumbers(line);
                    if (values[2] > 0)
                        current.Add(new Mapping(new SeedRange(values[1], checked(values[1] + values[2])), values[0]));
                }
            }

            return (seeds, MapOrder.Select(name => maps[name].OrderBy(mapping => mapping.Source.Start).ToArray()).ToArray());
        }

        private static long[] ParseNumbers(string line) =>
            Array.ConvertAll(line.Split((char[])null, StringSplitOptions.RemoveEmptyEntries), long.Parse);

        private static long FindLowestLocation(IEnumerable<SeedRange> ranges, Mapping[][] maps)
        {
            foreach (Mapping[] map in maps)
                ranges = ApplyMap(ranges, map);
            return ranges.Min(range => range.Start);
        }

        private static IEnumerable<SeedRange> ApplyMap(IEnumerable<SeedRange> ranges, Mapping[] map)
        {
            foreach (SeedRange range in ranges)
            {
                long cursor = range.Start;
                foreach (Mapping mapping in map)
                {
                    if (mapping.Source.End <= cursor)
                        continue;
                    if (mapping.Source.Start >= range.End)
                        break;

                    // Gaps keep their original values, and overlaps translate by a fixed offset.
                    long start = Math.Max(cursor, mapping.Source.Start);
                    if (cursor < start)
                        yield return new SeedRange(cursor, start);

                    long end = Math.Min(range.End, mapping.Source.End);
                    long mappedStart = checked(mapping.Destination + (start - mapping.Source.Start));
                    yield return new SeedRange(mappedStart, checked(mappedStart + (end - start)));

                    cursor = end;
                    if (cursor == range.End)
                        break;
                }

                if (cursor < range.End)
                    yield return new SeedRange(cursor, range.End);
            }
        }
    }
}
