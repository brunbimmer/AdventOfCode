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
    [AdventOfCode(Year = 2019, Day = 7)]
    public class Year2019Day07 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2019, 7, attribute.OverrideTestFile ?? path);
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
                Report(1, MaxSignal(program, false), "Maximum thruster signal in series");
                Report(2, MaxSignal(program, true), "Maximum thruster signal with feedback");
            }
            finally { _SW.Stop(); }
        }
        private static long MaxSignal(long[] program, bool feedback) =>
            Combinatorics.Permutations(Enumerable.Range(feedback ? 5 : 0, 5)).Max(phases => Amplify(program, phases, feedback));
        private static long Amplify(long[] program, int[] phases, bool feedback)
        {
            if (!feedback)
            {
                long signal = 0;
                foreach (int phase in phases)
                {
                    long[] values = new IntcodeMachine(program).RunToHalt(phase, signal);
                    if (values.Length != 1) throw new InvalidOperationException("Each series amplifier must produce one signal.");
                    signal = values[0];
                }
                return signal;
            }
            var machines = phases.Select(phase => { var m = new IntcodeMachine(program); m.Input.Enqueue(phase); return m; }).ToArray();
            machines[0].Input.Enqueue(0); long? last = null;
            while (!machines[^1].Halted)
            {
                bool progress = false;
                for (int i = 0; i < machines.Length; i++)
                {
                    if (machines[i].Halted) continue;
                    long before = machines[i].InstructionsExecuted;
                    var result = machines[i].RunUntilEvent();
                    progress |= machines[i].InstructionsExecuted != before;
                    if (result == IntcodeEvent.Output)
                    {
                        long value = machines[i].Output.Dequeue(); machines[(i + 1) % machines.Length].Input.Enqueue(value);
                        if (i == machines.Length - 1) last = value;
                    }
                }
                if (!progress) throw new InvalidOperationException("The amplifier network is deadlocked.");
            }
            return last ?? throw new InvalidOperationException("The final amplifier produced no signal.");
        }
    }
}
