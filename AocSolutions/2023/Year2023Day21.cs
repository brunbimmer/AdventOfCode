using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;
using AdventFileIO;

namespace AdventOfCode
{
    [AdventOfCode(Year = 2023, Day = 21)]
    public class Year2023Day21 : IAdventOfCode
    {
        private static readonly (int Row, int Column)[] Directions = { (-1, 0), (1, 0), (0, -1), (0, 1) };
        private readonly AdventOfCodeAttribute puzzle;
        public Stopwatch _SW { get; set; } = new Stopwatch();

        public Year2023Day21()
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
            long part1 = CountReachable(lines, 64, repeat: false);
            _SW.Stop();
            output.WritePart(1, part1, trackTime ? _SW.Elapsed : null, "Garden Plots in 64 Steps");

            _SW.Restart();
            long part2 = CountReachable(lines, 26_501_365, repeat: true);
            _SW.Stop();
            output.WritePart(2, part2, trackTime ? _SW.Elapsed : null, "Plots on the Repeating Map");
        }

        private static long CountReachable(string[] lines, int steps, bool repeat)
        {
            int height = lines.Length;
            int width = lines[0].Length;
            var start = FindStart(lines);
            var visited = new HashSet<(int Row, int Column)> { start };
            var frontier = new Queue<(int Row, int Column)>();
            frontier.Enqueue(start);

            // Sampling at this interval preserves both the map alignment and the step parity.
            int period = checked(height / (int)BigInteger.GreatestCommonDivisor(height, width) * width);
            if (period % 2 != 0)
                period = checked(period * 2);
            int targetRemainder = steps % period;
            long reachable = 0;
            long previousCount = 0;
            long previousDifference = 0;
            long previousSecondDifference = 0;
            int samples = 0;
            int stableSecondDifferences = 0;

            for (int step = 0; ; step++)
            {
                int layerSize = frontier.Count;
                if (layerSize == 0)
                    return visited.Count == 1 ? 0 : reachable;

                // A path of the right parity can use any spare pair of steps to go out and back.
                if (step % 2 == steps % 2)
                    reachable += layerSize;
                if (step == steps)
                    return reachable;

                if (repeat && step % period == targetRemainder)
                {
                    long difference = reachable - previousCount;
                    if (samples >= 2)
                    {
                        long secondDifference = difference - previousDifference;
                        stableSecondDifferences = secondDifference == previousSecondDifference
                            ? stableSecondDifferences + 1 : 1;
                        // Wait for five exact samples whose second differences agree before extrapolating.
                        if (stableSecondDifferences == 3)
                        {
                            long periodsLeft = (steps - step) / period;
                            return checked(reachable + periodsLeft * difference
                                + secondDifference * (periodsLeft * (periodsLeft + 1) / 2));
                        }

                        previousSecondDifference = secondDifference;
                    }

                    samples++;
                    previousCount = reachable;
                    previousDifference = difference;
                }

                for (int i = 0; i < layerSize; i++)
                {
                    var (row, column) = frontier.Dequeue();
                    foreach (var (dr, dc) in Directions)
                    {
                        int nextRow = row + dr;
                        int nextColumn = column + dc;
                        if (!repeat && ((uint)nextRow >= (uint)height || (uint)nextColumn >= (uint)width))
                            continue;

                        int tileRow = repeat ? Wrap(nextRow, height) : nextRow;
                        int tileColumn = repeat ? Wrap(nextColumn, width) : nextColumn;
                        if (lines[tileRow][tileColumn] != '#' && visited.Add((nextRow, nextColumn)))
                            frontier.Enqueue((nextRow, nextColumn));
                    }
                }
            }
        }

        private static (int Row, int Column) FindStart(string[] lines)
        {
            for (int row = 0; row < lines.Length; row++)
            {
                int column = lines[row].IndexOf('S');
                if (column >= 0)
                    return (row, column);
            }

            throw new InvalidOperationException("The map does not contain a starting plot.");
        }

        private static int Wrap(int coordinate, int size)
        {
            int remainder = coordinate % size;
            return remainder < 0 ? remainder + size : remainder;
        }
    }
}
