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
    [AdventOfCode(Year = 2018, Day = 14)]
    public class Year2018Day14 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2018, 14, attribute.OverrideTestFile ?? path);
            string[] input = File.ReadAllLines(file);
            void Report(int part, object answer, string description)
            {
                _SW.Stop();
                output.WritePart(part, answer, trackTime ? _SW.Elapsed : null, description);
                if (part == 1) _SW.Restart();
            }
            _SW.Restart();
            string text = input[0].Trim();
            var result = Recipes(text);
            Report(1, result.Scores, "Ten recipe scores after the requested recipes");
            Report(2, result.Index, "Recipes before the target score sequence");
        }
        private static (string Scores, long Index) Recipes(string text)
        {
            if (text.Length == 0 || text.Any(c => c < '0' || c > '9')) throw new FormatException("Expected a recipe count in decimal digits.");
            int count = int.Parse(text), needed = checked(count + 10);
            var matcher = new SequenceMatcher<byte>(text.Select(c => (byte)(c - '0')));
            var recipes = new List<byte>(); int first = 0, second = 1; long found = -1;
            void Append(byte value) { recipes.Add(value); if (matcher.Push(value) && found < 0) found = matcher.ProcessedCount - text.Length; }
            Append(3); Append(7);
            while (recipes.Count < needed || found < 0)
            {
                int sum = recipes[first] + recipes[second];
                if (sum >= 10) Append(1);
                Append((byte)(sum % 10));
                first = (first + 1 + recipes[first]) % recipes.Count;
                second = (second + 1 + recipes[second]) % recipes.Count;
            }
            return (new string(recipes.Skip(count).Take(10).Select(n => (char)('0' + n)).ToArray()), found);
        }
    }
}
