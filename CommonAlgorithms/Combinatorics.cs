using System;
using System.Collections.Generic;
using System.Linq;

namespace CommonAlgorithms
{
    public static class Combinatorics
    {
        public static IEnumerable<T[]> Permutations<T>(IEnumerable<T> source)
        {
            T[] values = source.ToArray();
            IEnumerable<T[]> Visit(int index)
            {
                if (index == values.Length) { yield return (T[])values.Clone(); yield break; }
                for (int next = index; next < values.Length; next++)
                {
                    (values[index], values[next]) = (values[next], values[index]);
                    foreach (T[] result in Visit(index + 1)) yield return result;
                    (values[index], values[next]) = (values[next], values[index]);
                }
            }
            foreach (T[] result in Visit(0)) yield return result;
        }
    }
}
