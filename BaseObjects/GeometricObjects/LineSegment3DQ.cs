using BaseObjects.Transformations.Interfaces;
using E = BasicObjects.Math;
using Double = BasicObjects.Math.Double;
using BaseObjects.Math;

namespace BasicObjects.GeometricObjects
{
    public class LineSegment3DQ : IShape3DQ<LineSegment3DQ>
    {
        public LineSegment3DQ(Point3DQ start, Point3DQ end)
        {
            Start = start;
            End = end;
        }
        public LineSegment3DQ(Quadruple startX, Quadruple startY, Quadruple startZ, Quadruple endX, Quadruple endY, Quadruple endZ)
        {
            Start = new Point3DQ(startX, startY, startZ);
            End = new Point3DQ(endX, endY, endZ);
        }
        public Point3DQ Start { get; }
        public Point3DQ End { get; }

        public IEnumerable<Point3DQ> Points
        {
            get
            {
                yield return Start;
                yield return End;
            }
        }

        private Vector3DQ _vector = null;
        public Vector3DQ Vector
        {
            get
            {
                if (_vector is null)
                {
                    _vector = new Vector3DQ(End.X - Start.X, End.Y - Start.Y, End.Z - Start.Z);
                }
                return _vector;
            }
        }

        public Quadruple Length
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

        private Point3DQ _center = null;
        public Point3DQ Center
        {
            get
            {
                if (_center is null)
                {
                    _center = new Point3DQ((Start.X + End.X) * 0.5, (Start.Y + End.Y) * 0.5, (Start.Z + End.Z) * 0.5);
                }
                return _center;
            }
        }

        private Line3DQ _lineExtension = null;
        public Line3DQ LineExtension
        {
            get
            {
                if (_lineExtension is null)
                {
                    _lineExtension = new Line3DQ(Start, End);
                }
                return _lineExtension;
            }
        }

        public Point3DQ[] CardinalPoints { get { return [Start, End]; } }
        public Vector3DQ[] CardinalVectors { get { return []; } }
        public LineSegment3DQ Constructor(Point3DQ[] cardinalPoints, Vector3DQ[] cardinalVectors)
        {
            return new LineSegment3DQ(cardinalPoints[0], cardinalPoints[1]);
        }

        public LineSegment3DQ Orient(Point3DQ center)
        {
            if (Start == center) { return this; }
            if (End == center) { return new LineSegment3DQ(End, Start); }
            throw new InvalidOperationException($"Center didn't match either line segment endpoint.");
        }

        public static LineSegment3DQ MinLength(params LineSegment3DQ[] source)
        {
            Quadruple minValue = Quadruple.MaxValue;
            LineSegment3DQ minSegment = null;
            foreach (LineSegment3DQ element in source)
            {
                if (element.Length < minValue)
                {
                    minValue = element.Length;
                    minSegment = element;
                }
            }
            return minSegment;
        }

        public static LineSegment3DQ MaxLength(params LineSegment3DQ[] source)
        {
            Quadruple maxValue = 0;
            LineSegment3DQ maxSegment = null;
            foreach (LineSegment3DQ element in source)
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
            if (obj == null || obj is not LineSegment3DQ) { return false; }
            LineSegment3DQ compare = (LineSegment3DQ)obj;
            return (compare.Start.Equals(Start) && compare.End.Equals(End)) ||
                (compare.Start.Equals(End) && compare.End.Equals(Start));
        }

        public static bool AreEqual(LineSegment3DQ a, LineSegment3DQ b, double error = Double.DifferenceError)
        {
            return (Point3DQ.AreEqual(a.Start, b.Start, error) && Point3DQ.AreEqual(a.End, b.End, error)) || (Point3DQ.AreEqual(a.Start, b.End, error) && Point3DQ.AreEqual(a.End, b.Start, error));
        }

        public static bool operator ==(LineSegment3DQ a, LineSegment3DQ b)
        {
            return a is not null && a.Equals(b);
        }
        public static bool operator !=(LineSegment3DQ a, LineSegment3DQ  b)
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

        public bool PointIsAtAnEndpoint(Point3DQ p)
        {
            return Start == p || End == p;
        }

        public Point3DQ OppositePoint(Point3DQ p)
        {
            if (End != p) { return End; }
            if (Start != p) { return Start; }
            return null;
        }

        public LineSegment3DQ Margins(Quadruple margin)
        {
            var vectorA = Start - Center;
            var vectorB = End - Center;
            vectorA = (vectorA.Magnitude + margin) / vectorA.Magnitude * vectorA;
            vectorB = (vectorB.Magnitude + margin) / vectorB.Magnitude * vectorB;

            return new LineSegment3DQ(Center + vectorA, Center + vectorB);
        }

        public bool PointIsWithIn(Point3DQ p)
        {
            var frontageA = new PlaneQ(Start, Start - End);
            var frontageB = new PlaneQ(End, End - Start);

            return !frontageA.PointIsFrontOfPlane(p) && !frontageB.PointIsFrontOfPlane(p);
        }

        public IEnumerable<LineSegment3DQ> Difference(LineSegment3DQ segment)
        {
            var intersection = Intersection(this, segment);
            if (intersection is null) { yield return this; }
            if (intersection == this) { yield break; }

            var nearestStart = Start.GetNearestPoint(intersection.Start, intersection.End);
            var nearestEnd = End.GetNearestPoint(intersection.Start, intersection.End);

            yield return new LineSegment3DQ(Start, nearestStart);
            yield return new LineSegment3DQ(nearestEnd, End);
        }

        public IEnumerable<LineSegment3DQ> Difference(IEnumerable<LineSegment3DQ> segments)
        {
            foreach (var segment in segments)
            {
                var intersection = Intersection(this, segment);
                if (intersection is null) { continue; }
                if (intersection == this) { yield break; }

                var nearestStart = Start.GetNearestPoint(intersection.Start, intersection.End);
                var nearestEnd = End.GetNearestPoint(intersection.Start, intersection.End);

                yield return new LineSegment3DQ(Start, nearestStart);
                yield return new LineSegment3DQ(nearestEnd, End);
                yield break;
            }

            yield return this;
        }

        public static Point3DQ LinkingPoint(LineSegment3DQ a, LineSegment3DQ b)
        {
            if (a.Start == b.Start || a.Start == b.End) { return a.Start; }
            if (a.End == b.Start || a.End == b.End) { return a.End; }
            return null;
        }

        public static bool IsNonLinking(LineSegment3DQ a, LineSegment3DQ b)
        {
            return LinkingPoint(a, b) is null;
        }

        public static LineSegment3DQ Intersection(LineSegment3DQ a, LineSegment3DQ b, double error = Quadruple.ProximityError)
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

        private static LineSegment3DQ LineSegmentIntersectionMatch(LineSegment3DQ a, LineSegment3DQ b, double error = Quadruple.ProximityError)
        {
            var line = a.LineExtension;
            if (!line.SegmentIsOnLine(b, error)) { return null; }

            Quadruple aStartbStart = Point3DQ.Distance(a.Start, b.Start);
            Quadruple aStartbEnd = Point3DQ.Distance(a.Start, b.End);
            Quadruple aEndbStart = Point3DQ.Distance(a.End, b.Start);
            Quadruple aEndbEnd = Point3DQ.Distance(a.End, b.End);

            bool bStartIsBetween = aStartbStart < a.Length && aEndbStart < a.Length;
            bool bEndIsBetween = aStartbEnd < a.Length && aEndbEnd < a.Length;

            if (bStartIsBetween && bEndIsBetween) { return b; }
            if (bStartIsBetween && aEndbEnd < aStartbEnd) { return new LineSegment3DQ(b.Start, a.End); }
            if (bStartIsBetween && aStartbEnd < aEndbEnd) { return new LineSegment3DQ(a.Start, b.Start); }
            if (bEndIsBetween && aEndbStart < aStartbStart) { return new LineSegment3DQ(a.End, b.End); }
            if (bEndIsBetween && aStartbStart < aEndbStart) { return new LineSegment3DQ(a.Start, b.End); }
            return null;
        }

        public static Point3DQ PointIntersection(LineSegment3DQ a, LineSegment3DQ b, double error = Quadruple.ProximityError)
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

        private static Point3DQ PointIntersectionMatch(LineSegment3DQ a, LineSegment3DQ b, double error = Quadruple.ProximityError)
        {
            var line = a.LineExtension;
            if (line.SegmentIsOnLine(b, error)) { return null; }

            var point = Line3DQ.MidPointIntersection(a.Start, a.Vector, b.Start, b.Vector, out Quadruple gap);
            if (gap > error) { return null; }
            return a.PointIsAtOrBetweenEndpoints(point, error) && b.PointIsAtOrBetweenEndpoints(point, error) ? point : null;
        }

        public static Point3DQ PointIntersection(LineSegment3DQ segment, Line3DQ line, double error = Quadruple.ProximityError)
        {
            if (line.SegmentIsOnLine(segment, error)) { return null; }
            if (Line3DQ.AreParallel(line, segment.LineExtension)) { return null; }

            var point = Line3DQ.MidPointIntersection(segment.Start, segment.Vector, line.Start, line.Vector, out Quadruple gap);
            if (gap > error) { return null; }

            return segment.PointIsAtOrBetweenEndpoints(point, error) ? point : null;
        }

        public static LineSegment3DQ SegmentExtensionToLine(LineSegment3DQ segment, LineSegment3DQ line, double error = Quadruple.ProximityError)
        {
            var intersection = PointIntersection(segment, line.LineExtension, error);

            if (intersection is null) { return null; }

            var extensionA = new LineSegment3DQ(intersection, line.Start);
            var extensionB = new LineSegment3DQ(intersection, line.End);

            return extensionA.Length > extensionB.Length ? extensionB : extensionA;
        }

        public static bool AreCollinear(LineSegment3DQ a, LineSegment3DQ b, double error = Quadruple.ProximityError)
        {
            return a.LineExtension.PointIsOnLine(b.Start, error) && a.LineExtension.PointIsOnLine(b.End, error);
        }

        public IEnumerable<LineSegment3DQ> LineSegmentSplit(params LineSegment3DQ[] segments)
        {
            if (IsDegenerate) { yield break; }

            var sortedPoints = LineSegmentSplittingPoints(segments).OrderBy(p => Point3DQ.Distance(Start, p)).ToArray();

            foreach (var split in SplittingPoints(sortedPoints)) { yield return split; }
        }

        private IEnumerable<Point3DQ> LineSegmentSplittingPoints(params LineSegment3DQ[] segments)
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

        public IEnumerable<LineSegment3DQ> PointSplit(params Point3DQ[] points)
        {
            if (IsDegenerate) { yield break; }

            var splittingPoints = points.Where(p => p is not null && p != Start && p != End && PointIsOnSegment(p)).OrderBy(p => Point3DQ.Distance(Start, p)).ToArray();

            foreach (var split in SplittingPoints(splittingPoints)) { yield return split; }
        }

        private IEnumerable<LineSegment3DQ> SplittingPoints(params Point3DQ[] splittingPoints)
        {
            if (splittingPoints.Length == 0) { yield return this; yield break; }

            {
                var output = new LineSegment3DQ(Start, splittingPoints.First());
                if (!output.IsDegenerate) { yield return output; }
            }

            for (int i = 0; i < splittingPoints.Length - 1; i++)
            {
                var output = new LineSegment3DQ(splittingPoints[i], splittingPoints[i + 1]);
                if (!output.IsDegenerate) { yield return output; }
            }

            {
                var output = new LineSegment3DQ(splittingPoints.Last(), End);
                if (!output.IsDegenerate) { yield return output; }
            }
        }

        public Quadruple OutsideDistance(Point3DQ point)
        {
            return Point3DQ.Distance(Start, point) + Point3DQ.Distance(End, point) - Length;
        }

        public bool PointIsAtOrBetweenEndpoints(Point3DQ point, double error = Quadruple.DifferenceError)
        {
            if (point is null) { return false; }
            Quadruple distanceStart = Point3DQ.Distance(Start, point);
            Quadruple distanceEnd = Point3DQ.Distance(End, point);
            var result = distanceStart < error ||
                distanceEnd < error ||
                (distanceStart < Length && distanceEnd < Length);
            return result;
        }

        public bool PointIsBetweenEndpoints(Point3DQ point, double error = Quadruple.DifferenceError)
        {
            if (point is null) { return false; }
            Quadruple distanceStart = Point3DQ.Distance(Start, point);
            Quadruple distanceEnd = Point3DQ.Distance(End, point);
            var result = distanceStart > error &&
                distanceEnd > error &&
                (distanceStart < Length && distanceEnd < Length);
            return result;
        }

        public bool PointIsOnSegment(Point3DQ point, double error = Quadruple.ProximityError)
        {
            if (!LineExtension.PointIsOnLine(point, error)) { return false; }
            return PointIsAtOrBetweenEndpoints(point, error);
        }

        public Point3DQ? Projection(Point3DQ point, double error = E.Double.DifferenceError)
        {
            var projection = LineExtension.Projection(point);

            return PointIsAtOrBetweenEndpoints(projection, error) ? projection : null;
        }

        public Quadruple ProjectionDistance(Point3DQ point, double error = E.Double.DifferenceError)
        {
            var projection = LineExtension.Projection(point);

            return PointIsAtOrBetweenEndpoints(projection, error) ? Point3DQ.Distance(point, projection) : Quadruple.NaN;
        }

        public Point3DQ? ProjectionWithIn(Point3DQ point, double error = E.Double.DifferenceError)
        {
            var projection = LineExtension.Projection(point);

            return PointIsBetweenEndpoints(projection, error) ? projection : null;
        }

        public static Quadruple Distance((LineSegment3DQ, LineSegment3DQ) pair)
        {
            return Distance(pair.Item1, pair.Item2);
        }
        public static Quadruple Distance(LineSegment3DQ a, LineSegment3DQ b)
        {
            var intersection = Line3DQ.Intersection(a.Start, a.Vector, b.Start, b.Vector); // Line segment from common normal direction intersecting lines a and b.
            if (intersection is not null && a.PointIsAtOrBetweenEndpoints(intersection.Start) && b.PointIsAtOrBetweenEndpoints(intersection.End))
            {
                return intersection.Length;
            }

            var projectionPointDistance = Quadruple.Min(a.ProjectionDistance(b.Start), a.ProjectionDistance(b.End),
                b.ProjectionDistance(a.Start), b.ProjectionDistance(a.End));
            if (!Quadruple.IsNaN(projectionPointDistance)) { return projectionPointDistance; } // Lines a and b are parallel and has a containing endpoint.

            var endpointDistance = Quadruple.Min(Point3DQ.Distance(a.Start, b.Start), Point3DQ.Distance(a.Start, b.End),
                Point3DQ.Distance(a.End, b.Start), Point3DQ.Distance(a.End, b.End)); // All other cases.
            return endpointDistance;
        }

        public Quadruple Distance(Point3DQ p)
        {
            var projectionPointDistance = ProjectionDistance(p);
            if (!Quadruple.IsNaN(projectionPointDistance)) { return projectionPointDistance; }

            var endpointDistance = Quadruple.Min(Point3DQ.Distance(Start, p), Point3DQ.Distance(End, p));
            return endpointDistance;
        }

        public LineSegment3DQ Nearest(IEnumerable<LineSegment3DQ> segments)
        {
            var distance = Quadruple.MaxValue;
            LineSegment3DQ nearest = null;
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

        public Quadruple Coordinate(Point3DQ point)
        {
            var projection = LineExtension.Projection(point);
            var startDistance = Point3DQ.Distance(Start, projection);
            var endDistance = Point3DQ.Distance(End, projection);
            var sign = 1;
            if (endDistance > Length && endDistance > startDistance) { sign = -1; }
            return startDistance * sign / Length;
        }
    }
}
