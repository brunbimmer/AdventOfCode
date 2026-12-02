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
    [AdventOfCode(Year = 2018, Day = 16)]
    public class Year2018Day16 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2018, 16, attribute.OverrideTestFile ?? path);
            string[] input = File.ReadAllLines(file);
            void Report(int part, object answer, string description)
            {
                _SW.Stop();
                output.WritePart(part, answer, trackTime ? _SW.Elapsed : null, description);
                if (part == 1) _SW.Restart();
            }
            _SW.Restart();
            var samples = new List<Sample>(); var program = new List<int[]>(); int index = 0;
            while (index < input.Length)
            {
                if (string.IsNullOrWhiteSpace(input[index])) { index++; continue; }
                if (input[index].StartsWith("Before"))
                {
                    if (index + 2 >= input.Length || !input[index + 2].StartsWith("After")) throw new FormatException("Incomplete opcode sample.");
                    samples.Add(new Sample(IntUtilities.ExtractLongs(input[index]), IntUtilities.ExtractIntegers(input[index + 1]), IntUtilities.ExtractLongs(input[index + 2])));
                    index += 3;
                }
                else program.Add(IntUtilities.ExtractIntegers(input[index++]));
            }
            Report(1, samples.Count(s => Matches(s).Count >= 3), "Samples behaving like at least three opcodes");
            Report(2, Execute(samples, program), "Register zero after the decoded program");
        }
        private sealed record Sample(long[] Before, int[] Instruction, long[] After);
        private static HashSet<ElfOperation> Matches(Sample sample)
        {
            var matches = new HashSet<ElfOperation>();
            foreach (ElfOperation operation in Enum.GetValues<ElfOperation>())
            {
                long[] registers = (long[])sample.Before.Clone(); int[] n = sample.Instruction;
                try { ElfOperations.Apply(new ElfInstruction(operation, n[1], n[2], n[3]), registers); }
                catch (IndexOutOfRangeException) { continue; }
                if (registers.SequenceEqual(sample.After)) matches.Add(operation);
            }
            return matches;
        }
        private static long Execute(List<Sample> samples, List<int[]> program)
        {
            if (program.Count == 0) return 0;
            var candidates = Enumerable.Range(0, 16).ToDictionary(i => i, _ => Enum.GetValues<ElfOperation>().ToHashSet());
            foreach (var sample in samples) candidates[sample.Instruction[0]].IntersectWith(Matches(sample));
            var mapping = new Dictionary<int, ElfOperation>();
            while (mapping.Count < 16)
            {
                var singles = candidates.Where(p => !mapping.ContainsKey(p.Key) && p.Value.Count == 1).ToArray();
                if (singles.Length == 0)
                {
                    if (program.All(n => mapping.ContainsKey(n[0]))) break;
                    throw new InvalidOperationException("Opcode samples do not determine a unique mapping for this program.");
                }
                foreach (var entry in singles)
                {
                    var operation = entry.Value.Single();
                    if (mapping.ContainsValue(operation)) throw new InvalidOperationException("Inconsistent opcode samples.");
                    mapping[entry.Key] = operation;
                    foreach (var other in candidates.Where(p => p.Key != entry.Key)) other.Value.Remove(operation);
                }
            }
            var registers = new long[4];
            foreach (int[] n in program) ElfOperations.Apply(new ElfInstruction(mapping[n[0]], n[1], n[2], n[3]), registers);
            return registers[0];
        }
    }
}
