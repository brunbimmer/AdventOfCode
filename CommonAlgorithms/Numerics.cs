using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public static class Numerics
    {
        public static System.Numerics.BigInteger Lcm(System.Numerics.BigInteger a, System.Numerics.BigInteger b) =>
            a.IsZero || b.IsZero ? System.Numerics.BigInteger.Zero :
            System.Numerics.BigInteger.Abs(a / System.Numerics.BigInteger.GreatestCommonDivisor(a, b) * b);

        public static long SumDivisors(long value)
        {
            if (value < 1) throw new ArgumentOutOfRangeException(nameof(value));
            long sum = 0;
            for (long divisor = 1; divisor <= value / divisor; divisor++)
            {
                if (value % divisor != 0) continue;
                sum = checked(sum + divisor);
                long partner = value / divisor;
                if (partner != divisor) sum = checked(sum + partner);
            }
            return sum;
        }
        /// <summary>
        /// Compute the Greatest Common Divisor of <paramref name="a"/> and <paramref name="b"/>
        /// </summary>
        /// <returns>The GCD of <paramref name="a"/> and <paramref name="b"/></returns>
        public static long Gcd(long a, long b)
        {
            while (a != 0 && b != 0)
            {
                if (a > b)
                {
                    a %= b;
                }
                else
                {
                    b %= a;
                }
            }

            return a | b;
        }

        /// <summary>
        /// Compute the Least Common Multiple of <paramref name="a"/> and <paramref name="b"/>
        /// </summary>
        /// <returns>The LCM of <paramref name="a"/> and <paramref name="b"/></returns>
        public static long Lcm(long a, long b)
        {
            return a * b / Gcd(a, b);
        }

        /// <summary>
        /// Compute the Least Common Multiple of the provided <paramref name="numbers"/>
        /// </summary>
        /// <returns>The LCM of <paramref name="numbers"/></returns>
        public static long Lcm(ICollection<long> numbers)
        {
            return numbers.Skip(1).Aggregate(seed: numbers.First(), func: Lcm);
        }
    }
}
