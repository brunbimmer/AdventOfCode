using System.Collections.Generic;
using System.Linq;
using Common;

namespace CommonAlgorithms
{
    /// <summary>Boundary measurements of a region of unit squares, including holes.</summary>
    public static class LatticeRegion
    {
        public static long Perimeter(IReadOnlySet<Coordinate2D> cells) => cells.Sum(p => (long)p.Neighbours().Count(n => !cells.Contains(n)));
        public static long Sides(IReadOnlySet<Coordinate2D> cells)
        {
            long corners = 0;
            foreach (var p in cells)
                foreach (int dx in new[] { -1, 1 })
                    foreach (int dy in new[] { -1, 1 })
                    {
                        bool horizontal = cells.Contains(new Coordinate2D(p.X + dx, p.Y));
                        bool vertical = cells.Contains(new Coordinate2D(p.X, p.Y + dy));
                        if (!horizontal && !vertical || horizontal && vertical && !cells.Contains(new Coordinate2D(p.X + dx, p.Y + dy))) corners++;
                    }
            return corners;
        }
    }
}
