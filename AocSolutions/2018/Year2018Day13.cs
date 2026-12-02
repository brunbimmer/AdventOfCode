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
    [AdventOfCode(Year = 2018, Day = 13)]
    public class Year2018Day13 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2018, 13, attribute.OverrideTestFile ?? path);
            string[] input = File.ReadAllLines(file);
            void Report(int part, object answer, string description)
            {
                _SW.Stop();
                output.WritePart(part, answer, trackTime ? _SW.Elapsed : null, description);
                if (part == 1) _SW.Restart();
            }
            _SW.Restart();
            var result = RunCarts(input, false);
            Report(1, result.First, "Location of the first cart crash");
            Report(2, result.Last ?? "No surviving cart", "Location of the last remaining cart");
        }
        private sealed class Cart
        {
            public Coordinate2D Position; public int Direction, Turn; public bool Alive = true;
        }
        private static (string First, string Last) RunCarts(string[] input, bool stopAtFirst)
        {
            char[][] tracks = input.Select(s => s.ToCharArray()).ToArray(); var carts = new List<Cart>();
            for (int y = 0; y < tracks.Length; y++)
                for (int x = 0; x < tracks[y].Length; x++)
                {
                    int direction = "^>v<".IndexOf(tracks[y][x]);
                    if (direction < 0) continue;
                    carts.Add(new Cart { Position = new Coordinate2D(x, y), Direction = direction });
                    tracks[y][x] = direction % 2 == 0 ? '|' : '-';
                }
            var occupied = carts.ToDictionary(c => c.Position); string first = null;
            var seen = new HashSet<string>();
            while (carts.Count(c => c.Alive) > 1)
            {
                string state = string.Join(";", carts.Where(c => c.Alive).OrderBy(c => c.Position.Y).ThenBy(c => c.Position.X)
                    .Select(c => $"{c.Position.X},{c.Position.Y},{c.Direction},{c.Turn}"));
                if (!seen.Add(state)) throw new InvalidOperationException("Carts repeat without producing a last survivor.");
                foreach (var cart in carts.Where(c => c.Alive).OrderBy(c => c.Position.Y).ThenBy(c => c.Position.X).ToArray())
                {
                    if (!cart.Alive) continue;
                    occupied.Remove(cart.Position);
                    cart.Position = cart.Direction switch { 0 => cart.Position + new Coordinate2D(0, -1), 1 => cart.Position + new Coordinate2D(1, 0),
                        2 => cart.Position + new Coordinate2D(0, 1), _ => cart.Position + new Coordinate2D(-1, 0) };
                    if (occupied.Remove(cart.Position, out Cart other))
                    {
                        cart.Alive = other.Alive = false;
                        first ??= $"{cart.Position.X},{cart.Position.Y}";
                        if (stopAtFirst) return (first, null);
                        continue;
                    }
                    occupied.Add(cart.Position, cart);
                    char track = tracks[cart.Position.Y][cart.Position.X];
                    if (track == '/') cart.Direction ^= 1;
                    else if (track == '\\') cart.Direction = 3 - cart.Direction;
                    else if (track == '+') { cart.Direction = (cart.Direction + cart.Turn + 3) % 4; cart.Turn = (cart.Turn + 1) % 3; }
                    else if (track != '-' && track != '|') throw new FormatException("A cart left the tracks.");
                }
            }
            var survivor = carts.SingleOrDefault(c => c.Alive);
            if (first == null) throw new InvalidOperationException("No cart collision occurred.");
            return (first, survivor == null ? null : $"{survivor.Position.X},{survivor.Position.Y}");
        }
    }
}
