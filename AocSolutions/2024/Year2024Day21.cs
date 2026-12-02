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
    [AdventOfCode(Year = 2024, Day = 21)]
    public class Year2024Day21 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2024, 21, attribute.OverrideTestFile ?? path);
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
                var codes = input.Where(s => !string.IsNullOrWhiteSpace(s)).ToArray();
                Report(1, Complexity(codes, 2), "Code complexity with two directional robots");
                Report(2, Complexity(codes, 25), "Code complexity with twenty-five directional robots");
            }
            finally { _SW.Stop(); }
        }
        private readonly record struct KeypadState(Coordinate2D Position, char Controller, bool Done);
        private static BigInteger Complexity(string[] codes, int robots)
        {
            var numeric = new[] { "789", "456", "123", " 0A" }.SelectMany((row, y) => row.Select((c, x) => (c, p: new Coordinate2D(x, y))))
                .Where(p => p.c != ' ').ToDictionary(p => p.c, p => p.p);
            var directional = new[] { " ^A", "<v>" }.SelectMany((row, y) => row.Select((c, x) => (c, p: new Coordinate2D(x, y))))
                .Where(p => p.c != ' ').ToDictionary(p => p.c, p => p.p);
            var memo = new Dictionary<(bool Numeric, char From, char To, int Depth), long>();
            var moves = new[] { (Key: '^', Delta: new Coordinate2D(0, -1)), (Key: 'v', Delta: new Coordinate2D(0, 1)), (Key: '<', Delta: new Coordinate2D(-1, 0)), (Key: '>', Delta: new Coordinate2D(1, 0)) };
            long Cost(bool numberPad, char from, char to, int depth)
            {
                var key = (numberPad, from, to, depth); if (memo.TryGetValue(key, out long cached)) return cached;
                var pad = numberPad ? numeric : directional; var valid = pad.Values.ToHashSet();
                IEnumerable<(KeypadState Next, long Cost)> Neighbors(KeypadState state)
                {
                    if (state.Done) yield break;
                    if (state.Position == pad[to])
                        yield return (state with { Done = true }, depth == 0 ? 1 : Cost(false, state.Controller, 'A', depth - 1));
                    foreach (var move in moves)
                    {
                        var next = state.Position + move.Delta;
                        if (valid.Contains(next)) yield return (new KeypadState(next, move.Key, false), depth == 0 ? 1 : Cost(false, state.Controller, move.Key, depth - 1));
                    }
                }
                return memo[key] = GraphAlgorithms.ShortestPathCost(new KeypadState(pad[from], 'A', false), s => s.Done, Neighbors);
            }
            BigInteger total = 0;
            foreach (string code in codes)
            {
                if (!Regex.IsMatch(code, @"^\d+A$")) throw new FormatException("Each door code must contain digits followed by A.");
                char current = 'A'; long length = 0;
                foreach (char next in code) { length = checked(length + Cost(true, current, next, robots)); current = next; }
                total += BigInteger.Parse(code.Substring(0, code.Length - 1)) * length;
            }
            return total;
        }
    }
}
