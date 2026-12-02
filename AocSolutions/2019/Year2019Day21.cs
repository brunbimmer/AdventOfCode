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
    [AdventOfCode(Year = 2019, Day = 21)]
    public class Year2019Day21 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2019, 21, attribute.OverrideTestFile ?? path);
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
                Report(1, Spring(program, false, output), "Hull damage reported by the walking springdroid");
                Report(2, Spring(program, true, output), "Hull damage reported by the running springdroid");
            }
            finally { _SW.Stop(); }
        }
        private static string[] SpringScript(bool run)
        {
            var instructions = new List<string> { "NOT A J", "NOT B T", "OR T J", "NOT C T", "OR T J", "AND D J" };
            // Land on D, and in running mode retain either an immediate step (E) or another jump landing (H).
            if (run) instructions.AddRange(new[] { "NOT E T", "NOT T T", "OR H T", "AND T J" });
            instructions.Add(run ? "RUN" : "WALK"); return instructions.ToArray();
        }
        private static long Spring(long[] program, bool run, IPuzzleOutput output)
        {
            var machine = new IntcodeMachine(program); machine.EnqueueAscii(string.Join("\n", SpringScript(run)) + "\n");
            if (machine.RunUntilBlocked() != IntcodeEvent.Halted) throw new InvalidOperationException("The springdroid requested more script input.");
            string transcript = machine.DrainAscii(out long[] values); output.WriteDiagnostic(transcript);
            if (values.Length != 1 || values[0] <= 127) throw new InvalidOperationException("The springdroid failed to cross the hull. See its diagnostic transcript.");
            return values[0];
        }
    }
}
