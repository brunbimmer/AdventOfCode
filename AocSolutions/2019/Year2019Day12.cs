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
    [AdventOfCode(Year = 2019, Day = 12)]
    public class Year2019Day12 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2019, 12, attribute.OverrideTestFile ?? path);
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
                long[][] positions = input.Where(s => s.Length > 0).Select(IntUtilities.ExtractLongs).ToArray();
                if (positions.Any(p => p.Length != 3)) throw new FormatException("Each moon needs three coordinates.");
                Report(1, Energy(positions, 1000), "Total energy after one thousand time steps");
                BigInteger period = 1;
                for (int axis = 0; axis < 3; axis++) period = Numerics.Lcm(period, new BigInteger(AxisPeriod(positions.Select(p => p[axis]).ToArray())));
                Report(2, period, "Steps until all positions and velocities repeat");
            }
            finally { _SW.Stop(); }
        }
        private static void StepAxis(long[] positions, long[] velocities)
        {
            for (int i = 0; i < positions.Length; i++)
                for (int j = i + 1; j < positions.Length; j++)
                { int direction = positions[j].CompareTo(positions[i]); velocities[i] += direction; velocities[j] -= direction; }
            for (int i = 0; i < positions.Length; i++) positions[i] += velocities[i];
        }
        private static long Energy(long[][] initial, int steps)
        {
            long[][] positions = initial.Select(p => (long[])p.Clone()).ToArray(), velocities = initial.Select(_ => new long[3]).ToArray();
            for (int step = 0; step < steps; step++)
                for (int axis = 0; axis < 3; axis++)
                {
                    long[] p = positions.Select(row => row[axis]).ToArray(), v = velocities.Select(row => row[axis]).ToArray();
                    StepAxis(p, v);
                    for (int i = 0; i < p.Length; i++) { positions[i][axis] = p[i]; velocities[i][axis] = v[i]; }
                }
            return positions.Select((p, i) => p.Sum(Math.Abs) * velocities[i].Sum(Math.Abs)).Sum();
        }
        private static long AxisPeriod(long[] initial)
        {
            var positions = (long[])initial.Clone(); var velocities = new long[initial.Length]; long steps = 0;
            do { StepAxis(positions, velocities); steps++; } while (!positions.SequenceEqual(initial) || velocities.Any(v => v != 0));
            return steps;
        }
    }
}
