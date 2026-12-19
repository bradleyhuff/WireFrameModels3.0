using BaseObjects.Transformations.Interfaces;
using E = BasicObjects.Math;
using Double = BasicObjects.Math.Double;
using BaseObjects.Math;

namespace BasicObjects.GeometricObjects
{
    public class LineSegment3D : IShape3D<LineSegment3D>
    {
        public LineSegment3D(Point3D start, Point3D end)
        {
            Start = start;
            End = end;
        }
        public LineSegment3D(double startX, double startY, double startZ, double endX, double endY, double endZ)
        {
            Start = new Point3D(startX, startY, startZ);
            End = new Point3D(endX, endY, endZ);
        }
        public Point3D Start { get; }
        public Point3D End { get; }

        public IEnumerable<Point3D> Points
        {
            get
            {
                yield return Start;
                yield return End;
            }
        }

        private Vector3D _vector = null;
        public Vector3D Vector
        {
            get
            {
                if (_vector is null)
                {
                    _vector = new Vector3D(End.X - Start.X, End.Y - Start.Y, End.Z - Start.Z);
                }
                return _vector;
            }
        }

        public double Length
        {
            get
            {
                return Vector.Magnitude;
            }
        }

        public bool IsDegenerate
        {
            get { return Length < Quadruple.ProximityError; }
        }

        private Point3D _center = null;
        public Point3D Center
        {
            get
            {
                if (_center is null)
                {
                    _center = new Point3D((Start.X + End.X) * 0.5, (Start.Y + End.Y) * 0.5, (Start.Z + End.Z) * 0.5);
                }
                return _center;
            }
        }

        private Line3D _lineExtension = null;
        public Line3D LineExtension
        {
            get
            {
                if (_lineExtension is null)
                {
                    _lineExtension = new Line3D(Start, End);
                }
                return _lineExtension;
            }
        }

        public Point3D[] CardinalPoints { get { return [Start, End]; } }
        public Vector3D[] CardinalVectors { get { return []; } }
        public LineSegment3D Constructor(Point3D[] cardinalPoints, Vector3D[] cardinalVectors)
        {
            return new LineSegment3D(cardinalPoints[0], cardinalPoints[1]);
        }

        public LineSegment3D Orient(Point3D center)
        {
            if (Start == center) { return this; }
            if (End == center) { return new LineSegment3D(End, Start); }
            throw new InvalidOperationException($"Center didn't match either line segment endpoint.");
        }

        public static LineSegment3D MinLength(params LineSegment3D[] source)
        {
            double minValue = double.MaxValue;
            LineSegment3D minSegment = null;
            foreach (LineSegment3D element in source)
            {
                if (element.Length < minValue)
                {
                    minValue = element.Length;
                    minSegment = element;
                }
            }
            return minSegment;
        }

        public static LineSegment3D MaxLength(params LineSegment3D[] source)
        {
            double maxValue = 0;
            LineSegment3D maxSegment = null;
            foreach (LineSegment3D element in source)
            {
                if (element.Length > maxValue)
                {
                    maxValue = element.Length;
                    maxSegment = element;
                }
            }
            return maxSegment;
        }

        public override bool Equals(object? obj)
        {
            if (obj == null || obj is not LineSegment3D) { return false; }
            LineSegment3D compare = (LineSegment3D)obj;
            return (compare.Start.Equals(Start) && compare.End.Equals(End)) ||
                (compare.Start.Equals(End) && compare.End.Equals(Start));
        }

        public static bool AreEqual(LineSegment3D a, LineSegment3D b, double error = Double.DifferenceError)
        {
            return (Point3D.AreEqual(a.Start, b.Start, error) && Point3D.AreEqual(a.End, b.End, error)) || (Point3D.AreEqual(a.Start, b.End, error) && Point3D.AreEqual(a.End, b.Start, error));
        }

        public static bool operator ==(LineSegment3D a, LineSegment3D b)
        {
            return a is not null && a.Equals(b);
        }
        public static bool operator !=(LineSegment3D a, LineSegment3D b)
        {
            return !(a is not null && a.Equals(b));
        }

        public override int GetHashCode()
        {
            return 0;
        }

        public override string ToString()
        {
            return $"[{Start}, {End}] {Length.ToString("E3")}";
        }

        public bool PointIsAtAnEndpoint(Point3D p)
        {
            return Start == p || End == p;
        }

        public Point3D OppositePoint(Point3D p)
        {
            if (End != p) { return End; }
            if (Start != p) { return Start; }
            return null;
        }

        public LineSegment3D Margins(double margin)
        {
            var vectorA = Start - Center;
            var vectorB = End - Center;
            vectorA = (vectorA.Magnitude + margin) / vectorA.Magnitude * vectorA;
            vectorB = (vectorB.Magnitude + margin) / vectorB.Magnitude * vectorB;

            return new LineSegment3D(Center + vectorA, Center + vectorB);
        }

        public bool PointIsWithIn(Point3D p)
        {
            var frontageA = new Plane(Start, Start - End);
            var frontageB = new Plane(End, End - Start);

            return !frontageA.PointIsFrontOfPlane(p) && !frontageB.PointIsFrontOfPlane(p);
        }

        public IEnumerable<LineSegment3D> Difference(LineSegment3D segment)
        {
            var intersection = Intersection(this, segment);
            if (intersection is null) { yield return this; }
            if (intersection == this) { yield break; }

            var nearestStart = Start.GetNearestPoint(intersection.Start, intersection.End);
            var nearestEnd = End.GetNearestPoint(intersection.Start, intersection.End);

            yield return new LineSegment3D(Start, nearestStart);
            yield return new LineSegment3D(nearestEnd, End);
        }

        public IEnumerable<LineSegment3D> Difference(IEnumerable<LineSegment3D> segments)
        {
            foreach (var segment in segments)
            {
                var intersection = Intersection(this, segment);
                if (intersection is null) { continue; }
                if (intersection == this) { yield break; }

                var nearestStart = Start.GetNearestPoint(intersection.Start, intersection.End);
                var nearestEnd = End.GetNearestPoint(intersection.Start, intersection.End);

                yield return new LineSegment3D(Start, nearestStart);
                yield return new LineSegment3D(nearestEnd, End);
                yield break;
            }

            yield return this;
        }

        public static Point3D LinkingPoint(LineSegment3D a, LineSegment3D b)
        {
            if (a.Start == b.Start || a.Start == b.End) { return a.Start; }
            if (a.End == b.Start || a.End == b.End) { return a.End; }
            return null;
        }

        public static bool IsNonLinking(LineSegment3D a, LineSegment3D b)
        {
            return LinkingPoint(a, b) is null;
        }

        public static LineSegment3D Intersection(LineSegment3D a, LineSegment3D b, double error = E.Double.ProximityError)
        {
            if (a is null || b is null) { return null; }
            if (a.IsDegenerate && b.IsDegenerate) { return null; }

            bool aStartEqualsbStart = a.Start == b.Start;
            bool aStartEqualsbEnd = a.Start == b.End;
            bool aEndEqualsbStart = a.End == b.Start;
            bool aEndEqualsbEnd = a.End == b.End;
            bool anEndPointMatches = aStartEqualsbStart || aStartEqualsbEnd || aEndEqualsbStart || aEndEqualsbEnd;

            if (a.IsDegenerate && anEndPointMatches) { return null; }
            if (b.IsDegenerate && anEndPointMatches) { return null; }
            if (aStartEqualsbStart && aEndEqualsbEnd) { return a; }
            if (aStartEqualsbEnd && aEndEqualsbStart) { return a; }

            if (a.Length > b.Length)
            {
                return LineSegmentIntersectionMatch(a, b, error);
            }
            else
            {
                return LineSegmentIntersectionMatch(b, a, error);
            }
        }

        private static LineSegment3D LineSegmentIntersectionMatch(LineSegment3D a, LineSegment3D b, double error = E.Double.ProximityError)
        {
            var line = a.LineExtension;
            if (!line.SegmentIsOnLine(b, error)) { return null; }

            double aStartbStart = Point3D.Distance(a.Start, b.Start);
            double aStartbEnd = Point3D.Distance(a.Start, b.End);
            double aEndbStart = Point3D.Distance(a.End, b.Start);
            double aEndbEnd = Point3D.Distance(a.End, b.End);

            bool bStartIsBetween = aStartbStart < a.Length && aEndbStart < a.Length;
            bool bEndIsBetween = aStartbEnd < a.Length && aEndbEnd < a.Length;

            if (bStartIsBetween && bEndIsBetween) { return b; }
            if (bStartIsBetween && aEndbEnd < aStartbEnd) { return new LineSegment3D(b.Start, a.End); }
            if (bStartIsBetween && aStartbEnd < aEndbEnd) { return new LineSegment3D(a.Start, b.Start); }
            if (bEndIsBetween && aEndbStart < aStartbStart) { return new LineSegment3D(a.End, b.End); }
            if (bEndIsBetween && aStartbStart < aEndbStart) { return new LineSegment3D(a.Start, b.End); }
            return null;
        }

        public static Point3D PointIntersection(LineSegment3D a, LineSegment3D b, double error = E.Double.ProximityError)
        {
            if (a.IsDegenerate && b.IsDegenerate) { return null; }

            bool aStartEqualsbStart = a.Start == b.Start;
            bool aStartEqualsbEnd = a.Start == b.End;
            bool aEndEqualsbStart = a.End == b.Start;
            bool aEndEqualsbEnd = a.End == b.End;

            bool anEndPointMatches = aStartEqualsbStart || aStartEqualsbEnd || aEndEqualsbStart || aEndEqualsbEnd;

            if (a.IsDegenerate && anEndPointMatches) { return a.Center; }
            if (b.IsDegenerate && anEndPointMatches) { return b.Center; }
            if (aStartEqualsbStart && aEndEqualsbEnd) { return null; }
            if (aStartEqualsbEnd && aEndEqualsbStart) { return null; }
            if (aStartEqualsbStart || aStartEqualsbEnd) { return a.Start; }
            if (aEndEqualsbStart || aEndEqualsbEnd) { return a.End; }

            if (a.Length > b.Length)
            {
                return PointIntersectionMatch(a, b, error);
            }
            else
            {
                return PointIntersectionMatch(b, a, error);
            }
        }

        private static Point3D PointIntersectionMatch(LineSegment3D a, LineSegment3D b, double error = E.Double.ProximityError)
        {
            var line = a.LineExtension;
            if (line.SegmentIsOnLine(b, error)) { return null; }

            var point = Line3D.MidPointIntersection(a.Start, a.Vector, b.Start, b.Vector, out double gap);
            if (gap > error) { return null; }
            return a.PointIsAtOrBetweenEndpoints(point, error) && b.PointIsAtOrBetweenEndpoints(point, error) ? point : null;
        }

        public static Point3D PointIntersection(LineSegment3D segment, Line3D line, double error = E.Double.ProximityError)
        {
            if (line.SegmentIsOnLine(segment, error)) { return null; }
            if (Line3D.AreParallel(line, segment.LineExtension)) { return null; }

            var point = Line3D.MidPointIntersection(segment.Start, segment.Vector, line.Start, line.Vector, out double gap);
            if (gap > error) { return null; }

            return segment.PointIsAtOrBetweenEndpoints(point, error) ? point : null;
        }

        public static LineSegment3D SegmentExtensionToLine(LineSegment3D segment, LineSegment3D line, double error = E.Double.ProximityError)
        {
            var intersection = PointIntersection(segment, line.LineExtension, error);

            if (intersection is null) { return null; }

            var extensionA = new LineSegment3D(intersection, line.Start);
            var extensionB = new LineSegment3D(intersection, line.End);

            return extensionA.Length > extensionB.Length ? extensionB : extensionA;
        }

        public static bool AreCollinear(LineSegment3D a, LineSegment3D b, double error = E.Double.ProximityError)
        {
            return a.LineExtension.PointIsOnLine(b.Start, error) && a.LineExtension.PointIsOnLine(b.End, error);
        }

        public IEnumerable<LineSegment3D> LineSegmentSplit(params LineSegment3D[] segments)
        {
            if (IsDegenerate) { yield break; }

            var sortedPoints = LineSegmentSplittingPoints(segments).OrderBy(p => Point3D.Distance(Start, p)).ToArray();

            foreach (var split in SplittingPoints(sortedPoints)) { yield return split; }
        }

        private IEnumerable<Point3D> LineSegmentSplittingPoints(params LineSegment3D[] segments)
        {
            foreach (var segment in segments)
            {
                if (AreCollinear(this, segment))
                {
                    if (PointIsBetweenEndpoints(segment.Start)) { yield return segment.Start; }
                    if (PointIsBetweenEndpoints(segment.End)) { yield return segment.End; }
                    continue;
                }

                var intersection = PointIntersection(this, segment);
                if (intersection is not null && intersection != Start && intersection != End)
                {
                    yield return intersection;
                }
            }
        }

        public IEnumerable<LineSegment3D> PointSplit(params Point3D[] points)
        {
            if (IsDegenerate) { yield break; }

            var splittingPoints = points.Where(p => p is not null && p != Start && p != End && PointIsOnSegment(p)).OrderBy(p => Point3D.Distance(Start, p)).ToArray();

            foreach (var split in SplittingPoints(splittingPoints)) { yield return split; }
        }

        private IEnumerable<LineSegment3D> SplittingPoints(params Point3D[] splittingPoints)
        {
            if (splittingPoints.Length == 0) { yield return this; yield break; }

            {
                var output = new LineSegment3D(Start, splittingPoints.First());
                if (!output.IsDegenerate) { yield return output; }
            }

            for (int i = 0; i < splittingPoints.Length - 1; i++)
            {
                var output = new LineSegment3D(splittingPoints[i], splittingPoints[i + 1]);
                if (!output.IsDegenerate) { yield return output; }
            }

            {
                var output = new LineSegment3D(splittingPoints.Last(), End);
                if (!output.IsDegenerate) { yield return output; }
            }
        }

        public double OutsideDistance(Point3D point)
        {
            return Point3D.Distance(Start, point) + Point3D.Distance(End, point) - Length;
        }

        public bool PointIsAtOrBetweenEndpoints(Point3D point, double error = E.Double.DifferenceError)
        {
            if (point is null) { return false; }
            double distanceStart = Point3D.Distance(Start, point);
            double distanceEnd = Point3D.Distance(End, point);
            var result = distanceStart < error ||
                distanceEnd < error ||
                (distanceStart < Length && distanceEnd < Length);
            return result;
        }

        public bool PointIsBetweenEndpoints(Point3D point, double error = E.Double.DifferenceError)
        {
            if (point is null) { return false; }
            double distanceStart = Point3D.Distance(Start, point);
            double distanceEnd = Point3D.Distance(End, point);
            var result = distanceStart > error &&
                distanceEnd > error &&
                (distanceStart < Length && distanceEnd < Length);
            return result;
        }

        public bool PointIsOnSegment(Point3D point, double error = E.Double.ProximityError)
        {
            if (!LineExtension.PointIsOnLine(point, error)) { return false; }
            return PointIsAtOrBetweenEndpoints(point, error);
        }

        public Point3D? Projection(Point3D point, double error = E.Double.DifferenceError)
        {
            var projection = LineExtension.Projection(point);

            return PointIsAtOrBetweenEndpoints(projection, error) ? projection : null;
        }

        public double ProjectionDistance(Point3D point, double error = E.Double.DifferenceError)
        {
            var projection = LineExtension.Projection(point);

            return PointIsAtOrBetweenEndpoints(projection, error) ? Point3D.Distance(point, projection) : double.NaN;
        }

        public Point3D? ProjectionWithIn(Point3D point, double error = E.Double.DifferenceError)
        {
            var projection = LineExtension.Projection(point);

            return PointIsBetweenEndpoints(projection, error) ? projection : null;
        }

        public static double Distance((LineSegment3D, LineSegment3D) pair)
        {
            return Distance(pair.Item1, pair.Item2);
        }
        public static double Distance(LineSegment3D a, LineSegment3D b)
        {
            var intersection = Line3D.Intersection(a.Start, a.Vector, b.Start, b.Vector); // Line segment from common normal direction intersecting lines a and b.
            if (intersection is not null && a.PointIsAtOrBetweenEndpoints(intersection.Start) && b.PointIsAtOrBetweenEndpoints(intersection.End))
            {
                return intersection.Length;
            }

            var projectionPointDistance = Math.Math.Min(a.ProjectionDistance(b.Start), a.ProjectionDistance(b.End),
                b.ProjectionDistance(a.Start), b.ProjectionDistance(a.End));
            if (!double.IsNaN(projectionPointDistance)) { return projectionPointDistance; } // Lines a and b are parallel and has a containing endpoint.

            var endpointDistance = Math.Math.Min(Point3D.Distance(a.Start, b.Start), Point3D.Distance(a.Start, b.End),
                Point3D.Distance(a.End, b.Start), Point3D.Distance(a.End, b.End)); // All other cases.
            return endpointDistance;
        }

        public double Distance(Point3D p)
        {
            var projectionPointDistance = ProjectionDistance(p);
            if (!double.IsNaN(projectionPointDistance)) { return projectionPointDistance; }

            var endpointDistance = Math.Math.Min(Point3D.Distance(Start, p), Point3D.Distance(End, p));
            return endpointDistance;
        }

        public LineSegment3D Nearest(IEnumerable<LineSegment3D> segments)
        {
            var distance = System.Double.MaxValue;
            LineSegment3D nearest = null;
            foreach (var segment in segments) {
                var distance2 = Distance(this, segment);
                if (distance2 < distance)
                {
                    distance = distance2;
                    nearest = segment;
                }
            }
            return nearest;
        }

        public double Coordinate(Point3D point)
        {
            var projection = LineExtension.Projection(point);
            var startDistance = Point3D.Distance(Start, projection);
            var endDistance = Point3D.Distance(End, projection);
            var sign = 1;
            if (endDistance > Length && endDistance > startDistance) { sign = -1; }
            return startDistance * sign / Length;
        }
    }
}
