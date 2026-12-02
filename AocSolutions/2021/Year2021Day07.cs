using System;
using System.Diagnostics;
using System.Linq;
using AdventFileIO;

namespace AdventOfCode
{
    [AdventOfCode(Year = 2021, Day = 7)]
    public class Year2021Day7 : IAdventOfCode
    {
        private int _Year;
        private int _Day;
        private string _OverrideFile;

        public Stopwatch _SW { get; set; }

        public Year2021Day7()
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
 

            string file = FileIOHelper.getInstance().InitFileInput(_Year, _Day, _OverrideFile ?? path);

            string input = FileIOHelper.getInstance().ReadDataAsString(file);

            int[] crabPositions = Array.ConvertAll(input.Split(','), s => int.Parse(s));

            _SW.Restart();
            Array.Sort(crabPositions);
            int median = crabPositions[crabPositions.Length / 2];
            long linearCost = GetFuelCost(median, crabPositions, linear: true);
            _SW.Stop();

            output.WritePart(1, linearCost, trackTime ? _SW.Elapsed : null, "Minimum Linear Fuel Cost");
            output.WriteDiagnostic($"Fuel cost at median position {median}: {linearCost}");

            _SW.Restart();
            long total = crabPositions.Sum(position => (long)position);
            int mean = (int)Math.DivRem(total, crabPositions.Length, out long remainder);
            int floor = mean - (remainder < 0 ? 1 : 0);
            int ceiling = mean + (remainder > 0 ? 1 : 0);
            long floorCost = GetFuelCost(floor, crabPositions, linear: false);
            long ceilingCost = GetFuelCost(ceiling, crabPositions, linear: false);
            _SW.Stop();

            output.WritePart(2, Math.Min(floorCost, ceilingCost), trackTime ? _SW.Elapsed : null, "Minimum Increasing Fuel Cost");
            output.WriteDiagnostic($"Increasing fuel cost at floor of the mean ({floor}): {floorCost}");
            output.WriteDiagnostic($"Increasing fuel cost at ceiling of the mean ({ceiling}): {ceilingCost}");
        }

        private static long GetFuelCost(int position, int[] crabs, bool linear)
        {
            long fuelCost = 0;
            foreach (int crab in crabs)
            {
                long distance = Math.Abs((long)crab - position);
                if (linear)
                    fuelCost += distance;
                else
                    fuelCost += distance % 2 == 0 ? (distance / 2) * (distance + 1) : distance * ((distance + 1) / 2);
            }

            return fuelCost;
        }
    }
}
