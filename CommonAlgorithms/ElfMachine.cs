using System;
using System.Collections.Generic;
using System.Linq;

namespace CommonAlgorithms
{
    public enum ElfOperation { Addr, Addi, Mulr, Muli, Banr, Bani, Borr, Bori, Setr, Seti, Gtir, Gtri, Gtrr, Eqir, Eqri, Eqrr }
    public readonly record struct ElfInstruction(ElfOperation Operation, int A, int B, int C);

    /// <summary>The sixteen register operations shared by the 2018 Elf instruction sets.</summary>
    public static class ElfOperations
    {
        public static void Apply(ElfInstruction instruction, long[] registers)
        {
            int a = instruction.A, b = instruction.B;
            long value = instruction.Operation switch
            {
                ElfOperation.Addr => registers[a] + registers[b], ElfOperation.Addi => registers[a] + b,
                ElfOperation.Mulr => registers[a] * registers[b], ElfOperation.Muli => registers[a] * b,
                ElfOperation.Banr => registers[a] & registers[b], ElfOperation.Bani => registers[a] & b,
                ElfOperation.Borr => registers[a] | registers[b], ElfOperation.Bori => registers[a] | (long)b,
                ElfOperation.Setr => registers[a], ElfOperation.Seti => a,
                ElfOperation.Gtir => a > registers[b] ? 1 : 0, ElfOperation.Gtri => registers[a] > b ? 1 : 0,
                ElfOperation.Gtrr => registers[a] > registers[b] ? 1 : 0,
                ElfOperation.Eqir => a == registers[b] ? 1 : 0, ElfOperation.Eqri => registers[a] == b ? 1 : 0,
                ElfOperation.Eqrr => registers[a] == registers[b] ? 1 : 0,
                _ => throw new ArgumentOutOfRangeException(nameof(instruction))
            };
            registers[instruction.C] = value;
        }
    }

    public sealed class ElfMachine
    {
        public int BoundRegister { get; }
        public ElfInstruction[] Instructions { get; }
        public long[] Registers { get; } = new long[6];
        public long Position { get; set; }
        public bool Running => Position >= 0 && Position < Instructions.Length;
        public ElfMachine(int boundRegister, IEnumerable<ElfInstruction> instructions)
        {
            if (boundRegister < 0 || boundRegister >= 6) throw new ArgumentOutOfRangeException(nameof(boundRegister));
            BoundRegister = boundRegister; Instructions = instructions.ToArray();
        }
        public static ElfMachine Parse(IEnumerable<string> lines)
        {
            var source = lines.Where(s => !string.IsNullOrWhiteSpace(s)).ToArray();
            if (source.Length == 0 || !source[0].StartsWith("#ip ")) throw new FormatException("Missing instruction-pointer binding.");
            return new ElfMachine(int.Parse(source[0].Substring(4)), source.Skip(1).Select(line =>
            {
                var words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                return new ElfInstruction(Enum.Parse<ElfOperation>(words[0], true), int.Parse(words[1]), int.Parse(words[2]), int.Parse(words[3]));
            }));
        }
        public bool Step()
        {
            if (!Running) return false;
            Registers[BoundRegister] = Position;
            ElfOperations.Apply(Instructions[(int)Position], Registers);
            Position = Registers[BoundRegister] + 1;
            return true;
        }
    }

    /// <summary>Exact shortcuts for recognized divisor-sum and integer-division instruction loops.</summary>
    public static class ElfOptimizations
    {
        public static bool TryExecute(ElfMachine machine) => TryDivisors(machine) || TryDivision(machine);
        private static bool Add(ElfInstruction i, int a, int b, int c) => i.Operation == ElfOperation.Addr && i.C == c &&
            ((i.A == a && i.B == b) || (i.A == b && i.B == a));
        private static bool Is(ElfInstruction i, ElfOperation op, int a, int b, int c) => i == new ElfInstruction(op, a, b, c);
        private static bool Set(ElfInstruction i, int value, int target) => i.Operation == ElfOperation.Seti && i.A == value && i.C == target;
        private static bool TryDivisors(ElfMachine m)
        {
            int k = (int)m.Position, ip = m.BoundRegister;
            if (!m.Running || k + 15 > m.Instructions.Length) return false;
            var p = m.Instructions.AsSpan(k, 15);
            int outer = p[0].C, inner = p[1].C, temp = p[2].C;
            if (!Set(p[0], 1, outer) || !Set(p[1], 1, inner) || !Is(p[2], ElfOperation.Mulr, outer, inner, temp)) return false;
            if (p[3].Operation != ElfOperation.Eqrr || p[3].C != temp) return false;
            int target = p[3].A == temp ? p[3].B : p[3].B == temp ? p[3].A : -1;
            int accumulator = p[6].C;
            int[] roles = { outer, inner, temp, target, accumulator, ip };
            if (roles.Any(r => r < 0 || r >= 6) || roles.Distinct().Count() != 6 || m.Registers[target] < 1) return false;
            // The ordinary loop must not overflow its multiplication or final increment.
            if (m.Registers[target] > 3037000499L) return false;
            if (!Add(p[4], temp, ip, ip) || !Is(p[5], ElfOperation.Addi, ip, 1, ip) || !Add(p[6], outer, accumulator, accumulator)
                || !Is(p[7], ElfOperation.Addi, inner, 1, inner) || !Is(p[8], ElfOperation.Gtrr, inner, target, temp)
                || !Add(p[9], ip, temp, ip) || !Set(p[10], k + 1, ip) || !Is(p[11], ElfOperation.Addi, outer, 1, outer)
                || !Is(p[12], ElfOperation.Gtrr, outer, target, temp) || !Add(p[13], temp, ip, ip) || !Set(p[14], k, ip)) return false;
            m.Registers[accumulator] += Common.Numerics.SumDivisors(m.Registers[target]);
            m.Registers[inner] = m.Registers[outer] = m.Registers[target] + 1;
            m.Registers[temp] = 1; m.Registers[ip] = k + 14; m.Position = k + 15;
            return true;
        }
        private static bool TryDivision(ElfMachine m)
        {
            int k = (int)m.Position, ip = m.BoundRegister;
            if (!m.Running || k + 9 > m.Instructions.Length) return false;
            var p = m.Instructions.AsSpan(k, 9);
            int counter = p[0].C, temp = p[1].C, source = p[3].B, divisor = p[2].B;
            int[] roles = { counter, temp, source, ip };
            if (roles.Any(r => r < 0 || r >= 6) || roles.Distinct().Count() != 4 || divisor <= 0 || m.Registers[source] < 0) return false;
            if (m.Registers[source] / divisor >= long.MaxValue / divisor) return false;
            if (!Set(p[0], 0, counter) || !Is(p[1], ElfOperation.Addi, counter, 1, temp) || !Is(p[2], ElfOperation.Muli, temp, divisor, temp)
                || !Is(p[3], ElfOperation.Gtrr, temp, source, temp) || !Add(p[4], temp, ip, ip)
                || !Is(p[5], ElfOperation.Addi, ip, 1, ip) || !Set(p[6], k + 8, ip)
                || !Is(p[7], ElfOperation.Addi, counter, 1, counter) || !Set(p[8], k, ip)) return false;
            m.Registers[counter] = m.Registers[source] / divisor;
            m.Registers[temp] = 1; m.Registers[ip] = k + 8; m.Position = k + 9;
            return true;
        }
    }
}
