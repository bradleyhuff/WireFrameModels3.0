using BaseObjects.Math;
using BaseObjects.Transformations.Interfaces;
using E = BasicObjects.Math;

namespace BasicObjects.GeometricObjects
{
    public class Line3DQ : IShape3DQ<Line3DQ>
    {
        public Line3DQ(Point3DQ point, Vector3DQ vector)
        {
            Start = point;
            End = new Point3DQ(Start.X + vector.X, Start.Y + vector.Y, Start.Z + vector.Z);
        }

        public Line3DQ(Point3DQ start, Point3DQ end)
        {
            Start = start;
            End = end;
        }
        internal protected Point3DQ Start { get; }
        internal protected Point3DQ End { get; }

        public Point3DQ[] CardinalPoints { get { return [Start, End]; } }
        public Vector3DQ[] CardinalVectors { get { return []; } }
        public Line3DQ Constructor(Point3DQ[] cardinalPoints, Vector3DQ[] cardinalVectors)
        {
            return new Line3DQ(cardinalPoints[0], cardinalPoints[1]);
        }

        private Vector3DQ _vector = null;
        public Vector3DQ Vector
        {
            get
            {
                if (_vector is null)
                {
                    _vector = new Vector3DQ(End.X - Start.X, End.Y - Start.Y, End.Z - Start.Z).Direction;
                }
                return _vector;
            }
        }

        private Point3DQ _xIntercept = null;
        private bool _xInterceptIsFound = false;

        public Point3DQ Xintercept
        {
            get
            {
                if (!_xInterceptIsFound)
                {
                    Quadruple α = -Start.X / Vector.X;
                    if (Quadruple.IsValid(α))
                    {
                        _xIntercept = new Point3DQ(0, Start.Y + α * Vector.Y, Start.Z + α * Vector.Z);
                    }
                    _xInterceptIsFound = true;
                }
                return _xIntercept;
            }
        }

        private Point3DQ _yIntercept = null;
        private bool _yInterceptIsFound = false;
        public Point3DQ Yintercept
        {
            get
            {
                if (!_yInterceptIsFound)
                {
                    Quadruple α = -Start.Y / Vector.Y;
                    if (Quadruple.IsValid(α))
                    {
                        _yIntercept = new Point3DQ(Start.X + α * Vector.X, 0, Start.Z + α * Vector.Z);
                    }
                    _yInterceptIsFound = true;
                }
                return _yIntercept;
            }
        }

        private Point3DQ _zIntercept = null;
        private bool _zInterceptIsFound = false;

        public Point3DQ Zintercept
        {
            get
            {
                if (!_zInterceptIsFound)
                {
                    Quadruple α = -Start.Z / Vector.Z;
                    if (Quadruple.IsValid(α))
                    {
                        _zIntercept = new Point3DQ(Start.X + α * Vector.X, Start.Y + α * Vector.Y, 0);
                    }
                    _zInterceptIsFound = true;
                }
                return _zIntercept;
            }
        }

        public override string ToString()
        {
            return $"Line X-intercept {Xintercept} Y-intercept {Yintercept} Z-intercept {Zintercept}";
        }

        public static bool AreParallel(Line3DQ a, Line3DQ b, double ε = Quadruple.RadianDifferenceError)
        {
            var magnitude = Vector3DQ.Cross(a.Vector.Direction, b.Vector.Direction).Magnitude;
            return magnitude < ε;
        }

        public Point3DQ Projection(Point3DQ p)
        {
            Vector3DQ vector = Vector;
            if (vector.Magnitude < Quadruple.ProximityError) { return null; }
            Point3DQ start = Start;
            Quadruple α = (vector.X * (p.X - start.X) + vector.Y * (p.Y - start.Y) + vector.Z * (p.Z - start.Z)) /
                (vector.X * vector.X + vector.Y * vector.Y + vector.Z * vector.Z);

            Point3DQ projection = new Point3DQ(start.X + α * vector.X, start.Y + α * vector.Y, start.Z + α * vector.Z);
            return projection;
        }

        public Quadruple Distance(Point3DQ p)
        {
            return Point3DQ.Distance(p, Projection(p));
        }

        public bool PointIsOnLine(Point3DQ point, double error = Quadruple.ProximityError)
        {
            var distance = Point3DQ.Distance(point, Projection(point));
            return distance < error;
        }

        public bool SegmentIsOnLine(LineSegment3DQ segment, double error = Quadruple.ProximityError)
        {
            return PointIsOnLine(segment.Start, error) && PointIsOnLine(segment.End, error);
        }

        public static LineSegment3DQ Intersection(Line3DQ a, Line3DQ b)
        {
            return Intersection(a.Start, a.Vector, b.Start, b.Vector);
        }

        public static LineSegment3DQ Intersection(Point3DQ aStart, Vector3DQ aVector, Point3DQ bStart, Vector3DQ bVector)
        {
            var direction = Vector3DQ.Cross(aVector.Direction, bVector.Direction);
            if (direction.Magnitude < Quadruple.ProximityError) { return null; } // Vectors are parallel.

            E.LinearSystemsQ.Solve3x3(
                aVector.X, -bVector.X, direction.X,
                aVector.Y, -bVector.Y, direction.Y,
                aVector.Z, -bVector.Z, direction.Z,
                bStart.X - aStart.X, bStart.Y - aStart.Y, bStart.Z - aStart.Z,
                out Quadruple α0, out Quadruple α1, out Quadruple ß);

            Quadruple ax = aStart.X + α0 * aVector.X; // intersection of line a
            Quadruple ay = aStart.Y + α0 * aVector.Y;
            Quadruple az = aStart.Z + α0 * aVector.Z;

            Quadruple bx = bStart.X + α1 * bVector.X; // intersection of line b
            Quadruple by = bStart.Y + α1 * bVector.Y;
            Quadruple bz = bStart.Z + α1 * bVector.Z;

            return new LineSegment3DQ(ax, ay, az, bx, by, bz); // Line segment from common normal direction intersecting lines a and b.
        }

        internal static Point3DQ MidPointIntersection(Point3DQ aStart, Vector3DQ aVector, Point3DQ bStart, Vector3DQ bVector, out Quadruple gap)
        {
            var aVectorNormal = aVector.Direction;
            var bVectorNormal = bVector.Direction;
            var direction = Vector3DQ.Cross(aVectorNormal, bVectorNormal);
            if (direction.Magnitude < Quadruple.ProximityError) { gap = Quadruple.NaN; return null; }// take out later

            E.LinearSystemsQ.Solve3x3(
                aVector.X, -bVector.X, direction.X, 
                aVector.Y, -bVector.Y, direction.Y, 
                aVector.Z, -bVector.Z, direction.Z, 
                bStart.X - aStart.X, bStart.Y - aStart.Y, bStart.Z - aStart.Z,
                out Quadruple α0, out Quadruple α1, out Quadruple ß);

            Quadruple ia0 = aStart.X + α0 * aVector.X; // intersection of line a
            Quadruple ia1 = aStart.Y + α0 * aVector.Y;
            Quadruple ia2 = aStart.Z + α0 * aVector.Z;

            Quadruple ib0 = bStart.X + α1 * bVector.X; // intersection of line b
            Quadruple ib1 = bStart.Y + α1 * bVector.Y;
            Quadruple ib2 = bStart.Z + α1 * bVector.Z;

            gap = Quadruple.Sqrt(Quadruple.Square(ia0 - ib0) + Quadruple.Square(ia1 - ib1) + Quadruple.Square(ia2 - ib2));

            return new Point3DQ((ia0 + ib0) * 0.5, (ia1 + ib1) * 0.5, (ia2 + ib2) * 0.5);
        }

        public static Point3DQ PointIntersection(LineSegment3DQ a, Line3DQ b)
        {
            if (b.PointIsOnLine(a.Start)) { return a.Start; }
            if (b.PointIsOnLine(a.End)) { return a.End; }
            var intersection = MidPointIntersection(a.Start, a.Vector, b.Start, b.Vector, out Quadruple gap);
            if (gap > Quadruple.ProximityError) { return null; }
            return a.PointIsAtOrBetweenEndpoints(intersection) ? intersection : null;
        }

        public static Point3DQ PointIntersectionOpen(LineSegment3DQ a, Line3DQ b)
        {
            if (b.PointIsOnLine(a.Start)) { return null; }
            if (b.PointIsOnLine(a.End)) { return null; }
            var intersection = MidPointIntersection(a.Start, a.Vector, b.Start, b.Vector, out Quadruple gap);
            if (gap > Quadruple.ProximityError) { return null; }
            return a.PointIsAtOrBetweenEndpoints(intersection) ? intersection : null;
        }

    }
}
