using System;

namespace CommonAlgorithms
{
    public sealed class SummedAreaTable
    {
        private readonly long[,] sums;
        public int Rows { get; }
        public int Columns { get; }

        public SummedAreaTable(long[,] values)
        {
            Rows = values.GetLength(0);
            Columns = values.GetLength(1);
            sums = new long[Rows + 1, Columns + 1];
            for (int row = 0; row < Rows; row++)
                for (int col = 0; col < Columns; col++)
                    sums[row + 1, col + 1] = checked(values[row, col] + sums[row, col + 1] + sums[row + 1, col] - sums[row, col]);
        }

        public long Sum(int row, int column, int height, int width)
        {
            if (row < 0 || column < 0 || height < 0 || width < 0 || row > Rows - height || column > Columns - width)
                throw new ArgumentOutOfRangeException(nameof(row), "The rectangle must fit within the table.");
            return sums[row + height, column + width] - sums[row, column + width]
                - sums[row + height, column] + sums[row, column];
        }
    }
}
