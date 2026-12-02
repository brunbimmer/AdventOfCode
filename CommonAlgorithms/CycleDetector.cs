using System;
using System.Collections.Generic;

namespace CommonAlgorithms
{
    public sealed class CycleDetector<T> where T : notnull
    {
        private readonly Dictionary<T, (long Step, long Value)> seen;

        public CycleDetector(IEqualityComparer<T> comparer = null)
        {
            seen = new Dictionary<T, (long, long)>(comparer);
        }

        public bool TryFindCycle(T state, long step, long value, out long period, out long drift)
        {
            if (seen.TryGetValue(state, out var previous))
            {
                period = checked(step - previous.Step);
                drift = checked(value - previous.Value);
                if (period <= 0) throw new ArgumentException("Cycle observations must advance in time.");
                return true;
            }
            seen.Add(state, (step, value));
            period = 0;
            drift = 0;
            return false;
        }
    }
}
