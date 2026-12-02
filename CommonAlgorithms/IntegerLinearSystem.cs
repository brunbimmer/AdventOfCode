using System;
using System.Numerics;

namespace CommonAlgorithms
{
    public static class IntegerLinearSystem
    {
        /// <summary>Minimum-cost nonnegative integer combination of two nonnegative 2D vectors.</summary>
        public static (BigInteger A, BigInteger B)? MinimumCostCombination(BigInteger ax, BigInteger ay,
            BigInteger bx, BigInteger by, BigInteger px, BigInteger py, BigInteger costA, BigInteger costB, BigInteger? limit = null)
        {
            if (ax < 0 || ay < 0 || bx < 0 || by < 0 || px < 0 || py < 0 || costA < 0 || costB < 0 || limit < 0)
                throw new ArgumentOutOfRangeException("Coordinates, costs and bounds must be nonnegative.");
            bool Valid(BigInteger a, BigInteger b) => a >= 0 && b >= 0 && (!limit.HasValue || a <= limit.Value && b <= limit.Value);
            BigInteger determinant = ax * by - ay * bx;
            if (determinant != 0)
            {
                BigInteger a = BigInteger.DivRem(px * by - py * bx, determinant, out var remainderA);
                BigInteger b = BigInteger.DivRem(ax * py - ay * px, determinant, out var remainderB);
                return remainderA == 0 && remainderB == 0 && Valid(a, b) ? (a, b) : null;
            }
            if (ax * py != ay * px || bx * py != by * px) return null;
            BigInteger u = ax != 0 || bx != 0 ? ax : ay, v = ax != 0 || bx != 0 ? bx : by;
            BigInteger target = ax != 0 || bx != 0 ? px : py;
            if (u == 0 && v == 0) return px == 0 && py == 0 ? (BigInteger.Zero, BigInteger.Zero) : null;
            if (u == 0) return target % v == 0 && Valid(0, target / v) ? (BigInteger.Zero, target / v) : null;
            if (v == 0) return target % u == 0 && Valid(target / u, 0) ? (target / u, BigInteger.Zero) : null;
            BigInteger r = u, nextR = v, s = 1, nextS = 0, t = 0, nextT = 1;
            while (nextR != 0)
            {
                BigInteger q = r / nextR;
                (r, nextR) = (nextR, r - q * nextR); (s, nextS) = (nextS, s - q * nextS); (t, nextT) = (nextT, t - q * nextT);
            }
            if (target % r != 0) return null;
            BigInteger baseA = s * (target / r), baseB = t * (target / r), stepA = v / r, stepB = u / r;
            BigInteger lower = -FloorDivide(baseA, stepA), upper = FloorDivide(baseB, stepB);
            if (limit.HasValue)
            {
                lower = BigInteger.Max(lower, -FloorDivide(limit.Value - baseB, stepB));
                upper = BigInteger.Min(upper, FloorDivide(limit.Value - baseA, stepA));
            }
            if (lower > upper) return null;
            BigInteger k = costA * stepA - costB * stepB >= 0 ? lower : upper;
            return (baseA + k * stepA, baseB - k * stepB);
        }
        private static BigInteger FloorDivide(BigInteger value, BigInteger divisor)
        {
            BigInteger quotient = BigInteger.DivRem(value, divisor, out var remainder);
            return remainder < 0 ? quotient - 1 : quotient;
        }
    }
}
