using BasicObjects.GeometricObjects;
using Double = BasicObjects.Math.Double;
using BaseObjects.Math;  

namespace Operations.Regions
{
    internal static class ManifoldQ
    {
        internal static Region GetRegion(Point3DQ point, Point3DQ[] intersections)
        {
            var directions = intersections.Select(i => (i - point).Direction);
            int countSameSide = 0;
            int countOppositeSide = 0;

            if (intersections.Any(p => p is not null && p == point)) { return Region.OnBoundary; }
            if (intersections.Any(p => p is null)) { return Region.Indeterminant; }

            if (directions.Any())
            {
                var firstDirection = directions.First();
                foreach (var direction in directions)
                {
                    if (!Quadruple.IsEqual(direction.Magnitude, 1))
                    {
                        return Region.Indeterminant;
                    }
                    var parity = Quadruple.Sign(Vector3DQ.Dot(firstDirection, direction));
                    if (parity == 0) { return Region.Indeterminant; }
                    var sameSide = parity > 0;
                    if (sameSide) { countSameSide++; } else { countOppositeSide++; }
                }
            }

            if (countSameSide % 2 == 0 && countOppositeSide % 2 == 0) { return Region.Exterior; }
            if (countSameSide % 2 == 1 && countOppositeSide % 2 == 1) { return Region.Interior; }
            return Region.Indeterminant;
        }
    }
}
