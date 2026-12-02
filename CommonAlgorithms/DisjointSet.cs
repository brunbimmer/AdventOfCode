using System;

namespace CommonAlgorithms
{
    public sealed class DisjointSet
    {
        private readonly int[] parents;
        private readonly int[] sizes;
        public int ComponentCount { get; private set; }

        public DisjointSet(int count)
        {
            if (count < 0) throw new ArgumentOutOfRangeException(nameof(count));
            parents = new int[count];
            sizes = new int[count];
            ComponentCount = count;
            for (int index = 0; index < count; index++) { parents[index] = index; sizes[index] = 1; }
        }

        public int Find(int item)
        {
            if (item < 0 || item >= parents.Length) throw new ArgumentOutOfRangeException(nameof(item));
            while (parents[item] != item)
            {
                parents[item] = parents[parents[item]];
                item = parents[item];
            }
            return item;
        }

        public bool Union(int first, int second)
        {
            int left = Find(first);
            int right = Find(second);
            if (left == right) return false;
            if (sizes[left] < sizes[right]) (left, right) = (right, left);
            parents[right] = left;
            sizes[left] += sizes[right];
            ComponentCount--;
            return true;
        }
    }
}
