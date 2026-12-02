using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using BigInteger = System.Numerics.BigInteger;
using AdventFileIO;
using Common;
using CommonAlgorithms;

namespace AdventOfCode
{
    [AdventOfCode(Year = 2024, Day = 12)]
    public class Year2024Day12 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2024, 12, attribute.OverrideTestFile ?? path);
            string[] input = File.ReadAllLines(file);
            void Report(int part, object answer, string description)
            {
                _SW.Stop();
                output.WritePart(part, answer, trackTime ? _SW.Elapsed : null, description);
                if (part == 1) _SW.Restart();
            }
            _SW.Restart();
            try
            {
                var result = Fencing(input);
                Report(1, result.PerimeterPrice, "Total fencing price using region perimeters");
                Report(2, result.SidePrice, "Total fencing price using straight sides");
            }
            finally { _SW.Stop(); }
        }
        private static (long PerimeterPrice, long SidePrice) Fencing(string[] input)
        {
            var garden = input.SelectMany((row, y) => row.Select((c, x) => (Position: new Coordinate2D(x, y), Plant: c)))
                .ToDictionary(p => p.Position, p => p.Plant);
            var unseen = garden.Keys.ToHashSet(); long perimeterPrice = 0, sidePrice = 0;
            while (unseen.Count > 0)
            {
                var start = unseen.First(); char plant = garden[start];
                var region = GraphAlgorithms.BreadthFirstDistances(start, p => p.Neighbours().Where(n => garden.TryGetValue(n, out char c) && c == plant)).Keys.ToHashSet();
                unseen.ExceptWith(region);
                perimeterPrice = checked(perimeterPrice + region.Count * LatticeRegion.Perimeter(region));
                sidePrice = checked(sidePrice + region.Count * LatticeRegion.Sides(region));
            }
            return (perimeterPrice, sidePrice);
        }
    }
}
