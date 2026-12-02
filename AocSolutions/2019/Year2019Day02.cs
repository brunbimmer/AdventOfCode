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
    [AdventOfCode(Year = 2019, Day = 2)]
    public class Year2019Day02 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2019, 2, attribute.OverrideTestFile ?? path);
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
                Report(1, Alarm(program, 12, 2), "Address zero after restoring the program");
                Report(2, FindInputs(program, 19690720), "One hundred times noun plus verb");
            }
            finally { _SW.Stop(); }
        }
        private static long Alarm(long[] program, int noun, int verb)
        {
            var machine = new IntcodeMachine(program); machine[1] = noun; machine[2] = verb;
            machine.RunToHalt(); return machine[0];
        }
        private static int FindInputs(long[] program, long target)
        {
            for (int noun = 0; noun < 100; noun++)
                for (int verb = 0; verb < 100; verb++)
                    if (Alarm(program, noun, verb) == target) return 100 * noun + verb;
            throw new InvalidOperationException("No noun and verb produce the target output.");
        }
    }
}
