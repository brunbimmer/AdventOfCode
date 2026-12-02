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
    [AdventOfCode(Year = 2019, Day = 22)]
    public class Year2019Day22 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2019, 22, attribute.OverrideTestFile ?? path);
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
                Report(1, Shuffle(input, 10007).Apply(2019), "Position of card 2019 after shuffling");
                var repeated = Shuffle(input, BigInteger.Parse("119315717514047")).Repeat(BigInteger.Parse("101741582076661"));
                Report(2, repeated.Inverse().Apply(2020), "Card at position 2020 after repeated shuffling");
            }
            finally { _SW.Stop(); }
        }
        private static ModularAffineTransform Shuffle(string[] input, BigInteger size)
        {
            var transform = new ModularAffineTransform(1, 0, size);
            foreach (string line in input.Where(s => !string.IsNullOrWhiteSpace(s)))
            {
                ModularAffineTransform next;
                if (line == "deal into new stack") next = new(-1, -1, size);
                else if (line.StartsWith("cut ")) next = new(1, -BigInteger.Parse(line.Substring(4)), size);
                else if (line.StartsWith("deal with increment "))
                {
                    BigInteger increment = BigInteger.Parse(line.Substring(20));
                    if (BigInteger.GreatestCommonDivisor(increment, size) != 1) throw new FormatException("The deal increment must be coprime to the deck size.");
                    next = new(increment, 0, size);
                }
                else throw new FormatException("Unknown shuffle technique.");
                transform = transform.Then(next);
            }
            return transform;
        }
    }
}
