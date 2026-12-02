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
    [AdventOfCode(Year = 2019, Day = 14)]
    public class Year2019Day14 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2019, 14, attribute.OverrideTestFile ?? path);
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
                var reactions = ParseReactions(input);
                Report(1, OreRequired(reactions, 1), "ORE required to produce one FUEL");
                const long budget = 1000000000000; long low = 0, high = 1;
                while (OreRequired(reactions, high) <= budget) { low = high; high = checked(high * 2); }
                while (high - low > 1)
                { long middle = low + (high - low) / 2; if (OreRequired(reactions, middle) <= budget) low = middle; else high = middle; }
                Report(2, low, "Maximum FUEL from one trillion ORE");
            }
            finally { _SW.Stop(); }
        }
        private sealed record Chemical(string Name, BigInteger Quantity);
        private sealed record Reaction(BigInteger Output, Chemical[] Ingredients);
        private static Dictionary<string, Reaction> ParseReactions(string[] input)
        {
            Chemical Parse(string text)
            {
                string[] words = text.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var chemical = new Chemical(words[1], BigInteger.Parse(words[0]));
                if (chemical.Quantity <= 0) throw new FormatException("Reaction quantities must be positive.");
                return chemical;
            }
            var reactions = new Dictionary<string, Reaction>();
            foreach (string line in input.Where(s => s.Length > 0))
            {
                string[] sides = line.Split("=>"); Chemical result = Parse(sides[1]);
                if (result.Name == "ORE") throw new FormatException("ORE cannot be manufactured.");
                reactions.Add(result.Name, new Reaction(result.Quantity, sides[0].Split(',').Select(Parse).ToArray()));
            }
            var visited = new HashSet<string>(); var active = new HashSet<string>();
            void Validate(string name)
            {
                if (name == "ORE" || visited.Contains(name)) return;
                if (!active.Add(name)) throw new FormatException("Reaction dependencies contain a cycle.");
                if (!reactions.TryGetValue(name, out var reaction)) throw new FormatException($"No reaction produces {name}.");
                foreach (var ingredient in reaction.Ingredients) Validate(ingredient.Name);
                active.Remove(name); visited.Add(name);
            }
            Validate("FUEL"); return reactions;
        }
        private static BigInteger OreRequired(Dictionary<string, Reaction> reactions, long fuel)
        {
            var surplus = new Dictionary<string, BigInteger>();
            BigInteger Produce(string name, BigInteger amount)
            {
                if (name == "ORE") return amount;
                BigInteger available = surplus.GetValueOrDefault(name), used = BigInteger.Min(available, amount);
                surplus[name] = available - used; amount -= used;
                if (amount.IsZero) return 0;
                Reaction reaction = reactions[name]; BigInteger batches = (amount + reaction.Output - 1) / reaction.Output;
                surplus[name] += batches * reaction.Output - amount;
                return reaction.Ingredients.Aggregate(BigInteger.Zero, (ore, ingredient) => ore + Produce(ingredient.Name, ingredient.Quantity * batches));
            }
            return Produce("FUEL", fuel);
        }
    }
}
