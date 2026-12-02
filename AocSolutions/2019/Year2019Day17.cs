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
    [AdventOfCode(Year = 2019, Day = 17)]
    public class Year2019Day17 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2019, 17, attribute.OverrideTestFile ?? path);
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
                string picture = new string(new IntcodeMachine(program).RunToHalt().Select(v => checked((char)v)).ToArray());
                string[] rows = picture.TrimEnd('\n', '\r').Replace("\r", "").Split('\n');
                var map = Scaffold(rows);
                Report(1, map.Where(p => p.Neighbours().All(map.Contains)).Sum(p => p.X * p.Y), "Sum of scaffold intersection alignment parameters");
                var movement = FindMovement(rows);
                var robot = new IntcodeMachine(program); robot[0] = 2;
                var functions = movement.Routines.ToList(); while (functions.Count < 3) functions.Add(functions[0]);
                robot.EnqueueAscii(movement.Main + "\n" + string.Join("\n", functions) + "\nn\n");
                long[] values = robot.RunToHalt();
                if (values.Length == 0 || values[^1] <= 127) throw new InvalidOperationException("The vacuum robot did not report collected dust.");
                Report(2, values[^1], "Dust collected by the programmed vacuum robot");
            }
            finally { _SW.Stop(); }
        }
        private static HashSet<Coordinate2D> Scaffold(string[] rows) => rows.SelectMany((row, y) => row.Select((c, x) => (c, x, y)))
            .Where(p => p.c == '#' || "^>v<".Contains(p.c)).Select(p => new Coordinate2D(p.x, p.y)).ToHashSet();
        private static CompressedTokenProgram FindMovement(string[] rows)
        {
            var map = Scaffold(rows); var indices = map.Select((p, i) => (p, i)).ToDictionary(p => p.p, p => p.i);
            var robots = rows.SelectMany((row, y) => row.Select((c, x) => (c, x, y))).Where(p => "^>v<".Contains(p.c)).ToArray();
            if (robots.Length != 1) throw new FormatException("Expected one vacuum robot.");
            var robot = robots[0]; var start = new Coordinate2D(robot.x, robot.y); int direction = "^>v<".IndexOf(robot.c);
            var deltas = new[] { new Coordinate2D(0, -1), new Coordinate2D(1, 0), new Coordinate2D(0, 1), new Coordinate2D(-1, 0) };
            BigInteger all = (BigInteger.One << map.Count) - 1;
            var route = new List<string>(); var active = new HashSet<(Coordinate2D, int, BigInteger)>(); CompressedTokenProgram result = null;
            bool Search(Coordinate2D position, int facing, BigInteger visited)
            {
                if (visited == all && TokenRoutineCompressor.TryCompress(route, out result, tokenGroupSize: 2)) return true;
                // Ten main calls, each containing at most five turn/distance pairs, fit the protocol's 20-character limits.
                if (route.Count >= 100 || !active.Add((position, facing, visited))) return false;
                foreach (var turn in new[] { (Name: "L", Delta: 3), (Name: "R", Delta: 1) })
                {
                    int nextDirection = (facing + turn.Delta) % 4; var next = position; BigInteger covered = visited;
                    var stops = new List<(Coordinate2D Position, int Steps, BigInteger Covered)>(); int steps = 0;
                    while (map.Contains(next + deltas[nextDirection]))
                    {
                        next += deltas[nextDirection]; steps++; covered |= BigInteger.One << indices[next];
                        if (covered == all || map.Contains(next + deltas[(nextDirection + 1) % 4]) || map.Contains(next + deltas[(nextDirection + 3) % 4]))
                            stops.Add((next, steps, covered));
                    }
                    foreach (var stop in stops.AsEnumerable().Reverse())
                    {
                        route.Add(turn.Name); route.Add(stop.Steps.ToString());
                        if (Search(stop.Position, nextDirection, stop.Covered)) return true;
                        route.RemoveRange(route.Count - 2, 2);
                    }
                }
                active.Remove((position, facing, visited)); return false;
            }
            if (!Search(start, direction, BigInteger.One << indices[start])) throw new InvalidOperationException("No scaffold-covering route fits the vacuum robot's routine limits.");
            return result;
        }
    }
}
