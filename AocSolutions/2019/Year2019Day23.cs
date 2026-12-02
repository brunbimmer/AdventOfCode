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
    [AdventOfCode(Year = 2019, Day = 23)]
    public class Year2019Day23 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2019, 23, attribute.OverrideTestFile ?? path);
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
                var result = Network(program, 50);
                Report(1, result.First, "Y of the first packet sent to address 255");
                Report(2, result.Repeated, "First NAT Y delivered twice consecutively");
            }
            finally { _SW.Stop(); }
        }
        private static (long First, long Repeated) Network(long[] program, int count)
        {
            if (count <= 0 || count > 255) throw new ArgumentOutOfRangeException(nameof(count));
            var computers = Enumerable.Range(0, count).Select(address => { var m = new IntcodeMachine(program); m.Input.Enqueue(address); return m; }).ToArray();
            var packets = computers.Select(_ => new List<long>()).ToArray();
            (long X, long Y)? nat = null; long? first = null, lastDelivered = null;
            while (true)
            {
                bool activity = false;
                for (int i = 0; i < computers.Length; i++)
                {
                    var machine = computers[i]; activity |= machine.Input.Count > 0; bool suppliedEmpty = false;
                    while (true)
                    {
                        var status = machine.RunUntilEvent();
                        if (status == IntcodeEvent.Halted) throw new InvalidOperationException("A network computer unexpectedly halted.");
                        if (status == IntcodeEvent.WaitingForInput)
                        {
                            if (suppliedEmpty) break;
                            machine.Input.Enqueue(-1); suppliedEmpty = true; continue;
                        }
                        activity = true; var packet = packets[i]; packet.Add(machine.Output.Dequeue());
                        if (packet.Count != 3) continue;
                        long destination = packet[0], x = packet[1], y = packet[2]; packet.Clear();
                        if (destination == 255) { first ??= y; nat = (x, y); }
                        else
                        {
                            if (destination < 0 || destination >= count) throw new InvalidOperationException("A packet has an invalid destination.");
                            computers[(int)destination].Input.Enqueue(x); computers[(int)destination].Input.Enqueue(y);
                        }
                    }
                }
                if (activity || computers.Any(m => m.Input.Count != 0) || packets.Any(p => p.Count != 0)) continue;
                if (!nat.HasValue) throw new InvalidOperationException("The network is idle without a NAT packet.");
                computers[0].Input.Enqueue(nat.Value.X); computers[0].Input.Enqueue(nat.Value.Y);
                if (lastDelivered == nat.Value.Y) return (first.Value, nat.Value.Y);
                lastDelivered = nat.Value.Y;
            }
        }
    }
}
