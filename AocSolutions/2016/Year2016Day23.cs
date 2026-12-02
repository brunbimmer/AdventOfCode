using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using AdventFileIO;
using Common;

namespace AdventOfCode
{
    [AdventOfCode(Year = 2016, Day = 23)]
    public class Year2016Day23 : IAdventOfCode
    {
        private readonly int _Year;
        private readonly int _Day;
        private readonly string _OverrideFile;

        public Stopwatch _SW { get; set; } = new Stopwatch();

        public Year2016Day23()
        {
            AdventOfCodeAttribute attribute = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(
                GetType(), typeof(AdventOfCodeAttribute));

            _Year = attribute.Year;
            _Day = attribute.Day;
            _OverrideFile = attribute.OverrideTestFile;
        }

        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);
            string file = FileIOHelper.getInstance().InitFileInput(_Year, _Day, _OverrideFile ?? path);
            string[] instructions = FileIOHelper.getInstance().ReadDataAsLines(file);

            _SW.Restart();
            int part1 = RunProgram(instructions, 7, output.WriteDiagnostic);
            _SW.Stop();
            output.WritePart(1, part1, trackTime ? _SW.Elapsed : null, "Safe Code with 7 Eggs");

            _SW.Restart();
            int part2 = RunProgram(instructions, 12, output.WriteDiagnostic);
            _SW.Stop();
            output.WritePart(2, part2, trackTime ? _SW.Elapsed : null, "Safe Code with 12 Eggs");
        }

        private static int RunProgram(string[] instructions, int eggs, Action<string> writeDiagnostic)
        {
            var registers = new Dictionary<string, int>
            {
                ["a"] = eggs,
                ["b"] = 0,
                ["c"] = 0,
                ["d"] = 0
            };

            // tgl changes the program, so each run needs its own copy.
            BunnyAssemblyParser.ParseInstructions(registers, instructions.ToList(), writeDiagnostic);
            return registers["a"];
        }
    }
}
