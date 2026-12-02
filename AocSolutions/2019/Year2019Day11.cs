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
    [AdventOfCode(Year = 2019, Day = 11)]
    public class Year2019Day11 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2019, 11, attribute.OverrideTestFile ?? path);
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
                Report(1, Paint(program, false).Painted.Count, "Panels painted at least once");
                var registration = Paint(program, true).White;
                string[] rows = Render(registration);
                if (PixelFont.AdventOfCode.TryDecode(rows, out string text))
                { Report(2, text, "Registration identifier painted on the hull"); output.WriteDiagnostic(string.Join(Environment.NewLine, rows)); }
                else Report(2, string.Join(Environment.NewLine, rows), "Painted Registration Grid");
            }
            finally { _SW.Stop(); }
        }
        private static (HashSet<Coordinate2D> Painted, HashSet<Coordinate2D> White) Paint(long[] program, bool startWhite)
        {
            var machine = new IntcodeMachine(program); var painted = new HashSet<Coordinate2D>(); var white = new HashSet<Coordinate2D>();
            var position = new Coordinate2D(0, 0); int direction = 0; long? color = null;
            var directions = new[] { new Coordinate2D(0, -1), new Coordinate2D(1, 0), new Coordinate2D(0, 1), new Coordinate2D(-1, 0) };
            if (startWhite) white.Add(position);
            while (true)
            {
                var status = machine.RunUntilEvent();
                if (status == IntcodeEvent.Halted)
                {
                    if (color.HasValue) throw new InvalidOperationException("Incomplete robot output pair.");
                    return (painted, white);
                }
                if (status == IntcodeEvent.WaitingForInput)
                {
                    if (color.HasValue) throw new InvalidOperationException("The robot requested input between paint and turn outputs.");
                    machine.Input.Enqueue(white.Contains(position) ? 1 : 0); continue;
                }
                long value = machine.Output.Dequeue();
                if (value != 0 && value != 1) throw new InvalidOperationException("Invalid robot color or turn.");
                if (!color.HasValue) { color = value; continue; }
                painted.Add(position);
                if (color == 1) white.Add(position); else white.Remove(position);
                direction = (direction + (value == 0 ? 3 : 1)) % 4; position += directions[direction]; color = null;
            }
        }
        private static string[] Render(HashSet<Coordinate2D> white)
        {
            if (white.Count == 0) return new[] { "." };
            int minX = white.Min(p => p.X), minY = white.Min(p => p.Y);
            return Enumerable.Range(minY, white.Max(p => p.Y) - minY + 1).Select(y =>
                new string(Enumerable.Range(minX, white.Max(p => p.X) - minX + 1).Select(x => white.Contains(new Coordinate2D(x, y)) ? '#' : '.').ToArray())).ToArray();
        }
    }
}
