using System.Diagnostics;
using System.IO;
using AdventFileIO;

namespace AdventOfCode
{
    [AdventOfCode(Year = Year, Day = Day)]
    public class Year2026Day02 : IAdventOfCode
    {
        private const int Year = 2026;
        private const int Day = 2;
        private const string Waypoints = "roygbv";
        private const int Start = 0;

        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var fileIO = FileIOHelper.getInstance();
            string file = fileIO.InitFileInput(Year, Day, path);
            string program = fileIO.ReadDataAsString(file).Trim();

            var stopwatch = Stopwatch.StartNew();
            var counts = new int[Waypoints.Length];
            int current = Start;
            long part1 = 0;
            foreach (char instruction in program)
            {
                int target = Waypoints.IndexOf(instruction);
                if (target < 0)
                    throw new InvalidDataException($"Unknown waypoint color '{instruction}'.");

                part1 += ForwardDistance(current, target);
                counts[target]++;
                current = target;
            }

            stopwatch.Stop();
            output.WritePart(1, part1, trackTime ? stopwatch.Elapsed : null, "Original program distance");

            stopwatch.Restart();
            // A repeated color travels a full cycle. Visiting color groups in reverse
            // order minimizes the distance lost to changes of color.
            current = Start;
            long part2 = 0;
            for (int offset = 0; offset < Waypoints.Length; offset++)
            {
                int target = (Start + Waypoints.Length - offset) % Waypoints.Length;
                if (counts[target] == 0)
                    continue;

                part2 += ForwardDistance(current, target) + (counts[target] - 1L) * Waypoints.Length;
                current = target;
            }

            stopwatch.Stop();
            output.WritePart(2, part2, trackTime ? stopwatch.Elapsed : null, "Maximum reordered program distance");
        }

        private static int ForwardDistance(int current, int target)
        {
            int distance = target - current;
            return distance > 0 ? distance : distance + Waypoints.Length;
        }
    }
}
