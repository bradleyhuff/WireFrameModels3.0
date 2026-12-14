
using BaseObjects.Transformations.Interfaces;

namespace BasicObjects.GeometricObjects
{
    public class SurfaceTriangleQ : IShape3DQ<SurfaceTriangleQ>
    {
        public SurfaceTriangleQ(Ray3DQ a, Ray3DQ b, Ray3DQ c)
        {
            A = a;
            B = b;
            C = c;
            Triangle = new Triangle3DQ(a.Point, b.Point, c.Point);
        }

        public Ray3DQ A { get; }
        public Ray3DQ B { get; }
        public Ray3DQ C { get; }

        public IEnumerable<Ray3DQ> Verticies { get
            {
                yield return A;
                yield return B;
                yield return C;
            }
        }

        public Triangle3DQ Triangle { get; }

        public Ray3DQ RayFromProjectedPoint(Point3DQ point)
        {
            var projection = Triangle.Plane.Projection(point);

            var c = Triangle.GetBarycentricCoordinate(projection);

            return new Ray3DQ(point, (c.λ1 * A.Normal + c.λ2 * B.Normal + c.λ3 * C.Normal).Direction);
        }

        public Point3DQ[] CardinalPoints { get { return [A.Point, B.Point, C.Point]; } }
        public Vector3DQ[] CardinalVectors { get { return [A.Normal, B.Normal, C.Normal]; } }
        public SurfaceTriangleQ Constructor(Point3DQ[] cardinalPoints, Vector3DQ[] cardinalVectors)
        {
            return new SurfaceTriangleQ(new Ray3DQ(cardinalPoints[0], cardinalVectors[0]), new Ray3DQ(cardinalPoints[1], cardinalVectors[1]), new Ray3DQ(cardinalPoints[2], cardinalVectors[2]));
        }

        public override string ToString()
        {
            return $"Lengths {Triangle.LengthAB.ToString("0.000000")}, {Triangle.LengthBC.ToString("0.000000")}, {Triangle.LengthCA.ToString("0.000000")}  A: {A} B: {B} C: {C}";
        }
    }
}
