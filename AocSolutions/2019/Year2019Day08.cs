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
    [AdventOfCode(Year = 2019, Day = 8)]
    public class Year2019Day08 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2019, 8, attribute.OverrideTestFile ?? path);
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
                string data = string.Concat(input).Trim(); var image = Decode(data, 25, 6);
                Report(1, image.Checksum, "Checksum of the image layer with fewest zeroes");
                if (PixelFont.AdventOfCode.TryDecode(image.Rows, out string text))
                { Report(2, text, "Decoded image message"); output.WriteDiagnostic(string.Join(Environment.NewLine, image.Rows)); }
                else Report(2, string.Join(Environment.NewLine, image.Rows), "Rendered Image Grid");
            }
            finally { _SW.Stop(); }
        }
        private static (int Checksum, string[] Rows) Decode(string data, int width, int height)
        {
            int size = checked(width * height);
            if (size <= 0 || data.Length == 0 || data.Length % size != 0 || data.Any(c => c < '0' || c > '9')) throw new FormatException("Invalid image dimensions or pixel data.");
            string[] layers = Enumerable.Range(0, data.Length / size).Select(i => data.Substring(i * size, size)).ToArray();
            string best = layers.OrderBy(s => s.Count(c => c == '0')).First();
            char[] pixels = Enumerable.Range(0, size).Select(i => layers.Select(layer => layer[i]).FirstOrDefault(c => c != '2', '2')).ToArray();
            string[] rows = Enumerable.Range(0, height).Select(y => new string(pixels.Skip(y * width).Take(width).Select(c => c == '1' ? '#' : '.').ToArray())).ToArray();
            return (best.Count(c => c == '1') * best.Count(c => c == '2'), rows);
        }
    }
}
