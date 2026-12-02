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
    [AdventOfCode(Year = 2019, Day = 1)]
    public class Year2019Day01 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2019, 1, attribute.OverrideTestFile ?? path);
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
                long[] masses = input.Where(s => !string.IsNullOrWhiteSpace(s)).Select(long.Parse).ToArray();
                if (masses.Any(m => m < 0)) throw new FormatException("Module mass cannot be negative.");
                Report(1, masses.Sum(m => m / 3 - 2), "Fuel required for the modules");
                Report(2, masses.Sum(TotalFuel), "Fuel including the mass of the fuel");
            }
            finally { _SW.Stop(); }
        }
        private static long TotalFuel(long mass)
        {
            long result = 0;
            while ((mass = mass / 3 - 2) > 0) result = checked(result + mass);
            return result;
        }
    }
}
