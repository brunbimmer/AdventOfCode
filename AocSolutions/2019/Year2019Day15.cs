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
    [AdventOfCode(Year = 2019, Day = 15)]
    public class Year2019Day15 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2019, 15, attribute.OverrideTestFile ?? path);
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
                var result = Explore(program);
                Report(1, result.Distance, "Shortest path to the oxygen system");
                Report(2, result.FillTime, "Minutes for oxygen to fill the explored area");
            }
            finally { _SW.Stop(); }
        }
        private static (int Distance, int FillTime) Explore(long[] program)
        {
            var origin = new Coordinate2D(0, 0); var open = new HashSet<Coordinate2D> { origin }; var visited = new HashSet<Coordinate2D> { origin };
            var pending = new Queue<(Coordinate2D Position, IntcodeMachine Machine)>(); pending.Enqueue((origin, new IntcodeMachine(program)));
            Coordinate2D oxygen = null;
            var movements = new[] { new Coordinate2D(0, -1), new Coordinate2D(0, 1), new Coordinate2D(-1, 0), new Coordinate2D(1, 0) };
            while (pending.TryDequeue(out var state))
                for (int direction = 0; direction < movements.Length; direction++)
                {
                    var next = state.Position + movements[direction]; if (!visited.Add(next)) continue;
                    var machine = state.Machine.Clone(); machine.Input.Enqueue(direction + 1);
                    if (machine.RunUntilEvent() != IntcodeEvent.Output) throw new InvalidOperationException("The repair droid did not return a movement status.");
                    long status = machine.Output.Dequeue();
                    if (status == 0) continue;
                    if (status != 1 && status != 2) throw new InvalidOperationException("Unknown repair-droid movement status.");
                    open.Add(next); if (status == 2) oxygen = next; pending.Enqueue((next, machine));
                }
            if (oxygen == null) throw new InvalidOperationException("No oxygen system was found.");
            IEnumerable<Coordinate2D> Neighbors(Coordinate2D p) => p.Neighbours().Where(open.Contains);
            return (GraphAlgorithms.BreadthFirstDistances(origin, Neighbors)[oxygen], GraphAlgorithms.BreadthFirstDistances(oxygen, Neighbors).Values.Max());
        }
    }
}
