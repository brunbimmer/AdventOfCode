using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using AdventFileIO;
using CommonAlgorithms;

namespace AdventOfCode
{
    [AdventOfCode(Year = 2023, Day = 22)]
    public class Year2023Day22 : IAdventOfCode
    {
        private readonly AdventOfCodeAttribute puzzle;
        public Stopwatch _SW { get; set; } = new Stopwatch();

        public Year2023Day22()
        {
            puzzle = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
        }

        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var files = FileIOHelper.getInstance();
            string file = files.InitFileInput(puzzle.Year, puzzle.Day, puzzle.OverrideTestFile ?? path);
            string[] lines = files.ReadDataAsLines(file);

            _SW.Restart();
            var (above, supportCounts) = SettleBricks(lines);
            int part1 = above.Count(bricks => bricks.All(brick => supportCounts[brick] > 1));
            _SW.Stop();
            output.WritePart(1, part1, trackTime ? _SW.Elapsed : null, "Safely Removable Bricks");

            _SW.Restart();
            long part2 = CountFallingBricks(above, supportCounts);
            _SW.Stop();
            output.WritePart(2, part2, trackTime ? _SW.Elapsed : null, "Sum of Falling Bricks");
        }

        private static (List<int>[] Above, int[] SupportCounts) SettleBricks(string[] lines)
        {
            Box3D[] bricks = lines.Select(ParseBrick).OrderBy(brick => brick.MinZ).ToArray();
            var above = new List<int>[bricks.Length];
            var supportCounts = new int[bricks.Length];
            var settledTops = new long[bricks.Length];
            var supports = new List<int>();

            for (int current = 0; current < bricks.Length; current++)
            {
                Box3D brick = bricks[current];
                long highestSupport = 0;
                supports.Clear();

                // All overlapping bricks at the highest contact level support this brick.
                for (int below = 0; below < current; below++)
                {
                    long top = settledTops[below];
                    if (top < highestSupport || !FootprintsOverlap(brick, bricks[below]))
                        continue;

                    if (top > highestSupport)
                    {
                        highestSupport = top;
                        supports.Clear();
                    }

                    supports.Add(below);
                }

                settledTops[current] = highestSupport + (brick.MaxZ - brick.MinZ + 1);
                above[current] = new List<int>();
                supportCounts[current] = supports.Count;
                foreach (int support in supports)
                    above[support].Add(current);
            }

            return (above, supportCounts);
        }

        private static long CountFallingBricks(List<int>[] above, int[] supportCounts)
        {
            long total = 0;
            var remaining = new int[supportCounts.Length];
            var fallen = new Queue<int>();
            for (int removed = 0; removed < above.Length; removed++)
            {
                supportCounts.CopyTo(remaining, 0);
                fallen.Enqueue(removed);
                while (fallen.TryDequeue(out int support))
                {
                    foreach (int brick in above[support])
                    {
                        if (--remaining[brick] != 0)
                            continue;

                        total++;
                        fallen.Enqueue(brick);
                    }
                }
            }

            return total;
        }

        private static bool FootprintsOverlap(Box3D a, Box3D b) =>
            a.MinX <= b.MaxX && b.MinX <= a.MaxX && a.MinY <= b.MaxY && b.MinY <= a.MaxY;

        private static Box3D ParseBrick(string line)
        {
            long[] coordinates = Array.ConvertAll(line.Split(',', '~'), long.Parse);
            var (x1, y1, z1, x2, y2, z2) =
                (coordinates[0], coordinates[1], coordinates[2], coordinates[3], coordinates[4], coordinates[5]);
            return new Box3D(Math.Min(x1, x2), Math.Min(y1, y2), Math.Min(z1, z2),
                Math.Max(x1, x2), Math.Max(y1, y2), Math.Max(z1, z2));
        }
    }
}
