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
    [AdventOfCode(Year = 2018, Day = 19)]
    public class Year2018Day19 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2018, 19, attribute.OverrideTestFile ?? path);
            string[] input = File.ReadAllLines(file);
            void Report(int part, object answer, string description)
            {
                _SW.Stop();
                output.WritePart(part, answer, trackTime ? _SW.Elapsed : null, description);
                if (part == 1) _SW.Restart();
            }
            _SW.Restart();
            Report(1, Execute(input, 0), "Register zero after the program halts");
            Report(2, Execute(input, 1), "Register zero when initialized to one");
        }
        private static long Execute(string[] input, long initial)
        {
            var machine = ElfMachine.Parse(input); machine.Registers[0] = initial;
            while (machine.Running) if (!ElfOptimizations.TryExecute(machine)) machine.Step();
            return machine.Registers[0];
        }
    }
}
