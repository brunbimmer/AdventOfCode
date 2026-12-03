using System.Collections.Generic;
using System.Diagnostics;
using AdventFileIO;

namespace AdventOfCode
{
    [AdventOfCode(Year = Year, Day = Day)]
    public class Year2026Day03 : IAdventOfCode
    {
        private const int Year = 2026;
        private const int Day = 3;

        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var fileIO = FileIOHelper.getInstance();
            string file = fileIO.InitFileInput(Year, Day, path);
            string[] forest = fileIO.ReadDataAsLines(file);

            var stopwatch = Stopwatch.StartNew();
            var trees = new List<(int X, int Y)>();
            for (int y = 0; y < forest.Length; y++)
            {
                for (int x = 0; x < forest[y].Length; x++)
                {
                    if (forest[y][x] == '#')
                        trees.Add((x, y));
                }
            }

            long part1 = CountAlignedSquares(forest, trees);
            stopwatch.Stop();
            output.WritePart(1, part1, trackTime ? stopwatch.Elapsed : null, "Grid-aligned squares");

            stopwatch.Restart();
            long part2 = part1 + CountTiltedSquares(forest, trees);
            stopwatch.Stop();
            output.WritePart(2, part2, trackTime ? stopwatch.Elapsed : null, "Squares at any angle");
        }

        // Part 1 uses each same-row tree pair as a possible top edge. Check for
        // trees directly below both ends, at a depth equal to the edge length.
        private static long CountAlignedSquares(string[] forest, List<(int X, int Y)> trees)
        {
            long count = 0;
            for (int first = 0; first < trees.Count; first++)
            {
                var (x, y) = trees[first];
                // Trees are stored in row order, so all later trees in this row lie to the right.
                for (int second = first + 1; second < trees.Count && trees[second].Y == y; second++)
                {
                    int right = trees[second].X;
                    int bottom = y + (right - x);
                    if (HasTree(forest, right, bottom) && HasTree(forest, x, bottom))
                        count++;
                }
            }

            return count;
        }

        // Part 2 adds tilted squares to the Part 1 count. Each tilted square has
        // one down-right edge from its topmost corner. Rotate that edge by 90 degrees
        // and add the resulting offset to both endpoints to find the other corners.
        private static long CountTiltedSquares(string[] forest, List<(int X, int Y)> trees)
        {
            long count = 0;
            for (int first = 0; first < trees.Count; first++)
            {
                var (x, y) = trees[first];
                for (int second = first + 1; second < trees.Count; second++)
                {
                    var (nextX, nextY) = trees[second];
                    int dx = nextX - x;
                    int dy = nextY - y;
                    if (dx > 0 && dy > 0 &&
                        HasTree(forest, x - dy, y + dx) && HasTree(forest, nextX - dy, nextY + dx))
                    {
                        count++;
                    }
                }
            }

            return count;
        }

        private static bool HasTree(string[] forest, int x, int y)
        {
            return (uint)y < (uint)forest.Length && (uint)x < (uint)forest[y].Length && forest[y][x] == '#';
        }
    }
}
