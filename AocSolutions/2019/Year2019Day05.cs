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
    [AdventOfCode(Year = 2019, Day = 5)]
    public class Year2019Day05 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2019, 5, attribute.OverrideTestFile ?? path);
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
                long[] program = IntUtilities.ExtractLongs(string.Join(",", input));
                Report(1, Diagnostic(program, 1, true), "Air-conditioner diagnostic code");
                Report(2, Diagnostic(program, 5, false), "Thermal-radiator diagnostic code");
            }
            finally { _SW.Stop(); }
        }
        private static long Diagnostic(long[] program, long system, bool checkLeadingZeroes)
        {
            long[] values = new IntcodeMachine(program).RunToHalt(system);
            if (values.Length == 0 || (checkLeadingZeroes ? values.SkipLast(1).Any(v => v != 0) : values.Length != 1))
                throw new InvalidOperationException("The diagnostic program reported a failed test or an invalid result sequence.");
            return values[^1];
        }
    }
}
