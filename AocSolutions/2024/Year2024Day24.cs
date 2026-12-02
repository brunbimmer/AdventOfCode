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
    [AdventOfCode(Year = 2024, Day = 24)]
    public class Year2024Day24 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2024, 24, attribute.OverrideTestFile ?? path);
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
                var circuit = ParseCircuit(input);
                Report(1, BooleanCircuit.ReadBus(BooleanCircuit.Evaluate(circuit.Inputs, circuit.Gates), "z"), "Number represented by the output wires");
                Report(2, RepairAdder(circuit.Inputs, circuit.Gates, 4).Password, "Eight swapped output wires in alphabetical order");
            }
            finally { _SW.Stop(); }
        }
        private sealed record Circuit(Dictionary<string, bool> Inputs, Dictionary<string, BooleanGate> Gates);
        private sealed record AdderRepair((string Left, string Right)[] Swaps)
        {
            public string Password => string.Join(",", Swaps.SelectMany(p => new[] { p.Left, p.Right }).OrderBy(s => s, StringComparer.Ordinal));
        }
        private static Circuit ParseCircuit(string[] input)
        {
            var values = new Dictionary<string, bool>(); var gates = new Dictionary<string, BooleanGate>();
            foreach (string line in input.Where(s => !string.IsNullOrWhiteSpace(s)))
            {
                if (line.Contains(':'))
                {
                    string[] fields = line.Split(':', StringSplitOptions.TrimEntries);
                    if (fields[1] != "0" && fields[1] != "1") throw new FormatException("Circuit inputs must be zero or one.");
                    values.Add(fields[0], fields[1] == "1");
                }
                else
                {
                    string[] fields = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (fields.Length != 5 || fields[3] != "->") throw new FormatException("Invalid logic gate.");
                    gates.Add(fields[4], new BooleanGate(fields[0], Enum.Parse<BooleanOperation>(fields[1]), fields[2]));
                }
            }
            if (values.Keys.Any(gates.ContainsKey)) throw new FormatException("A wire cannot have both an input value and a driving gate.");
            return new Circuit(values, gates);
        }
        private static AdderRepair RepairAdder(Dictionary<string, bool> inputs, Dictionary<string, BooleanGate> original, int expectedPairs)
        {
            if (expectedPairs < 0) throw new ArgumentOutOfRangeException(nameof(expectedPairs));
            Dictionary<int, string> Bus(IEnumerable<string> wires, char prefix) => wires.Where(w => Regex.IsMatch(w, "^" + prefix + @"\d+$"))
                .ToDictionary(w => int.Parse(w.Substring(1)), w => w);
            var x = Bus(inputs.Keys, 'x'); var y = Bus(inputs.Keys, 'y'); var z = Bus(original.Keys, 'z'); int bits = x.Count;
            if (bits < 1 || y.Count != bits || z.Count != bits + 1 || Enumerable.Range(0, bits).Any(i => !x.ContainsKey(i) || !y.ContainsKey(i)) ||
                Enumerable.Range(0, bits + 1).Any(i => !z.ContainsKey(i))) throw new InvalidOperationException("Circuit repair requires two equally sized input buses and a full-width ripple-carry sum bus.");
            var gates = new Dictionary<string, BooleanGate>(original); var swaps = new List<(string Left, string Right)>();
            var used = new HashSet<string>(); var visited = new HashSet<string>(); AdderRepair answer = null;
            static (BooleanOperation Op, string A, string B) Key(BooleanOperation op, string a, string b) =>
                string.CompareOrdinal(a, b) <= 0 ? (op, a, b) : (op, b, a);
            List<(string Left, string Right)[]> Mismatch()
            {
                var lookup = new Dictionary<(BooleanOperation, string, string), string>();
                foreach (var entry in gates)
                    if (!lookup.TryAdd(Key(entry.Value.Operation, entry.Value.Left, entry.Value.Right), entry.Key))
                        throw new InvalidOperationException("Ripple-carry reconstruction requires unique gates for each operation and input pair.");
                string Find(BooleanOperation op, string a, string b) => lookup.GetValueOrDefault(Key(op, a, b));
                List<(string Left, string Right)[]> Align(BooleanOperation operation, string first, string second, string preferred = null)
                {
                    var alternatives = new List<(string Left, string Right)[]>();
                    foreach (var gate in gates.OrderByDescending(g => g.Key == preferred))
                    {
                        var value = gate.Value;
                        if (value.Operation != operation || operation == BooleanOperation.XOR && Find(BooleanOperation.AND, value.Left, value.Right) == null) continue;
                        foreach (var targets in new[] { (value.Left, value.Right), (value.Right, value.Left) })
                        {
                            var changes = new List<(string Left, string Right)>();
                            if (first != targets.Item1) changes.Add((first, targets.Item1));
                            if (second != targets.Item2) changes.Add((second, targets.Item2));
                            if (changes.Count > 0) alternatives.Add(changes.ToArray());
                        }
                    }
                    return alternatives.OrderBy(batch => batch.Length).ToList();
                }
                string p0 = Find(BooleanOperation.XOR, x[0], y[0]), carry = Find(BooleanOperation.AND, x[0], y[0]);
                if (p0 == null || carry == null) throw new InvalidOperationException("Missing least-significant-bit adder gates.");
                if (p0 != z[0]) return new() { new[] { (p0, z[0]) } };
                for (int bit = 1; bit < bits; bit++)
                {
                    string propagate = Find(BooleanOperation.XOR, x[bit], y[bit]), generate = Find(BooleanOperation.AND, x[bit], y[bit]);
                    if (propagate == null || generate == null) throw new InvalidOperationException("Missing input-bit adder gates.");
                    string sum = Find(BooleanOperation.XOR, propagate, carry), transfer = Find(BooleanOperation.AND, propagate, carry);
                    if (sum == null || transfer == null) return Align(BooleanOperation.XOR, propagate, carry, z[bit]);
                    if (sum != z[bit])
                    {
                        var alternatives = Align(BooleanOperation.XOR, propagate, carry, z[bit]);
                        alternatives.Insert(0, new[] { (sum, z[bit]) }); return alternatives;
                    }
                    string nextCarry = Find(BooleanOperation.OR, generate, transfer);
                    if (nextCarry == null) return Align(BooleanOperation.OR, generate, transfer);
                    carry = nextCarry;
                }
                if (carry != z[bits]) return new() { new[] { (carry, z[bits]) } };
                // Matching every half/full-adder stage proves the sum for all possible input values.
                return null;
            }
            bool Search()
            {
                string signature = string.Join(";", swaps.Select(p => string.CompareOrdinal(p.Left, p.Right) < 0 ? p.Left + ":" + p.Right : p.Right + ":" + p.Left).OrderBy(s => s, StringComparer.Ordinal));
                if (!visited.Add(signature)) return false;
                var choices = Mismatch();
                if (choices == null)
                {
                    if (swaps.Count != expectedPairs) return false;
                    answer = new AdderRepair(swaps.ToArray()); return true;
                }
                if (swaps.Count >= expectedPairs) return false;
                foreach (var batch in choices)
                {
                    string[] wires = batch.SelectMany(p => new[] { p.Left, p.Right }).ToArray();
                    if (swaps.Count + batch.Length > expectedPairs || wires.Distinct().Count() != wires.Length || wires.Any(w => !gates.ContainsKey(w) || used.Contains(w))) continue;
                    foreach (var pair in batch) { (gates[pair.Left], gates[pair.Right]) = (gates[pair.Right], gates[pair.Left]); swaps.Add(pair); used.Add(pair.Left); used.Add(pair.Right); }
                    if (Search()) return true;
                    foreach (var pair in batch.Reverse()) { (gates[pair.Left], gates[pair.Right]) = (gates[pair.Right], gates[pair.Left]); swaps.RemoveAt(swaps.Count - 1); used.Remove(pair.Left); used.Remove(pair.Right); }
                }
                return false;
            }
            if (!Search()) throw new InvalidOperationException($"No set of {expectedPairs} disjoint output swaps reconstructs a complete ripple-carry adder.");
            return answer;
        }
    }
}
