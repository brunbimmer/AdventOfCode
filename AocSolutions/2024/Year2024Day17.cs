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
    [AdventOfCode(Year = 2024, Day = 17)]
    public class Year2024Day17 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2024, 17, attribute.OverrideTestFile ?? path);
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
                var registers = input.Where(s => s.StartsWith("Register ")).Select(s => BigInteger.Parse(s.Split(':')[1].Trim())).ToArray();
                if (registers.Length != 3) throw new FormatException("Expected registers A, B and C.");
                int[] program = IntUtilities.ExtractIntegers(input.Single(s => s.StartsWith("Program:")));
                var computer = new ChronospatialComputer(program);
                Report(1, string.Join(",", computer.Run(registers[0], registers[1], registers[2])), "Chronospatial computer output");
                Report(2, FindQuine(computer, registers[1], registers[2]), "Smallest register A that reproduces the program");
            }
            finally { _SW.Stop(); }
        }
        private static BigInteger FindQuine(ChronospatialComputer computer, BigInteger b, BigInteger c)
        {
            int[] program = computer.Program; int shifts = 0, outputs = 0; bool hasB = false, hasC = false;
            // Reverse octal construction is exact for a loop that consumes three A bits,
            // emits one digit and initializes any temporary register before using it.
            bool Supported()
            {
                if (program.Length < 4 || program[^2] != 3 || program[^1] != 0) return false;
                for (int i = 0; i < program.Length - 2; i += 2)
                {
                    int op = program[i], operand = program[i + 1];
                    bool combo = op == 0 || op == 2 || op == 5 || op == 6 || op == 7;
                    if (combo && (operand == 7 || operand == 5 && !hasB || operand == 6 && !hasC)) return false;
                    if (op == 0) { if (operand != 3) return false; shifts++; }
                    if (op == 1 && !hasB || op == 4 && (!hasB || !hasC) || op == 3) return false;
                    if (op == 1 || op == 2 || op == 4 || op == 6) hasB = true;
                    if (op == 7) hasC = true;
                    if (op == 5) outputs++;
                }
                return shifts == 1 && outputs == 1;
            }
            if (!Supported()) throw new InvalidOperationException("This program does not have the independent three-bit loop required for reverse quine construction.");
            var candidates = new HashSet<BigInteger> { 0 };
            for (int start = program.Length - 1; start >= 0; start--)
            {
                var next = new HashSet<BigInteger>(); int[] suffix = program.Skip(start).ToArray();
                foreach (var prefix in candidates)
                    for (int digit = 0; digit < 8; digit++)
                    {
                        BigInteger candidate = prefix * 8 + digit;
                        if (computer.Run(candidate, b, c, suffix.Length + 1).SequenceEqual(suffix)) next.Add(candidate);
                    }
                if (next.Count == 0) throw new InvalidOperationException("No initial A value reproduces this program.");
                candidates = next;
            }
            return candidates.Min();
        }
    }
}
