using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CommonAlgorithms
{
    public enum IntcodeEvent { Output, WaitingForInput, Halted, InstructionLimit }

    /// <summary>A resumable Intcode computer with isolated snapshots and zero-filled unbounded memory.</summary>
    public sealed class IntcodeMachine
    {
        private long[] memory;
        private readonly Dictionary<long, long> distantMemory;
        private long position, relativeBase;
        public Queue<long> Input { get; }
        public Queue<long> Output { get; }
        public bool Halted { get; private set; }
        public long InstructionsExecuted { get; private set; }
        public IntcodeMachine(IEnumerable<long> program)
        {
            memory = program.ToArray(); distantMemory = new(); Input = new(); Output = new();
        }
        private IntcodeMachine(IntcodeMachine original)
        {
            memory = (long[])original.memory.Clone(); distantMemory = new(original.distantMemory);
            position = original.position; relativeBase = original.relativeBase; Halted = original.Halted;
            InstructionsExecuted = original.InstructionsExecuted;
            Input = new(original.Input); Output = new(original.Output);
        }
        public IntcodeMachine Clone() => new(this);
        public long this[long address]
        {
            get
            {
                if (address < 0) throw new InvalidOperationException("Negative Intcode memory address.");
                return address < memory.Length ? memory[(int)address] : distantMemory.GetValueOrDefault(address);
            }
            set
            {
                if (address < 0) throw new InvalidOperationException("Negative Intcode memory address.");
                if (address >= memory.Length && address < 1048576)
                    Array.Resize(ref memory, (int)Math.Min(1048576, Math.Max(address + 1, Math.Max(16L, memory.Length * 2L))));
                if (address < memory.Length) memory[(int)address] = value;
                else if (value == 0) distantMemory.Remove(address);
                else distantMemory[address] = value;
            }
        }
        private long Read(int parameter, long mode)
        {
            long value = this[checked(position + parameter)];
            return mode switch { 0 => this[value], 1 => value, 2 => this[checked(relativeBase + value)],
                _ => throw new InvalidOperationException("Invalid Intcode parameter mode.") };
        }
        private long Address(int parameter, long mode)
        {
            long value = this[checked(position + parameter)];
            long address = mode switch { 0 => value, 2 => checked(relativeBase + value),
                _ => throw new InvalidOperationException("Invalid Intcode destination mode.") };
            if (address < 0) throw new InvalidOperationException("Negative Intcode destination address.");
            return address;
        }
        public IntcodeEvent RunUntilEvent(long instructionBudget = long.MaxValue)
        {
            if (instructionBudget < 0) throw new ArgumentOutOfRangeException(nameof(instructionBudget));
            if (Halted) return IntcodeEvent.Halted;
            for (long step = 0; step < instructionBudget; step++)
            {
                long instruction = this[position];
                long a = instruction / 100 % 10, b = instruction / 1000 % 10, c = instruction / 10000 % 10;
                switch (instruction % 100)
                {
                    case 1: this[Address(3, c)] = unchecked(Read(1, a) + Read(2, b)); position += 4; break;
                    case 2: this[Address(3, c)] = unchecked(Read(1, a) * Read(2, b)); position += 4; break;
                    case 3:
                        long destination = Address(1, a);
                        if (Input.Count == 0) return IntcodeEvent.WaitingForInput;
                        this[destination] = Input.Dequeue(); position += 2; break;
                    case 4: Output.Enqueue(Read(1, a)); position += 2; InstructionsExecuted++; return IntcodeEvent.Output;
                    case 5: position = Read(1, a) != 0 ? Read(2, b) : checked(position + 3); break;
                    case 6: position = Read(1, a) == 0 ? Read(2, b) : checked(position + 3); break;
                    case 7: this[Address(3, c)] = Read(1, a) < Read(2, b) ? 1 : 0; position += 4; break;
                    case 8: this[Address(3, c)] = Read(1, a) == Read(2, b) ? 1 : 0; position += 4; break;
                    case 9: relativeBase = checked(relativeBase + Read(1, a)); position += 2; break;
                    case 99: Halted = true; InstructionsExecuted++; return IntcodeEvent.Halted;
                    default: throw new InvalidOperationException($"Unknown Intcode opcode at address {position}.");
                }
                InstructionsExecuted++;
            }
            return IntcodeEvent.InstructionLimit;
        }
        public IntcodeEvent RunUntilBlocked(long instructionBudget = long.MaxValue)
        {
            long start = InstructionsExecuted;
            while (true)
            {
                var result = RunUntilEvent(instructionBudget - (InstructionsExecuted - start));
                if (result != IntcodeEvent.Output) return result;
            }
        }
        public long[] RunToHalt(params long[] input)
        {
            foreach (long value in input) Input.Enqueue(value);
            if (RunUntilBlocked() != IntcodeEvent.Halted) throw new InvalidOperationException("The Intcode program requires more input.");
            long[] result = Output.ToArray(); Output.Clear(); return result;
        }
        public void EnqueueAscii(string text)
        {
            if (text.Any(c => c > 127)) throw new ArgumentException("Intcode terminal input must be ASCII.");
            foreach (char c in text) Input.Enqueue(c);
        }
        public string DrainAscii(out long[] values)
        {
            var text = new StringBuilder(); var numbers = new List<long>();
            while (Output.TryDequeue(out long value))
                if (value >= 0 && value <= 127) text.Append((char)value); else numbers.Add(value);
            values = numbers.ToArray(); return text.ToString();
        }
    }
}
