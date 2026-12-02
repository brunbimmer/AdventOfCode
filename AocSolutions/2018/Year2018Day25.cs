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
    [AdventOfCode(Year = 2018, Day = 25)]
    public class Year2018Day25 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2018, 25, attribute.OverrideTestFile ?? path);
            string[] input = File.ReadAllLines(file);
            void Report(int part, object answer, string description)
            {
                _SW.Stop();
                output.WritePart(part, answer, trackTime ? _SW.Elapsed : null, description);
                if (part == 1) _SW.Restart();
            }
            _SW.Restart();
            var points = input.Where(s => s.Length > 0).Select(IntUtilities.ExtractIntegers).Select(n => new Coordinate4D(n[0], n[1], n[2], n[3])).ToArray();
            var sets = new DisjointSet(points.Length);
            for (int i = 0; i < points.Length; i++)
                for (int j = 0; j < i; j++) if (points[i].ManhattanDistance(points[j]) <= 3) sets.Union(i, j);
            Report(1, sets.ComponentCount, "Number of four-dimensional constellations");
            _SW.Stop();
        }

    }
}
