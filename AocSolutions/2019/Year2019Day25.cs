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
    [AdventOfCode(Year = 2019, Day = 25)]
    public class Year2019Day25 : IAdventOfCode
    {
        public Stopwatch _SW { get; set; } = new Stopwatch();
        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            var attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));
            string file = FileIOHelper.getInstance().InitFileInput(2019, 25, attribute.OverrideTestFile ?? path);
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
                long[] program = IntUtilities.ExtractLongs(string.Join(",", input));
                Report(1, SolveAdventure(new IntcodeAsciiTerminal(program)), "Airlock keypad access code");
            }
            finally { _SW.Stop(); }
        }
        private sealed record Room(string Name, string[] Doors, string[] Items);
        private static string[] ReadList(string text, string heading)
        {
            string[] lines = text.Replace("\r", "").Split('\n'); int start = Array.FindIndex(lines, line => line == heading);
            return start < 0 ? Array.Empty<string>() : lines.Skip(start + 1).TakeWhile(line => line.StartsWith("- ")).Select(line => line.Substring(2)).ToArray();
        }
        private static Room ReadRoom(string text)
        {
            var headers = Regex.Matches(text.Replace("\r", ""), @"^== (.+) ==$", RegexOptions.Multiline);
            if (headers.Count == 0) throw new InvalidOperationException("The adventure response contains no room description.");
            var header = headers[^1]; string description = text.Replace("\r", "").Substring(header.Index);
            return new Room(header.Groups[1].Value, ReadList(description, "Doors here lead:"), ReadList(description, "Items here:"));
        }
        private static string AccessCode(AsciiTerminalResponse response)
        {
            var match = Regex.Match(response.Text, @"typing (\d+) on the keypad", RegexOptions.IgnoreCase);
            return match.Success ? match.Groups[1].Value : response.Values.Count == 1 && response.Values[0] > 127 ? response.Values[0].ToString() : null;
        }
        private static string Opposite(string direction) => direction switch
        { "north" => "south", "south" => "north", "east" => "west", "west" => "east", _ => throw new FormatException("Unknown adventure direction.") };
        private static string SolveAdventure(IAsciiTerminal terminal)
        {
            var initial = terminal.Exchange(""); string immediate = AccessCode(initial); if (immediate != null) return immediate;
            var start = ReadRoom(initial.Text); var visited = new HashSet<string>(); var inventory = new List<string>();
            var graph = new Dictionary<string, Dictionary<string, string>>(); string checkpoint = null, crossing = null, answer = null;
            AsciiTerminalResponse Command(string command) => terminal.Exchange(command + "\n");
            void Explore(Room room)
            {
                visited.Add(room.Name); graph.TryAdd(room.Name, new Dictionary<string, string>());
                foreach (string item in room.Items)
                {
                    // Trial commands run on a snapshot: fatal, trapping and nonterminating items cannot damage the exploration state.
                    var trial = terminal.Clone();
                    try
                    {
                        var take = trial.Exchange("take " + item + "\n");
                        if (take.Halted || !take.Text.Contains("You take the " + item + ".")) continue;
                        var inv = trial.Exchange("inv\n");
                        if (inv.Halted || !ReadList(inv.Text, "Items in your inventory:").Contains(item)) continue;
                        var drop = trial.Exchange("drop " + item + "\n");
                        if (drop.Halted || !drop.Text.Contains("You drop the " + item + ".")) continue;
                        take = trial.Exchange("take " + item + "\n");
                        if (take.Halted || !take.Text.Contains("You take the " + item + ".")) continue;
                        terminal = trial; inventory.Add(item);
                    }
                    catch (TimeoutException) { }
                    catch (InvalidOperationException) { }
                }
                foreach (string direction in room.Doors)
                {
                    if (graph[room.Name].ContainsKey(direction)) continue;
                    var response = Command(direction); answer = AccessCode(response); if (answer != null) return;
                    if (response.Halted) throw new InvalidOperationException("The adventure halted during exploration.");
                    Room next = ReadRoom(response.Text);
                    if (response.Text.Contains("Alert!"))
                    {
                        if (next.Name != room.Name) throw new InvalidOperationException("The pressure floor did not return the droid to its checkpoint.");
                        checkpoint = room.Name; crossing = direction; continue;
                    }
                    if (next.Name == room.Name) throw new InvalidOperationException("The droid could not leave its room.");
                    graph.TryAdd(next.Name, new Dictionary<string, string>());
                    graph[room.Name][direction] = next.Name; graph[next.Name][Opposite(direction)] = room.Name;
                    if (!visited.Contains(next.Name)) { Explore(next); if (answer != null) return; }
                    var back = Command(Opposite(direction));
                    if (ReadRoom(back.Text).Name != room.Name) throw new InvalidOperationException("Adventure backtracking reached the wrong room.");
                }
            }
            Explore(start); if (answer != null) return answer;
            if (checkpoint == null || crossing == null) throw new InvalidOperationException("No pressure-sensitive checkpoint was found.");
            var distances = GraphAlgorithms.BreadthFirstDistances(checkpoint, name => graph[name].Values);
            string current = start.Name;
            while (current != checkpoint)
            {
                var edge = graph[current].First(p => distances[p.Value] == distances[current] - 1);
                var response = Command(edge.Key); current = ReadRoom(response.Text).Name;
                if (current != edge.Value) throw new InvalidOperationException("The checkpoint route reached the wrong room.");
            }
            foreach (string item in inventory)
                if (!Command("drop " + item).Text.Contains("You drop the " + item + ".")) throw new InvalidOperationException("Could not prepare an empty inventory at the checkpoint.");
            for (BigInteger subset = 0; subset < (BigInteger.One << inventory.Count); subset++)
            {
                var trial = terminal.Clone();
                for (int item = 0; item < inventory.Count; item++)
                    if ((subset & (BigInteger.One << item)) != 0)
                    {
                        var take = trial.Exchange("take " + inventory[item] + "\n");
                        if (!take.Text.Contains("You take the " + inventory[item] + ".")) throw new InvalidOperationException("Could not construct a trial inventory.");
                    }
                var result = trial.Exchange(crossing + "\n"); answer = AccessCode(result); if (answer != null) return answer;
                if (!result.Text.Contains("Alert!")) throw new InvalidOperationException("Unexpected pressure-floor response.");
            }
            throw new InvalidOperationException("No inventory combination passes the pressure-sensitive floor.");
        }
    }
}
