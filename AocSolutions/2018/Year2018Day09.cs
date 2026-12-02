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
    [AdventOfCode(Year = 2018, Day = 9)]
    public class Year2018Day09 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2018, 9, attribute.OverrideTestFile ?? path);
            string[] input = File.ReadAllLines(file);
            void Report(int part, object answer, string description)
            {
                _SW.Stop();
                output.WritePart(part, answer, trackTime ? _SW.Elapsed : null, description);
                if (part == 1) _SW.Restart();
            }
            _SW.Restart();
            int[] numbers = IntUtilities.ExtractIntegers(input[0]);
            Report(1, Play(numbers[0], numbers[1]), "Winning marble-game score");
            Report(2, Play(numbers[0], checked(numbers[1] * 100)), "Winning score with 100 times as many marbles");
        }
        private static long Play(int players, int last)
        {
            if (players <= 0 || last < 0) throw new ArgumentOutOfRangeException();
            var circle = new IndexedCircularList(checked(last + 1)); var scores = new long[players]; int current = 0;
            for (int marble = 1; marble <= last; marble++)
                if (marble % 23 == 0)
                {
                    for (int i = 0; i < 7; i++) current = circle.Previous(current);
                    scores[(marble - 1) % players] += (long)marble + current;
                    current = circle.Remove(current);
                }
                else { circle.InsertAfter(circle.Next(current), marble); current = marble; }
            return scores.Max();
        }
    }
}
