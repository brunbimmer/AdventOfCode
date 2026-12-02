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
    [AdventOfCode(Year = 2018, Day = 8)]
    public class Year2018Day08 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2018, 8, attribute.OverrideTestFile ?? path);
            string[] input = File.ReadAllLines(file);
            void Report(int part, object answer, string description)
            {
                _SW.Stop();
                output.WritePart(part, answer, trackTime ? _SW.Elapsed : null, description);
                if (part == 1) _SW.Restart();
            }
            _SW.Restart();
            int[] data = IntUtilities.ExtractIntegers(string.Join(" ", input)); int index = 0;
            var result = ReadNode(data, ref index);
            if (index != data.Length) throw new FormatException("Trailing data after the root node.");
            Report(1, result.Sum, "Sum of all metadata entries");
            Report(2, result.Value, "Value of the root node");
        }
        private static (long Sum, long Value) ReadNode(int[] data, ref int index)
        {
            if (index + 2 > data.Length) throw new FormatException("Truncated node header.");
            int children = data[index++], entries = data[index++];
            if (children < 0 || entries < 0) throw new FormatException("Negative node size.");
            var values = new long[children]; long sum = 0, value = 0;
            for (int c = 0; c < children; c++) { var node = ReadNode(data, ref index); sum += node.Sum; values[c] = node.Value; }
            if (index + entries > data.Length) throw new FormatException("Truncated metadata.");
            for (int m = 0; m < entries; m++)
            {
                int entry = data[index++]; sum += entry;
                value += children == 0 ? entry : entry > 0 && entry <= children ? values[entry - 1] : 0;
            }
            return (sum, value);
        }
    }
}
