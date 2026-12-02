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
    [AdventOfCode(Year = 2018, Day = 21)]
    public class Year2018Day21 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2018, 21, attribute.OverrideTestFile ?? path);
            string[] input = File.ReadAllLines(file);
            void Report(int part, object answer, string description)
            {
                _SW.Stop();
                output.WritePart(part, answer, trackTime ? _SW.Elapsed : null, description);
                if (part == 1) _SW.Restart();
            }
            _SW.Restart();
            var result = HaltingValues(input);
            Report(1, result.First, "Register-zero value causing the earliest halt");
            Report(2, result.Last, "Register-zero value causing the latest halt");
        }
        private static (long First, long Last) HaltingValues(string[] input)
        {
            var machine = ElfMachine.Parse(input);
            var comparisons = machine.Instructions.Select((instruction, index) => (instruction, index))
                .Where(p => p.instruction.Operation == ElfOperation.Eqrr && (p.instruction.A == 0 ^ p.instruction.B == 0)).ToArray();
            if (comparisons.Length != 1) throw new InvalidOperationException("Expected one register-zero halting comparison.");
            var comparison = comparisons[0];
            int candidateRegister = comparison.instruction.A == 0 ? comparison.instruction.B : comparison.instruction.A;
            var seen = new HashSet<long>(); long? first = null; long last = 0;
            while (machine.Running)
            {
                if (machine.Position == comparison.index)
                {
                    machine.Registers[machine.BoundRegister] = machine.Position;
                    long candidate = machine.Registers[candidateRegister];
                    if (!seen.Add(candidate)) return (first.Value, last);
                    first ??= candidate; last = candidate;
                    // Continue along the non-halting branch, including when the candidate is zero.
                    machine.Registers[comparison.instruction.C] = 0;
                    machine.Position = machine.Registers[machine.BoundRegister] + 1;
                }
                else if (!ElfOptimizations.TryExecute(machine)) machine.Step();
            }
            throw new InvalidOperationException("The program halted before the candidate sequence repeated.");
        }
    }
}
