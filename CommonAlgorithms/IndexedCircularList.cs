using System;

namespace CommonAlgorithms
{
    public sealed class IndexedCircularList
    {
        private readonly int[] next;
        private readonly int[] previous;
        private readonly bool[] present;

        public IndexedCircularList(int capacity, int initialValue = 0)
        {
            if (capacity <= 0 || initialValue < 0 || initialValue >= capacity) throw new ArgumentOutOfRangeException(nameof(capacity));
            next = new int[capacity];
            previous = new int[capacity];
            present = new bool[capacity];
            next[initialValue] = previous[initialValue] = initialValue;
            present[initialValue] = true;
        }

        private void ValidatePresent(int value)
        {
            if (value < 0 || value >= present.Length || !present[value]) throw new ArgumentOutOfRangeException(nameof(value));
        }

        public int Next(int value) { ValidatePresent(value); return next[value]; }
        public int Previous(int value) { ValidatePresent(value); return previous[value]; }

        public void InsertAfter(int existing, int value)
        {
            ValidatePresent(existing);
            if (value < 0 || value >= present.Length || present[value]) throw new ArgumentOutOfRangeException(nameof(value));
            next[value] = next[existing];
            previous[value] = existing;
            previous[next[existing]] = value;
            next[existing] = value;
            present[value] = true;
        }

        public int Remove(int value)
        {
            ValidatePresent(value);
            if (next[value] == value) throw new InvalidOperationException("The last item cannot be removed from the circle.");
            int successor = next[value];
            next[previous[value]] = successor;
            previous[successor] = previous[value];
            present[value] = false;
            return successor;
        }
    }
}
