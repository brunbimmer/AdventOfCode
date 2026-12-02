using System;
using System.Collections.Generic;
using Common;

namespace CommonAlgorithms
{
    public readonly record struct Box3D(long MinX, long MinY, long MinZ, long MaxX, long MaxY, long MaxZ)
    {
        public bool IsPoint => MinX == MaxX && MinY == MaxY && MinZ == MaxZ;
        public long LongestSide => Math.Max(MaxX - MinX + 1, Math.Max(MaxY - MinY + 1, MaxZ - MinZ + 1));

        public long DistanceTo(Coordinate3DLong point)
        {
            return checked(Math.Abs(point.X - Math.Clamp(point.X, MinX, MaxX))
                + Math.Abs(point.Y - Math.Clamp(point.Y, MinY, MaxY))
                + Math.Abs(point.Z - Math.Clamp(point.Z, MinZ, MaxZ)));
        }

        public IEnumerable<Box3D> Split()
        {
            if (IsPoint) yield break;
            static (long Min, long Max)[] Halves(long min, long max)
            {
                if (min == max) return new[] { (min, max) };
                long middle = min + (max - min) / 2;
                return new[] { (min, middle), (middle + 1, max) };
            }
            foreach (var x in Halves(MinX, MaxX))
                foreach (var y in Halves(MinY, MaxY))
                    foreach (var z in Halves(MinZ, MaxZ))
                        yield return new Box3D(x.Min, y.Min, z.Min, x.Max, y.Max, z.Max);
        }
    }
}
