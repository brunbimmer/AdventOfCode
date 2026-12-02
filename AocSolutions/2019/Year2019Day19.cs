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
    [AdventOfCode(Year = 2019, Day = 19)]
    public class Year2019Day19 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2019, 19, attribute.OverrideTestFile ?? path);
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
                long[] program = IntUtilities.ExtractLongs(string.Join(",", input)); var cache = new Dictionary<Coordinate2D, bool>();
                bool Beam(int x, int y)
                {
                    var point = new Coordinate2D(x, y); if (cache.TryGetValue(point, out bool value)) return value;
                    long[] response = new IntcodeMachine(program).RunToHalt(x, y);
                    if (response.Length != 1 || response[0] < 0 || response[0] > 1) throw new InvalidOperationException("Invalid tractor-beam probe response.");
                    return cache[point] = response[0] == 1;
                }
                int count = 0; for (int y = 0; y < 50; y++) for (int x = 0; x < 50; x++) if (Beam(x, y)) count++;
                Report(1, count, "Points affected by the beam in the 50 by 50 scan");
                var square = FindSquare(Beam, 100);
                Report(2, (long)square.X * 10000 + square.Y, "Ten thousand times X plus Y of the nearest fitting square");
            }
            finally { _SW.Stop(); }
        }
        private static Coordinate2D FindSquare(Func<int, int, bool> beam, int size)
        {
            if (size < 1) throw new ArgumentOutOfRangeException(nameof(size));
            // The puzzle's beam is contiguous on each row, with both edges advancing rightward.
            int x = 0;
            for (int bottom = size - 1; ; bottom = checked(bottom + 1))
            {
                while (!beam(x, bottom)) x = checked(x + 1);
                int top = bottom - size + 1;
                if (beam(checked(x + size - 1), top)) return new Coordinate2D(x, top);
            }
        }
    }
}
