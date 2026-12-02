using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using AdventFileIO;
using Common;
using CommonAlgorithms;

namespace AdventOfCode
{
    [AdventOfCode(Year = 2018, Day = 10)]
    public class Year2018Day10 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2018, 10, attribute.OverrideTestFile ?? path);
            string[] input = File.ReadAllLines(file);
            void Report(int part, object answer, string description)
            {
                _SW.Stop();
                output.WritePart(part, answer, trackTime ? _SW.Elapsed : null, description);
                if (part == 1) _SW.Restart();
            }
            _SW.Restart();
            var stars = input.Where(s => s.Length > 0).Select(IntUtilities.ExtractLongs).ToArray();
            long seconds = MessageTime(stars);
            var points = stars.Select(p => new Coordinate2DLong(p[0] + p[2] * seconds, p[1] + p[3] * seconds)).ToHashSet();
            long minX = points.Min(p => p.X), maxX = points.Max(p => p.X), minY = points.Min(p => p.Y), maxY = points.Max(p => p.Y);
            if ((maxX - minX + 1) * (maxY - minY + 1) > 1000000) throw new InvalidOperationException("The aligned sky is too large to render.");
            string image = string.Join(Environment.NewLine, Enumerable.Range(0, checked((int)(maxY - minY + 1)))
                .Select(y => new string(Enumerable.Range(0, checked((int)(maxX - minX + 1)))
                    .Select(x => points.Contains(new Coordinate2DLong(x + minX, y + minY)) ? '#' : '.').ToArray())));
            if (PixelFont.AdventOfCode.TryDecode(image.Split(Environment.NewLine), out string message))
            {
                Report(1, message, "Message formed by the stars");
                output.WriteDiagnostic(image);
            }
            else Report(1, image, "Rendered Star Message");
            Report(2, seconds, "Seconds until the message appears");
        }
        private static long MessageTime(long[][] stars)
        {
            // Between coordinate crossings the positive bounding-box dimensions are linear.
            // Their product is monotone or concave, so its minimum is beside a crossing.
            var candidates = new HashSet<long> { 0 };
            for (int i = 0; i < stars.Length; i++)
                for (int j = i + 1; j < stars.Length; j++)
                    for (int axis = 0; axis < 2; axis++)
                    {
                        long numerator = stars[j][axis] - stars[i][axis], denominator = stars[i][axis + 2] - stars[j][axis + 2];
                        if (denominator == 0) continue;
                        if (denominator < 0) { denominator = -denominator; numerator = -numerator; }
                        if (numerator < 0) continue;
                        candidates.Add(numerator / denominator);
                        if (numerator % denominator != 0) candidates.Add(numerator / denominator + 1);
                    }
            System.Numerics.BigInteger? best = null; long result = 0;
            foreach (long time in candidates.OrderBy(t => t))
            {
                long minX = long.MaxValue, minY = long.MaxValue, maxX = long.MinValue, maxY = long.MinValue;
                foreach (long[] p in stars)
                {
                    long x = checked(p[0] + time * p[2]), y = checked(p[1] + time * p[3]);
                    minX = Math.Min(minX, x); maxX = Math.Max(maxX, x); minY = Math.Min(minY, y); maxY = Math.Max(maxY, y);
                }
                var area = ((System.Numerics.BigInteger)maxX - minX + 1) * ((System.Numerics.BigInteger)maxY - minY + 1);
                if (best == null || area < best.Value) { best = area; result = time; }
            }
            return result;
        }
    }
}
