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
    [AdventOfCode(Year = 2018, Day = 3)]
    public class Year2018Day03 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2018, 3, attribute.OverrideTestFile ?? path);
            string[] input = File.ReadAllLines(file);
            void Report(int part, object answer, string description)
            {
                _SW.Stop();
                output.WritePart(part, answer, trackTime ? _SW.Elapsed : null, description);
                if (part == 1) _SW.Restart();
            }
            _SW.Restart();
            var claims = input.Where(s => s.Length > 0).Select(IntUtilities.ExtractIntegers)
                .Select(n => (Id: n[0], Area: new System.Drawing.Rectangle(n[1], n[2], n[3], n[4]))).ToArray();
            int minX = claims.Min(c => c.Area.Left), minY = claims.Min(c => c.Area.Top);
            var counts = new int[claims.Max(c => c.Area.Bottom) - minY, claims.Max(c => c.Area.Right) - minX];
            foreach (var claim in claims)
                for (int y = claim.Area.Top; y < claim.Area.Bottom; y++)
                    for (int x = claim.Area.Left; x < claim.Area.Right; x++)
                        counts[y - minY, x - minX]++;
            Report(1, counts.Cast<int>().Count(n => n > 1), "Square inches claimed more than once");
            var intact = claims.Where(a => claims.All(b => a.Id == b.Id || !a.Area.IntersectsWith(b.Area))).ToArray();
            if (intact.Length != 1) throw new InvalidOperationException("Expected exactly one intact claim.");
            Report(2, intact[0].Id, "ID of the intact claim");
        }

    }
}
