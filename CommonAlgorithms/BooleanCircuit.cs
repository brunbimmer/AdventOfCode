using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace CommonAlgorithms
{
    public enum BooleanOperation { AND, OR, XOR }
    public sealed record BooleanGate(string Left, BooleanOperation Operation, string Right);
    public static class BooleanCircuit
    {
        public static Dictionary<string, bool> Evaluate(IReadOnlyDictionary<string, bool> inputs, IReadOnlyDictionary<string, BooleanGate> gates)
        {
            if (gates.Keys.Any(inputs.ContainsKey)) throw new ArgumentException("A wire cannot have both an input value and a driving gate.");
            var values = inputs.ToDictionary(p => p.Key, p => p.Value); var active = new HashSet<string>();
            bool Read(string wire)
            {
                if (values.TryGetValue(wire, out bool value)) return value;
                if (!active.Add(wire)) throw new InvalidOperationException("The circuit contains a cycle.");
                if (!gates.TryGetValue(wire, out var gate)) throw new InvalidOperationException($"Wire {wire} has no input or driving gate.");
                bool left = Read(gate.Left), right = Read(gate.Right);
                value = gate.Operation switch { BooleanOperation.AND => left & right, BooleanOperation.OR => left | right,
                    BooleanOperation.XOR => left ^ right, _ => throw new ArgumentOutOfRangeException() };
                active.Remove(wire); return values[wire] = value;
            }
            foreach (string wire in gates.Keys) Read(wire);
            return values;
        }
        public static BigInteger ReadBus(IReadOnlyDictionary<string, bool> values, string prefix)
        {
            BigInteger result = 0; var indices = new HashSet<int>();
            foreach (var wire in values.Where(p => p.Key.StartsWith(prefix, StringComparison.Ordinal)))
            {
                if (!int.TryParse(wire.Key.Substring(prefix.Length), out int bit) || bit < 0 || !indices.Add(bit))
                    throw new FormatException("Bus wires must have unique nonnegative numeric suffixes.");
                if (wire.Value) result |= BigInteger.One << bit;
            }
            return result;
        }
    }
}
