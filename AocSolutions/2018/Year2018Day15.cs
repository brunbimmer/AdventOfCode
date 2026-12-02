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
    [AdventOfCode(Year = 2018, Day = 15)]
    public class Year2018Day15 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2018, 15, attribute.OverrideTestFile ?? path);
            string[] input = File.ReadAllLines(file);
            void Report(int part, object answer, string description)
            {
                _SW.Stop();
                output.WritePart(part, answer, trackTime ? _SW.Elapsed : null, description);
                if (part == 1) _SW.Restart();
            }
            _SW.Restart();
            Report(1, Battle(input, 3, false).Outcome, "Combat outcome with normal attack power");
            for (int attack = 3; attack <= 200; attack++)
            {
                var battle = Battle(input, attack, true);
                if (battle.ElvesWin) { Report(2, battle.Outcome, "Outcome at minimum elf attack with no elf deaths"); return; }
            }
            throw new InvalidOperationException("Elves cannot win without casualties.");
        }
        private sealed class Unit
        {
            public Coordinate2D Position; public char Kind; public int HitPoints = 200;
        }
        private static (long Outcome, bool ElvesWin) Battle(string[] map, int elfAttack, bool abortOnElfDeath)
        {
            var floor = new HashSet<Coordinate2D>(); var units = new List<Unit>();
            for (int y = 0; y < map.Length; y++)
                for (int x = 0; x < map[y].Length; x++)
                {
                    char c = map[y][x]; var position = new Coordinate2D(x, y);
                    if (c == '.' || c == 'E' || c == 'G') floor.Add(position);
                    if (c == 'E' || c == 'G') units.Add(new Unit { Position = position, Kind = c });
                }
            var occupied = units.ToDictionary(u => u.Position); int rounds = 0;
            while (true)
            {
                bool changed = false;
                foreach (Unit unit in units.Where(u => u.HitPoints > 0).OrderBy(u => u.Position.Y).ThenBy(u => u.Position.X).ToArray())
                {
                    if (unit.HitPoints <= 0) continue;
                    var enemies = units.Where(u => u.HitPoints > 0 && u.Kind != unit.Kind).ToArray();
                    if (enemies.Length == 0) return ((long)rounds * units.Where(u => u.HitPoints > 0).Sum(u => u.HitPoints), unit.Kind == 'E');
                    bool Adjacent(Unit enemy) => unit.Position.ManhattenDistance(enemy.Position) == 1;
                    if (!enemies.Any(Adjacent))
                    {
                        var targets = enemies.SelectMany(e => e.Position.Neighbours()).Where(p => floor.Contains(p) && !occupied.ContainsKey(p)).ToHashSet();
                        var queue = new Queue<(Coordinate2D Position, Coordinate2D First, int Distance)>();
                        var seen = new HashSet<Coordinate2D> { unit.Position };
                        foreach (var next in unit.Position.Neighbours())
                            if (floor.Contains(next) && !occupied.ContainsKey(next) && seen.Add(next)) queue.Enqueue((next, next, 1));
                        int distance = int.MaxValue; var reachable = new List<(Coordinate2D Target, Coordinate2D First)>();
                        while (queue.TryDequeue(out var current))
                        {
                            if (current.Distance > distance) break;
                            if (targets.Contains(current.Position)) { distance = current.Distance; reachable.Add((current.Position, current.First)); continue; }
                            foreach (var next in current.Position.Neighbours())
                                if (floor.Contains(next) && !occupied.ContainsKey(next) && seen.Add(next)) queue.Enqueue((next, current.First, current.Distance + 1));
                        }
                        if (reachable.Count > 0)
                        {
                            var destination = reachable.OrderBy(p => p.Target.Y).ThenBy(p => p.Target.X).First().First;
                            occupied.Remove(unit.Position); unit.Position = destination; occupied.Add(destination, unit); changed = true;
                        }
                    }
                    Unit target = enemies.Where(Adjacent).OrderBy(u => u.HitPoints).ThenBy(u => u.Position.Y).ThenBy(u => u.Position.X).FirstOrDefault();
                    if (target == null) continue;
                    target.HitPoints -= unit.Kind == 'E' ? elfAttack : 3; changed = true;
                    if (target.HitPoints <= 0)
                    {
                        occupied.Remove(target.Position);
                        if (abortOnElfDeath && target.Kind == 'E') return (0, false);
                    }
                }
                if (!changed) throw new InvalidOperationException("Combat reached a stalemate.");
                rounds++;
            }
        }
    }
}
