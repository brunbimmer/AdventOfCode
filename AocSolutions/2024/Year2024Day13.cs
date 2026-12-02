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
    [AdventOfCode(Year = 2024, Day = 13)]
    public class Year2024Day13 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2024, 13, attribute.OverrideTestFile ?? path);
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
                var machines = ParseMachines(input);
                Report(1, Tokens(machines, 0, 100), "Total Tokens Within 100 Presses per Button");
                Report(2, Tokens(machines, BigInteger.Parse("10000000000000"), null), "Minimum tokens with corrected prize coordinates");
            }
            finally { _SW.Stop(); }
        }
        private static long[][] ParseMachines(string[] input)
        {
            var lines = input.Where(s => !string.IsNullOrWhiteSpace(s)).ToArray();
            if (lines.Length % 3 != 0) throw new FormatException("Each machine needs two buttons and one prize.");
            return lines.Chunk(3).Select(group => group.SelectMany(IntUtilities.ExtractLongs).ToArray())
                .Select(n => n.Length == 6 ? n : throw new FormatException("Each machine needs six coordinates.")).ToArray();
        }
        private static BigInteger Tokens(long[][] machines, BigInteger offset, BigInteger? limit)
        {
            BigInteger total = 0;
            foreach (long[] m in machines)
            {
                var solution = IntegerLinearSystem.MinimumCostCombination(m[0], m[1], m[2], m[3], m[4] + offset, m[5] + offset, 3, 1, limit);
                if (solution.HasValue) total += 3 * solution.Value.A + solution.Value.B;
            }
            return total;
        }
    }
}
