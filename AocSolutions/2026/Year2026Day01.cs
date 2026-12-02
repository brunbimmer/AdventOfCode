using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using AdventFileIO;

namespace AdventOfCode
{
    [AdventOfCode(Year = Year, Day = Day)]
    public class Year2026Day01 : IAdventOfCode
    {
        private const int Year = 2026;
        private const int Day = 1;

        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            string file = FileIOHelper.getInstance().InitFileInput(Year, Day, path);

            var stopwatch = Stopwatch.StartNew();
            var counts = new Dictionary<int, int>();
            foreach (string line in File.ReadLines(file))
            {
                int id = int.Parse(line);
                counts[id] = counts.GetValueOrDefault(id) + 1;
            }

            if (counts.Count < 3)
                throw new InvalidDataException("At least three distinct container IDs are required.");

            int[] rankedIds = counts.OrderByDescending(entry => entry.Value)
                .Select(entry => entry.Key)
                .ToArray();

            long part1 = rankedIds.Take(3).Aggregate(1L, (product, id) => product * id);
            long part2 = rankedIds.TakeLast(3).Aggregate(1L, (product, id) => product * id);

            stopwatch.Stop();
            output.WritePart(1, part1, trackTime ? stopwatch.Elapsed : null, "Product of three most common IDs");
            output.WritePart(2, part2, trackTime ? stopwatch.Elapsed : null, "Product of three least common IDs");
        }
    }
}
