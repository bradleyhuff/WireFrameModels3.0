using BaseObjects.Transformations.Interfaces;
using System.Numerics;
using E = BasicObjects.Math;
using SMath = System.Math;
using BaseObjects.Math;

namespace BasicObjects.GeometricObjects
{
    public class PlaneQ : IShape3DQ<PlaneQ>
    {
        public PlaneQ(Point3DQ P, Point3DQ Q, Point3DQ R) : this(P, Q - P, R - P) { }

        public PlaneQ(Point3DQ P, Vector3DQ PQ, Vector3DQ PR) : this(P, Vector3DQ.Cross(PQ.Direction, PR.Direction)) { }

        public PlaneQ(Ray3DQ ray) : this(ray.Point, ray.Normal) { }

        public PlaneQ(Point3DQ P, Vector3DQ normal)
        {
            A = normal.X;
            B = normal.Y;
            C = normal.Z;
            D = Quadruple.RoundToZero(A * P.X + B * P.Y + C * P.Z);
            Center = P;
        }

        public Quadruple A { get; }
        public Quadruple B { get; }
        public Quadruple C { get; }
        public Quadruple D { get; }

        public Point3DQ Center { get; }

        private Vector3DQ _normal = null;

        public Vector3DQ Normal
        {
            get
            {
                if (_normal is null)
                {
                    _normal = new Vector3DQ(A, B, C).Direction;
                }
                return _normal;
            }
        }

        public Quadruple AngleFromSurface(Vector3DQ vector)
        {
            return Quadruple.Abs(Quadruple.π * 0.5 - Vector3DQ.Angle(Normal, vector.Direction));
        }

        public Quadruple AngleFromSurface(Line3DQ line)
        {
            return AngleFromSurface(line.Vector);
        }

        public Quadruple AngleFromSurface(LineSegment3DQ segment)
        {
            return AngleFromSurface(segment.Vector);
        }

        public Point3DQ[] CardinalPoints { get { return [Center]; } }
        public Vector3DQ[] CardinalVectors { get { return [Normal]; } }
        public PlaneQ Constructor(Point3DQ[] cardinalPoints, Vector3DQ[] cardinalVectors)
        {
            return new PlaneQ(cardinalPoints[0], cardinalVectors[0]);
        }

        public Point3DQ Projection(Point3DQ point)
        {
            Quadruple α = (D - A * point.X - B * point.Y - C * point.Z) / (A * A + B * B + C * C);
            return new Point3DQ(point.X + α * A, point.Y + α * B, point.Z + α * C);
        }

        public Quadruple Distance(Point3DQ point)
        {
            Quadruple length = A * A + B * B + C * C;
            Quadruple α = (D - A * point.X - B * point.Y - C * point.Z) / length;
            return Quadruple.Abs(α) * Quadruple.Sqrt(length);
        }

        public bool PointIsFrontOfPlane(Point3DQ point)
        {
            var projection = Projection(point);
            var vector = point - projection;
            if (vector.Magnitude == 0 && point == projection) { return false; }
            return Vector3DQ.Dot(Normal, vector.Direction) > 0;
        }

        public Quadruple FrontageDistance(Point3DQ point)
        {
            var projection = Projection(point);
            if (point == projection) { return 0; }
            var vector = point - projection;
            
            return Distance(point) * Quadruple.Sign(Vector3DQ.Dot(Normal, vector.Direction));
        }

        public bool PointIsOnPlane(Point3DQ point, double error = Quadruple.ProximityError)
        {
            return Distance(point) < error;
        }

        public bool AllPointsOnPlane(double error = Quadruple.ProximityError, params Point3DQ[] points)
        {
            foreach(var point in points)
            {
                if (!PointIsOnPlane(point,error)) { return false; }
            }
            return true;
        }

        public bool LineIsOnPlane(Line3DQ line)
        {
            if (Quadruple.Abs(Vector3DQ.Dot(Normal.Direction, line.Vector.Direction)) > Quadruple.RadianDifferenceError) { return false; }
            var intercept = line.Xintercept is not null ? line.Xintercept : (line.Yintercept is not null ? line.Yintercept : line.Zintercept);
            return PointIsOnPlane(intercept);
        }

        public Line3DQ GetPerpendicular(Ray3DQ ray)
        {
            if (!LineIsOnPlane(ray.Line)) { return null; }
            return new Line3DQ(ray.Point ,Vector3DQ.Cross(ray.Normal.Direction, Normal.Direction));
        }

        public bool LineIsParallel(Line3DQ line)
        {
            return Quadruple.Abs(Vector3DQ.Dot(Normal.Direction, line.Vector.Direction)) < Quadruple.RadianDifferenceError;
        }

        public Point3DQ Intersection(Line3DQ line)
        {
            Point3DQ Q = line.Start;
            Vector3DQ V = line.Vector;
            Quadruple α = (D - A * Q.X - B * Q.Y - C * Q.Z) / (A * V.X + B * V.Y + C * V.Z);
            return new Point3DQ(Q.X + α * V.X, Q.Y + α * V.Y, Q.Z + α * V.Z);
        }

        public LineSegment3DQ Intersection(Triangle3DQ triangle)
        {
            var pointAB = Intersection(triangle.EdgeAB);
            var pointBC = Intersection(triangle.EdgeBC);
            var pointCA = Intersection(triangle.EdgeCA);

            if (pointAB is not null && pointBC is not null && pointCA is null) { return ReturnLineSegment(new LineSegment3DQ(pointAB, pointBC)); }
            if (pointBC is not null && pointCA is not null && pointAB is null) { return ReturnLineSegment(new LineSegment3DQ(pointBC, pointCA)); }
            if (pointCA is not null && pointAB is not null && pointBC is null) { return ReturnLineSegment(new LineSegment3DQ(pointCA, pointAB)); }

            if (pointAB is not null && pointBC is not null && pointCA is not null)
            {
                if (pointAB == pointBC && pointAB != pointCA) { return ReturnLineSegment(new LineSegment3DQ(pointAB, pointCA)); }
                if (pointBC == pointCA && pointBC != pointAB) { return ReturnLineSegment(new LineSegment3DQ(pointBC, pointAB)); }
                if (pointCA == pointAB && pointCA != pointBC) { return ReturnLineSegment(new LineSegment3DQ(pointCA, pointBC)); }
                if (pointAB == pointBC && pointAB == pointCA) { return ReturnLineSegment(new LineSegment3DQ(pointAB, pointCA)); }
            }

            return null;

        }

        private LineSegment3DQ ReturnLineSegment(LineSegment3DQ segment)
        {
            return segment is not null && !segment.IsDegenerate ? segment : null;
        }

        public Point3DQ Intersection(LineSegment3DQ line)
        {
            Point3DQ Q = line.Start;
            Vector3DQ V = line.Vector;
            Quadruple α = (D - A * Q.X - B * Q.Y - C * Q.Z) / (A * V.X + B * V.Y + C * V.Z);
            var result = new Point3DQ(Q.X + α * V.X, Q.Y + α * V.Y, Q.Z + α * V.Z);
            return line.PointIsAtOrBetweenEndpoints(result) ? result : null;
        }

        public Line3DQ Projection(Line3DQ line)
        {
            return new Line3DQ(Projection(line.Start), Projection(line.End));
        }

        public LineSegment3DQ Projection(LineSegment3DQ line)
        {
            return new LineSegment3DQ(Projection(line.Start), Projection(line.End));
        }

        public Triangle3DQ Projection(Triangle3DQ triangle)
        {
            return new Triangle3DQ(Projection(triangle.A), Projection(triangle.B), Projection(triangle.C));
        }

        public Vector3DQ Projection(Vector3DQ vector)
        {
            var point = Point3DQ.Zero + vector.Direction;
            var projection = Projection(point);
            return (projection - Point3DQ.Zero).Direction;
        }

        public bool Intersects(Rectangle3DQ box)
        {
            var diagonal0 = new LineSegment3DQ(box.GetVertex(0), box.GetVertex(7));
            if (Intersection(diagonal0) is not null) { return true; }

            var diagonal1 = new LineSegment3DQ(box.GetVertex(1), box.GetVertex(6));
            if (Intersection(diagonal1) is not null) { return true; }

            var diagonal2 = new LineSegment3DQ(box.GetVertex(2), box.GetVertex(5));
            if (Intersection(diagonal2) is not null) { return true; }

            var diagonal3 = new LineSegment3DQ(box.GetVertex(3), box.GetVertex(4));
            if (Intersection(diagonal3) is not null) { return true; }

            return false;
        }

        public static Vector3DQ Cross(PlaneQ aa, PlaneQ bb)
        {
            return Vector3DQ.Cross(aa.A, aa.B, aa.C, bb.A, bb.B, bb.C);
        }

        public static Line3DQ Intersection(PlaneQ aa, PlaneQ bb)
        {
            // cross of plane and other plane to give the normal plane.
            var vector = Cross(aa, bb);
            if (vector.Magnitude < Quadruple.ProximityError) { return null; }

            // solves for a point in line which is intersection between given planes and the normal plane.
            E.LinearSystemsQ.Solve3x3(
                aa.A, aa.B, aa.C,
                bb.A, bb.B, bb.C,
                vector.X, vector.Y, vector.Z,
                aa.D, bb.D, 0,
                out Quadruple x, out Quadruple y, out Quadruple z);

            return new Line3DQ(new Point3DQ(x, y, z), vector);
        }

        public override string ToString()
        {
            return $"A: {A} B: {B} C: {C} D: {D}";
        }
    }
}
