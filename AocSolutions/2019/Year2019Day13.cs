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
    [AdventOfCode(Year = 2019, Day = 13)]
    public class Year2019Day13 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2019, 13, attribute.OverrideTestFile ?? path);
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
                Report(1, Arcade(program, false).Blocks, "Block tiles on the initial arcade screen");
                Report(2, Arcade(program, true).Score, "Final score after clearing the arcade");
            }
            finally { _SW.Stop(); }
        }
        private static (int Blocks, long Score) Arcade(long[] program, bool freePlay)
        {
            var machine = new IntcodeMachine(program); if (freePlay) machine[0] = 2;
            var tiles = new Dictionary<Coordinate2D, long>(); var packet = new List<long>(); long score = 0, ball = 0, paddle = 0;
            while (true)
            {
                var status = machine.RunUntilEvent();
                if (status == IntcodeEvent.Halted)
                {
                    if (packet.Count != 0) throw new InvalidOperationException("Incomplete arcade output triple.");
                    return (tiles.Values.Count(tile => tile == 2), score);
                }
                if (status == IntcodeEvent.WaitingForInput)
                {
                    if (!freePlay) throw new InvalidOperationException("The initial arcade display requested joystick input.");
                    machine.Input.Enqueue(ball.CompareTo(paddle)); continue;
                }
                packet.Add(machine.Output.Dequeue());
                if (packet.Count != 3) continue;
                if (packet[0] == -1 && packet[1] == 0) score = packet[2];
                else
                {
                    tiles[new Coordinate2D(checked((int)packet[0]), checked((int)packet[1]))] = packet[2];
                    if (packet[2] == 3) paddle = packet[0]; if (packet[2] == 4) ball = packet[0];
                }
                packet.Clear();
            }
        }
    }
}
