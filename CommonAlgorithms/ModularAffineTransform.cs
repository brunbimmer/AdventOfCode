using System;
using System.Numerics;

namespace CommonAlgorithms
{
    /// <summary>The map x -> A*x+B modulo M, supporting composition, inversion and repeated application.</summary>
    public readonly record struct ModularAffineTransform
    {
        public BigInteger A { get; }
        public BigInteger B { get; }
        public BigInteger Modulus { get; }
        public ModularAffineTransform(BigInteger a, BigInteger b, BigInteger modulus)
        {
            if (modulus < 2) throw new ArgumentOutOfRangeException(nameof(modulus));
            Modulus = modulus; A = Normalize(a, modulus); B = Normalize(b, modulus);
        }
        private static BigInteger Normalize(BigInteger value, BigInteger modulus) => (value % modulus + modulus) % modulus;
        public BigInteger Apply(BigInteger value) => Normalize(A * value + B, Modulus);
        public ModularAffineTransform Then(ModularAffineTransform next)
        {
            if (Modulus != next.Modulus) throw new ArgumentException("The moduli must agree.");
            return new(next.A * A, next.A * B + next.B, Modulus);
        }
        public ModularAffineTransform Repeat(BigInteger count)
        {
            if (count < 0) return Inverse().Repeat(-count);
            var result = new ModularAffineTransform(1, 0, Modulus); var power = this;
            while (count > 0) { if (!count.IsEven) result = result.Then(power); power = power.Then(power); count >>= 1; }
            return result;
        }
        public ModularAffineTransform Inverse()
        {
            BigInteger remainder = Modulus, nextRemainder = A, coefficient = 0, nextCoefficient = 1;
            while (nextRemainder != 0)
            {
                BigInteger quotient = remainder / nextRemainder;
                (remainder, nextRemainder) = (nextRemainder, remainder - quotient * nextRemainder);
                (coefficient, nextCoefficient) = (nextCoefficient, coefficient - quotient * nextCoefficient);
            }
            if (remainder != 1) throw new InvalidOperationException("The affine multiplier is not invertible modulo this modulus.");
            return new(coefficient, -coefficient * B, Modulus);
        }
    }
}
