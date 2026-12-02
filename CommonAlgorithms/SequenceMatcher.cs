using System;
using System.Collections.Generic;
using System.Linq;

namespace CommonAlgorithms
{
    public sealed class SequenceMatcher<T>
    {
        private readonly T[] pattern;
        private readonly int[] fallback;
        private readonly IEqualityComparer<T> comparer;
        private int matched;
        public long ProcessedCount { get; private set; }

        public SequenceMatcher(IEnumerable<T> pattern, IEqualityComparer<T> comparer = null)
        {
            this.pattern = pattern.ToArray();
            if (this.pattern.Length == 0) throw new ArgumentException("The pattern must contain at least one item.");
            this.comparer = comparer ?? EqualityComparer<T>.Default;
            fallback = new int[this.pattern.Length];
            for (int index = 1, prefix = 0; index < this.pattern.Length; index++)
            {
                while (prefix > 0 && !this.comparer.Equals(this.pattern[index], this.pattern[prefix])) prefix = fallback[prefix - 1];
                if (this.comparer.Equals(this.pattern[index], this.pattern[prefix])) prefix++;
                fallback[index] = prefix;
            }
        }

        public bool Push(T value)
        {
            ProcessedCount++;
            while (matched > 0 && !comparer.Equals(value, pattern[matched])) matched = fallback[matched - 1];
            if (comparer.Equals(value, pattern[matched])) matched++;
            if (matched != pattern.Length) return false;
            matched = fallback[matched - 1];
            return true;
        }
    }
}
