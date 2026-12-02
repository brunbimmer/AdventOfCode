using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using AdventFileIO;
using Common;
using CommonAlgorithms;

namespace AdventOfCode
{
    [AdventOfCode(Year = 2016, Day = 8)]
    public class Year2016Day08 : IAdventOfCode
    {
        private int _Year;
        private int _Day;
        private string _OverrideFile;

        public Stopwatch _SW { get; set; }

        char[,] map = new char[6, 50];

        public Year2016Day08()
        {
            //Get Attributes
            AdventOfCodeAttribute ca = (AdventOfCodeAttribute)Attribute.GetCustomAttribute(GetType(), typeof(AdventOfCodeAttribute));

            _Year = ca.Year;
            _Day = ca.Day;
            _OverrideFile = ca.OverrideTestFile;

            _SW = new Stopwatch();
        }

        public void GetSolution(string path, bool trackTime = false, IPuzzleOutput output = null)
        {
            output ??= new ConsolePuzzleOutput(trackTime);

            //Build BasePath and retrieve input. 



            // Initialize the map with empty entries
            for (int i = 0; i < 6; i++)
                for (int j = 0; j < 50; j++)
                    map[i, j] = ' ';

            string file = FileIOHelper.getInstance().InitFileInput(_Year, _Day, _OverrideFile ?? path);

            string[] instructions = FileIOHelper.getInstance().ReadDataAsLines(file);

            _SW.Restart();

            ParseDisplayInstructions(instructions);

            int  count = map.Cast<char>().Count(c => c == '#');

            _SW.Stop();

            output.WritePart(1, count, trackTime ? _SW.Elapsed : null, "Number of pixels that are lit");

            _SW.Restart();

            var display = new StringBuilder();
            for (int a = 0; a < map.GetLength(0); a++)
            {
                for (int b = 0; b < map.GetLength(1); b++)
                {
                    display.Append(map[a, b]);
                }
                display.AppendLine();
            }
            string image = display.ToString();
            string[] rows = Enumerable.Range(0, map.GetLength(0)).Select(row =>
                new string(Enumerable.Range(0, map.GetLength(1)).Select(column => map[row, column]).ToArray())).ToArray();
            bool decoded = PixelFont.AdventOfCode.TryDecode(rows, out string code);
            _SW.Stop();

            output.WritePart(2, decoded ? code : image, trackTime ? _SW.Elapsed : null, decoded ? "Display Code" : "Display Pixel Grid");
            if (decoded) output.WriteDiagnostic(image);

            //Console.WriteLine("Part 2: {0}, Execution Time: {1}", result2, StopwatchUtil.getInstance().GetTimestamp(_SW));


        }

        private void ParseDisplayInstructions(string[] instructions)
        {
            foreach (string instruction in instructions)
            {
                if (instruction.Contains("rect"))
                {
                    Rectangle(instruction);
                }
                else if (instruction.Contains("rotate row"))
                {
                    RotateRow(instruction);
                }
                else if (instruction.Contains("rotate column"))
                {
                    RotateColumn(instruction);
                }
            }
        }

        private void Rectangle(string instruction)
        {
            string grid = instruction.Replace("rect ", "");

            var values = grid.Split("x").Select(int.Parse).ToArray();

            for (int a = 0; a < values[0]; a++)
                for (int b = 0; b < values[1]; b++)
                    map[b, a] = '#';
        }

        private void RotateRow(string instruction)
        {
            string rotate = instruction.Replace("rotate row y=", "");

            var values = rotate.Split(" by ");
            var row = int.Parse(values[0]);
            var shift = int.Parse(values[1]);

            int rowLength = map.GetLength(1);       //get length of the row

            var hashLocations = Enumerable.Range(0, rowLength)
                                                        .Where(colIndex => map[row, colIndex] == '#')
                                                        .Select(colIndex => new Tuple<int, int>(row, colIndex))
                                                        .ToList();

            //clear row 
            for (int col = 0; col < rowLength; col++)
            {
                map[row, col] = ' ';
            }

            foreach (var hashLocation in hashLocations)
            {
                int newPos = (hashLocation.Item2 + shift) % rowLength;
                map[row, newPos] = '#';
            }
        }

        private void RotateColumn(string instruction)
        {
            string rotate = instruction.Replace("rotate column x=", "");

            var values = rotate.Split(" by ");
            var column = int.Parse(values[0]);
            var shift = int.Parse(values[1]);

            int columnHeight = map.GetLength(0);       //get height of column

            var hashLocations = Enumerable.Range(0, columnHeight)
                .Where(rowIndex => map[rowIndex, column] == '#')
                .Select(rowIndex => new Tuple<int, int>(rowIndex, column))
                .ToList();


            //clear column 
            for (int row = 0; row < columnHeight; row++)
            {
                map[row, column] = ' ';
            }

            foreach (var hashLocation in hashLocations)
            {
                int newPos = (hashLocation.Item1 + shift) % columnHeight;
                map[newPos, column] = '#';
            }
        }
    }
}
