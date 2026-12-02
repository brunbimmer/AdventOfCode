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
    [AdventOfCode(Year = 2018, Day = 11)]
    public class Year2018Day11 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2018, 11, attribute.OverrideTestFile ?? path);
            string[] input = File.ReadAllLines(file);
            void Report(int part, object answer, string description)
            {
                _SW.Stop();
                output.WritePart(part, answer, trackTime ? _SW.Elapsed : null, description);
                if (part == 1) _SW.Restart();
            }
            _SW.Restart();
            int serial = int.Parse(input[0]);
            var values = new long[300, 300];
            for (int y = 1; y <= 300; y++)
                for (int x = 1; x <= 300; x++) { long rack = x + 10; values[y - 1, x - 1] = ((rack * y + serial) * rack / 100 % 10) - 5; }
            var table = new SummedAreaTable(values);
            var first = BestSquare(table, 3, 3);
            Report(1, $"{first.X},{first.Y}", "Top-left coordinate of the best 3 by 3 square");
            var second = BestSquare(table, 1, 300);
            Report(2, $"{second.X},{second.Y},{second.Size}", "Best square coordinate and size");
        }
        private static (int X, int Y, int Size) BestSquare(SummedAreaTable table, int minSize, int maxSize)
        {
            long best = long.MinValue; var result = (X: 0, Y: 0, Size: 0);
            for (int size = minSize; size <= maxSize; size++)
                for (int y = 0; y + size <= table.Rows; y++)
                    for (int x = 0; x + size <= table.Columns; x++)
                    {
                        long power = table.Sum(y, x, size, size);
                        if (power > best) { best = power; result = (x + 1, y + 1, size); }
                    }
            return result;
        }
    }
}
