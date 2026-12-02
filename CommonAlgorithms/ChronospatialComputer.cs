using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace CommonAlgorithms
{
    /// <summary>The three-register, eight-instruction chronospatial instruction set.</summary>
    public sealed class ChronospatialComputer
    {
        public int[] Program { get; }
        public ChronospatialComputer(IEnumerable<int> program)
        {
            Program = program.ToArray();
            if (Program.Length % 2 != 0 || Program.Any(v => v < 0 || v > 7)) throw new FormatException("Expected pairs of three-bit instruction values.");
        }
        public int[] Run(BigInteger a, BigInteger b, BigInteger c, int outputLimit = int.MaxValue)
        {
            if (a < 0 || b < 0 || c < 0 || outputLimit < 1) throw new ArgumentOutOfRangeException();
            var output = new List<int>(); int position = 0;
            var seen = new HashSet<(int, BigInteger, BigInteger, BigInteger)>();
            BigInteger Combo(int operand) => operand switch { <= 3 => operand, 4 => a, 5 => b, 6 => c, _ => throw new FormatException("Reserved combo operand.") };
            BigInteger Divide(BigInteger exponent)
            {
                if (exponent < 0) throw new InvalidOperationException("Negative division exponent.");
                return exponent >= a.GetBitLength() ? BigInteger.Zero : a >> (int)exponent;
            }
            while (position < Program.Length)
            {
                if (position < 0 || position + 1 >= Program.Length) throw new InvalidOperationException("Invalid instruction pointer.");
                if (!seen.Add((position, a, b, c))) throw new InvalidOperationException("The computer entered a nonterminating cycle.");
                int opcode = Program[position], operand = Program[position + 1]; position += 2;
                switch (opcode)
                {
                    case 0: a = Divide(Combo(operand)); break;
                    case 1: b ^= operand; break;
                    case 2: b = Combo(operand) % 8; break;
                    case 3: if (a != 0) position = operand; break;
                    case 4: b ^= c; break;
                    case 5: output.Add((int)(Combo(operand) % 8)); if (output.Count >= outputLimit) return output.ToArray(); break;
                    case 6: b = Divide(Combo(operand)); break;
                    case 7: c = Divide(Combo(operand)); break;
                }
            }
            return output.ToArray();
        }
    }
}
