using System;
using System.Collections.Generic;

namespace CommonAlgorithms
{
    public sealed record AsciiTerminalResponse(string Text, IReadOnlyList<long> Values, bool Halted);
    public interface IAsciiTerminal
    {
        IAsciiTerminal Clone();
        AsciiTerminalResponse Exchange(string input);
    }

    /// <summary>A snapshot-capable ASCII terminal with an execution budget for untrusted commands.</summary>
    public sealed class IntcodeAsciiTerminal : IAsciiTerminal
    {
        private readonly IntcodeMachine machine;
        private readonly long instructionBudget;
        public IntcodeAsciiTerminal(IEnumerable<long> program, long instructionBudget = 1000000)
            : this(new IntcodeMachine(program), instructionBudget) { }
        private IntcodeAsciiTerminal(IntcodeMachine machine, long instructionBudget)
        {
            if (instructionBudget <= 0) throw new ArgumentOutOfRangeException(nameof(instructionBudget));
            this.machine = machine; this.instructionBudget = instructionBudget;
        }
        public IAsciiTerminal Clone() => new IntcodeAsciiTerminal(machine.Clone(), instructionBudget);
        public AsciiTerminalResponse Exchange(string input)
        {
            machine.EnqueueAscii(input);
            if (machine.RunUntilBlocked(instructionBudget) == IntcodeEvent.InstructionLimit)
                throw new TimeoutException("The ASCII command exceeded its instruction budget.");
            string text = machine.DrainAscii(out long[] values);
            return new AsciiTerminalResponse(text, values, machine.Halted);
        }
    }
}
