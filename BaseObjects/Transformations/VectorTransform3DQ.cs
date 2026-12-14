using BasicObjects.GeometricObjects;
using BaseObjects.Math;
using E = BasicObjects.Math;

namespace BaseObjects.Transformations
{
    public static class VectorTransform3DQ
    {
        public static IEnumerable<Vector3DQ> UnitCircularArcPlot(Vector3DQ start, Vector3DQ end, int steps)
        {
            var theta = Vector3DQ.Angle(start, end);
            var D = Quadruple.Sqrt(2 - 2 * Quadruple.Cos(theta));

            for (int i = 0; i <= steps; i++)
            {
                Quadruple alpha = (Quadruple)i / steps;
                Quadruple angle = theta * alpha;
                Quadruple beta = Quadruple.Sin(angle) / (D * Quadruple.Sin(Quadruple.π / 2 + theta / 2 - angle));

                yield return ((1 - beta) * start + beta * end).Direction;
            }
        }

        public static Vector3DQ[][] UnitSphericalPlot(Vector3DQ n0, Vector3DQ n1, Vector3DQ n2, int steps)
        {
            var triangle = BuildVectorTriangle(steps, n0, n1, n2);
            UnitCircularArcPlot(triangle.Select(r => r[0]).ToArray());
            UnitCircularArcPlot(triangle.Select(r => r[r.Length - 1]).ToArray());
            foreach (var row in triangle)
            {
                UnitCircularArcPlot(row);
            }

            return triangle.Select(r => r.Select(t => t.Vector.Direction).ToArray()).ToArray();
        }

        public static Vector3DQ[][] CurvedSurfacePlot(Vector3DQ n0, Vector3DQ n1, Vector3DQ n2, int steps)
        {
            var plot = UnitSphericalPlot(n0.Direction, n1.Direction, n2.Direction, steps);
            var isSpherical = Quadruple.AreEqual(n0.Magnitude, n1.Magnitude, n2.Magnitude);

            var output = new Vector3DQ[plot.Length][];

            for (int i = 0; i < plot.Length; i++)
            {
                var row = plot[i];
                var rowOutput = new Vector3DQ[row.Length];
                for (int j = 0; j < row.Length; j++)
                {
                    var col = row[j];

                    if (isSpherical) { rowOutput[j] = n0.Magnitude * col; continue; } //spherical triangle

                    E.LinearSystemsQ.Solve3x3(
                        n0.Direction.X, n1.Direction.X, n2.Direction.X,
                        n0.Direction.Y, n1.Direction.Y, n2.Direction.Y,
                        n0.Direction.Z, n1.Direction.Z, n2.Direction.Z,
                        col.X, col.Y, col.Z,
                        out Quadruple x, out Quadruple y, out Quadruple z);

                    rowOutput[j] = x * n0 + y * n1 + z * n2;
                }
                output[i] = rowOutput;
            }
            return output; //ellipsoid triangle
        }

        public static IEnumerable<Vector3DQ> PlanarArcPlot(Vector3DQ n0, Vector3DQ n1, int steps)
        {
            var plot = UnitCircularArcPlot(n0.Direction, n1.Direction, steps).ToArray();
            if (Quadruple.IsEqual(n0.Magnitude, n1.Magnitude)) { foreach (var p in plot) { yield return n0.Magnitude * p; } yield break; } //circular arc

            var cross = Vector3DQ.Cross(n0.Direction, n1.Direction);
            for (int i = 0; i < plot.Length; i++)
            {
                var row = plot[i];

                E.LinearSystemsQ.Solve3x3(
                    n0.Direction.X, n1.Direction.X, cross.Direction.X,
                    n0.Direction.Y, n1.Direction.Y, cross.Direction.Y,
                    n0.Direction.Z, n1.Direction.Z, cross.Direction.Z,
                    row.X, row.Y, row.Z,
                    out Quadruple x, out Quadruple y, out Quadruple z);

                yield return x * n0 + y * n1; //elliptical arc
            }
        }

        private static VectorContainerQ[][] BuildVectorTriangle(int n, Vector3DQ n0, Vector3DQ n1, Vector3DQ n2)
        {
            var triangle = new VectorContainerQ[n + 1][];

            for (int i = 0; i <= n; i++)
            {
                triangle[i] = new VectorContainerQ[n - i + 1];
                for (int j = 0; j < triangle[i].Length; j++) { triangle[i][j] = new VectorContainerQ(); }
            }

            triangle[0][0].Vector = n0.Direction;
            triangle[0][n].Vector = n1.Direction;
            triangle[n][0].Vector = n2.Direction;

            return triangle;
        }

        private class VectorContainerQ
        {
            public Vector3DQ Vector { get; set; }
        }

        private static void UnitCircularArcPlot(VectorContainerQ[] row)
        {
            var steps = row.Length;
            var start = row[0].Vector.Direction;
            var end = row[row.Length - 1].Vector.Direction;

            var theta = Vector3DQ.Angle(start, end);
            var D = Quadruple.Sqrt(2 - 2 * Quadruple.Cos(theta));

            for (int i = 1; i < steps - 1; i++)
            {
                Quadruple alpha = (Quadruple)i / (steps - 1);
                Quadruple angle = theta * alpha;
                Quadruple beta = Quadruple.Sin(angle) / (D * Quadruple.Sin(Quadruple.π / 2 + theta / 2 - angle));
                var interpolation = (1 - beta) * start + beta * end;

                row[i].Vector = interpolation.Direction;
            }
        }
    }
}
