using BaseObjects.Transformations.Interfaces;

namespace BasicObjects.GeometricObjects
{
    public class SurfaceLineSegmentQ : IShape3DQ<SurfaceLineSegmentQ>
    {
        public SurfaceLineSegmentQ(Ray3DQ a, Ray3DQ b)
        {
            A = a;
            B = b;
            Segment = new LineSegment3DQ(a.Point, b.Point);
        }

        public Ray3DQ A { get; }
        public Ray3DQ B { get; }
        public IEnumerable<Ray3DQ> Rays
        {
            get
            {
                yield return A;
                yield return B;
            }
        }
        public LineSegment3DQ Segment { get; }

        private Ray3DQ _center = null;
        public Ray3DQ Center
        {
            get
            {
                if (_center is null)
                {
                    Point3DQ point = new Point3DQ((A.Point.X + B.Point.X) * 0.5, (A.Point.Y + B.Point.Y) * 0.5, (A.Point.Z + B.Point.Z) * 0.5);
                    Vector3DQ normal = (A.Normal + B.Normal).Direction;
                    _center = new Ray3DQ(point, normal);
                }
                return _center;
            }
        }

        public Point3DQ[] CardinalPoints { get { return [A.Point, B.Point]; } }
        public Vector3DQ[] CardinalVectors { get { return [A.Normal, B.Normal]; } }
        public SurfaceLineSegmentQ Constructor(Point3DQ[] cardinalPoints, Vector3DQ[] cardinalVectors)
        {
            return new SurfaceLineSegmentQ(new Ray3DQ(cardinalPoints[0], cardinalVectors[0]), new Ray3DQ(cardinalPoints[1], cardinalVectors[1]));
        }

        public bool RayIsAtAnEndpoint(Ray3DQ p)
        {
            return A == p || B == p;
        }
        public Ray3DQ OppositeRay(Ray3DQ p)
        {
            if (B != p) { return B; }
            if (A != p) { return A; }
            return null;
        }

        public SurfaceLineSegmentQ Orient(Point3DQ center)
        {
            if (A.Point == center) { return this; }
            if (B.Point == center) { return new SurfaceLineSegmentQ(B, A); }
            throw new InvalidOperationException($"Center didn't match either line segment endpoint.");
        }

        public Ray3DQ RayFromProjectedPoint(Point3DQ point)
        {
            if (A.Point == point) { return A; }
            if (B.Point == point) { return B; }

            var projection = Segment.LineExtension.Projection(point);
            if (projection is null) { return null; }

            var α = Point3DQ.Distance(A.Point, projection) / Segment.Length;
            var normal = α * B.Normal + (1 - α) * A.Normal;
            return new Ray3DQ(point, normal);
        }

        public void InvertNormals()
        {
            A.InvertNormal();
            B.InvertNormal();
        }


        public override bool Equals(object? obj)
        {
            if (obj == null || obj is not SurfaceLineSegmentQ) { return false; }
            SurfaceLineSegmentQ compare = (SurfaceLineSegmentQ)obj;
            return (compare.A.Equals(A) || compare.A.Equals(B)) && (compare.B.Equals(A) || compare.B.Equals(B));
        }

        public override int GetHashCode()
        {
            return 0;
        }

        public static bool operator ==(SurfaceLineSegmentQ a, SurfaceLineSegmentQ b)
        {
            return a.Equals(b);
        }
        public static bool operator !=(SurfaceLineSegmentQ a, SurfaceLineSegmentQ b)
        {
            return !a.Equals(b);
        }

        public static Ray3DQ LinkingPoint(SurfaceLineSegmentQ a, SurfaceLineSegmentQ b)
        {
            if (a.A.Point == b.A.Point || a.A.Point == b.B.Point) { return a.A; }
            if (a.B.Point == b.A.Point || a.B.Point == b.B.Point) { return a.B; }
            return null;
        }
    }
}
