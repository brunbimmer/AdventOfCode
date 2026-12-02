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
    [AdventOfCode(Year = 2018, Day = 24)]
    public class Year2018Day24 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2018, 24, attribute.OverrideTestFile ?? path);
            string[] input = File.ReadAllLines(file);
            void Report(int part, object answer, string description)
            {
                _SW.Stop();
                output.WritePart(part, answer, trackTime ? _SW.Elapsed : null, description);
                if (part == 1) _SW.Restart();
            }
            _SW.Restart();
            var groups = ParseArmies(input);
            var first = Fight(groups, 0);
            if (first.Winner < 0) throw new InvalidOperationException("The unboosted battle is a stalemate.");
            Report(1, first.Units, "Units remaining in the winning army");
            if (groups.Where(g => g.Army == 1).Any(g => groups.Where(a => a.Army == 0).All(a => g.Immunities.Contains(a.Type))))
                throw new InvalidOperationException("Infection immunity prevents an immune-system victory at any boost.");
            // Beyond this bound every damaging immune hit kills its target; all selection rankings are stable.
            long bound = checked(groups.Max(g => g.Units * g.HitPoints) + groups.Max(g => g.Units) * groups.Max(g => g.Damage) + 1);
            for (long boost = 0; boost <= bound; boost++)
            {
                var result = Fight(groups, boost);
                if (result.Winner == 0) { Report(2, result.Units, "Immune-system survivors at the minimum winning boost"); return; }
            }
            throw new InvalidOperationException("The immune system cannot win at any boost.");
        }
        private sealed record Group(int Id, int Army, long Units, long HitPoints, long Damage, string Type, int Initiative,
            HashSet<string> Weaknesses, HashSet<string> Immunities);
        private sealed class ArmyGroup
        {
            public Group Template; public long Units, Damage;
            public long Power => checked(Units * Damage);
            public long DamageTo(ArmyGroup other) => other.Template.Immunities.Contains(Template.Type) ? 0 :
                checked(Power * (other.Template.Weaknesses.Contains(Template.Type) ? 2 : 1));
        }
        private static List<Group> ParseArmies(string[] input)
        {
            var groups = new List<Group>(); int army = -1;
            var pattern = new Regex(@"^(\d+) units each with (\d+) hit points(?: \(([^)]*)\))? with an attack that does (\d+) (\w+) damage at initiative (\d+)$");
            foreach (string line in input.Where(s => s.Length > 0))
            {
                if (line == "Immune System:") { army = 0; continue; }
                if (line == "Infection:") { army = 1; continue; }
                var match = pattern.Match(line);
                if (!match.Success || army < 0) throw new FormatException("Invalid army group.");
                var weak = new HashSet<string>(); var immune = new HashSet<string>();
                foreach (string clause in match.Groups[3].Value.Split(';', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
                {
                    bool weakness = clause.StartsWith("weak to ");
                    if (!weakness && !clause.StartsWith("immune to ")) throw new FormatException("Invalid resistance clause.");
                    (weakness ? weak : immune).UnionWith(clause.Substring(weakness ? 8 : 10).Split(',', StringSplitOptions.TrimEntries));
                }
                groups.Add(new Group(groups.Count, army, long.Parse(match.Groups[1].Value), long.Parse(match.Groups[2].Value), long.Parse(match.Groups[4].Value),
                    match.Groups[5].Value, int.Parse(match.Groups[6].Value), weak, immune));
            }
            return groups;
        }
        private static (int Winner, long Units) Fight(List<Group> templates, long boost)
        {
            var groups = templates.Select(g => new ArmyGroup { Template = g, Units = g.Units, Damage = checked(g.Damage + (g.Army == 0 ? boost : 0)) }).ToArray();
            while (groups.Where(g => g.Units > 0).Select(g => g.Template.Army).Distinct().Count() > 1)
            {
                var targets = new Dictionary<ArmyGroup, ArmyGroup>(); var selected = new HashSet<ArmyGroup>();
                foreach (var attacker in groups.Where(g => g.Units > 0).OrderByDescending(g => g.Power).ThenByDescending(g => g.Template.Initiative))
                {
                    var defender = groups.Where(g => g.Units > 0 && g.Template.Army != attacker.Template.Army && !selected.Contains(g) && attacker.DamageTo(g) > 0)
                        .OrderByDescending(g => attacker.DamageTo(g)).ThenByDescending(g => g.Power).ThenByDescending(g => g.Template.Initiative).FirstOrDefault();
                    if (defender != null) { targets.Add(attacker, defender); selected.Add(defender); }
                }
                long killed = 0;
                foreach (var attacker in groups.OrderByDescending(g => g.Template.Initiative))
                    if (attacker.Units > 0 && targets.TryGetValue(attacker, out var defender) && defender.Units > 0)
                    {
                        long deaths = Math.Min(defender.Units, attacker.DamageTo(defender) / defender.Template.HitPoints);
                        defender.Units -= deaths; killed += deaths;
                    }
                if (killed == 0) return (-1, groups.Sum(g => g.Units));
            }
            return (groups.FirstOrDefault(g => g.Units > 0)?.Template.Army ?? -1, groups.Sum(g => g.Units));
        }
    }
}
