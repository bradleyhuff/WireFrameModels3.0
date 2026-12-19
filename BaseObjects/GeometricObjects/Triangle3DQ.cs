using BaseObjects.Transformations.Interfaces;
using BasicObjects.Math;
using Double = BasicObjects.Math.Double;
using E = BasicObjects.Math;
using BaseObjects.Math;

namespace BasicObjects.GeometricObjects
{
    public class Triangle3DQ : IShape3DQ<Triangle3DQ>
    {
        public Triangle3DQ(double ax, double ay, double az, double bx, double by, double bz, double cx, double cy, double cz) :
            this(new Point3DQ(ax, ay, az), new Point3DQ(bx, by, bz), new Point3DQ(cx, cy, cz))
        { }
        public Triangle3DQ(Point3DQ A, Point3DQ B, Point3DQ C)
        {
            this.A = A;
            this.B = B;
            this.C = C;
        }

        public Point3DQ A { get; }
        public Point3DQ B { get; }
        public Point3DQ C { get; }

        private LineSegment3DQ _edgeAB = null;

        public LineSegment3DQ EdgeAB
        {
            get
            {
                if (_edgeAB is null)
                {
                    _edgeAB = new LineSegment3DQ(A, B);
                }
                return _edgeAB;
            }
        }

        private Vector3DQ _normalAB = null;

        public Vector3DQ NormalAB
        {
            get
            {
                if (_normalAB is null)
                {
                    _normalAB = EdgeAB.LineExtension.Projection(C) - C;
                }
                return _normalAB;
            }
        }

        private LineSegment3DQ _edgeBC = null;

        public LineSegment3DQ EdgeBC
        {
            get
            {
                if (_edgeBC is null)
                {
                    _edgeBC = new LineSegment3DQ(B, C);
                }
                return _edgeBC;
            }
        }

        private Vector3DQ _normalBC = null;

        public Vector3DQ NormalBC
        {
            get
            {
                if (_normalBC is null)
                {
                    _normalBC = EdgeBC.LineExtension.Projection(A) - A;
                }
                return _normalBC;
            }
        }

        private LineSegment3DQ _edgeCA = null;

        public LineSegment3DQ EdgeCA
        {
            get
            {
                if (_edgeCA is null)
                {
                    _edgeCA = new LineSegment3DQ(C, A);
                }
                return _edgeCA;
            }
        }

        private Vector3DQ _normalCA = null;

        public Vector3DQ NormalCA
        {
            get
            {
                if (_normalCA is null)
                {
                    _normalCA = EdgeCA.LineExtension.Projection(B) - B;
                }
                return _normalCA;
            }
        }

        public IEnumerable<LineSegment3DQ> Edges
        {
            get
            {
                yield return EdgeAB;
                yield return EdgeBC;
                yield return EdgeCA;
            }
        }

        private LineSegment3DQ _minEdge = null;
        public LineSegment3DQ MinEdge
        {
            get
            {
                if (_minEdge is null)
                {
                    _minEdge = LineSegment3DQ.MinLength(EdgeAB, EdgeBC, EdgeCA);
                }
                return _minEdge;
            }
        }

        private LineSegment3DQ _maxEdge = null;
        public LineSegment3DQ MaxEdge
        {
            get
            {
                if (_maxEdge is null)
                {
                    _maxEdge = LineSegment3DQ.MaxLength(EdgeAB, EdgeBC, EdgeCA);
                }
                return _maxEdge;
            }
        }

        private LineSegment3DQ _middleEdge = null;
        public LineSegment3DQ MiddleEdge
        {
            get
            {
                if (_middleEdge is null)
                {
                    _middleEdge = Edges.SingleOrDefault(e => e.Length != MaxEdge.Length && e.Length != MinEdge.Length);
                }
                return _middleEdge;
            }
        }

        /// <summary>
        /// Skinny triangle Aspect ratio -> 0
        /// </summary>
        public Quadruple AspectRatio
        {
            get
            {
                if (IsCollinear) { return 0; }
                return MinimumHeight.Normal.Magnitude / MaxEdge.Length;
            }
        }

        private Ray3DQ _minimumHeight = null;

        public Ray3DQ MinimumHeight
        {
            get
            {
                if (_minimumHeight is null)
                {
                    var maxEdge = MaxEdge;
                    var minEdgePoints = MinEdge.Points;
                    var maxEdgePoints = maxEdge.Points.ToArray();
                    var loosePoint = minEdgePoints.Single(p => p != maxEdgePoints[0] && p != maxEdgePoints[1]);
                    var projection = MaxEdge.LineExtension.Projection(loosePoint);

                    _minimumHeight = new Ray3DQ(projection, loosePoint - projection);
                }
                return _minimumHeight;
            }
        }

        public override bool Equals(object? obj)
        {
            if (obj == null || obj is not Triangle3DQ) { return false; }
            Triangle3DQ compare = (Triangle3DQ)obj;

            if (A.Equals(compare.A))
            {
                return (B.Equals(compare.B) && C.Equals(compare.C)) || (B.Equals(compare.C) && C.Equals(compare.B));
            }
            if (A.Equals(compare.B))
            {
                return (B.Equals(compare.A) && C.Equals(compare.C)) || (B.Equals(compare.C) && C.Equals(compare.A));
            }
            if (A.Equals(compare.C))
            {
                return (B.Equals(compare.B) && C.Equals(compare.A)) || (B.Equals(compare.A) && C.Equals(compare.B));
            }
            return false;
        }

        public static bool operator ==(Triangle3DQ a, Triangle3DQ b)
        {
            return a is not null && a.Equals(b);
        }
        public static bool operator !=(Triangle3DQ a, Triangle3DQ b)
        {
            return !(a is not null && a.Equals(b));
        }

        public override int GetHashCode()
        {
            return 0;
        }

        private Point3DQ _center = null;
        public Point3DQ Center
        {
            get
            {
                if (_center is null)
                {
                    _center = (A + B + C) / 3;
                }
                return _center;
            }
        }

        Quadruple _radius = 0;
        bool _radiusIsFound = false;
        public Quadruple Radius
        {
            get
            {
                if (!_radiusIsFound)
                {
                    _radius = Quadruple.Max(Point3DQ.Distance(A, Center), Point3DQ.Distance(B, Center), Point3DQ.Distance(C, Center));
                    _radiusIsFound = true;
                }
                return _radius;
            }
        }

        public Quadruple LengthAB
        {
            get
            {
                return EdgeAB.Length;
            }
        }

        public Quadruple LengthBC
        {
            get
            {
                return EdgeBC.Length;
            }
        }

        public Quadruple LengthCA
        {
            get
            {
                return EdgeCA.Length;
            }
        }

        public Quadruple Area
        {
            get
            {
                return 0.5 * LengthAB * HeightCtoAB;
            }
        }
        public bool AoverhangsBC
        {
            get
            {
                var projection = EdgeBC.LineExtension.Projection(A);
                return !Quadruple.IsEqual(Point3DQ.Distance(B, projection) + Point3DQ.Distance(C, projection) - LengthBC, 0);
            }
        }
        public bool BoverhangsCA
        {
            get
            {
                var projection = EdgeCA.LineExtension.Projection(B);
                return !Quadruple.IsEqual(Point3DQ.Distance(C, projection) + Point3DQ.Distance(A, projection) - LengthCA, 0);
            }
        }
        public bool CoverhangsAB
        {
            get
            {
                var projection = EdgeAB.LineExtension.Projection(C);
                return !Quadruple.IsEqual(Point3DQ.Distance(A, projection) + Point3DQ.Distance(B, projection) - LengthAB, 0);
            }
        }

        public enum Matching { None, AB, BC, CA }

        public Matching GetEdgeMatch(Quadruple length)
        {
            if (Quadruple.Equals(length, LengthAB)) { return Matching.AB; }
            if (Quadruple.Equals(length, LengthBC)) { return Matching.BC; }
            if (Quadruple                                                                                                           .Equals(length, LengthCA)) { return Matching.CA; }
            return Matching.None;
        }

        private Quadruple _heightAtoBC = 0;
        private bool _heightAtoBCfound = false;
        public Quadruple HeightAtoBC
        {
            get
            {
                if (!_heightAtoBCfound)
                {
                    _heightAtoBC = Point3DQ.Distance(A, EdgeBC.LineExtension.Projection(A));
                    _heightAtoBCfound = true;
                }
                return _heightAtoBC;
            }
        }

        private Quadruple _heightBtoCA = 0;
        private bool _heightBtoCAfound = false;
        public Quadruple HeightBtoCA
        {
            get
            {
                if (!_heightBtoCAfound)
                {
                    _heightBtoCA = Point3DQ.Distance(B, EdgeCA.LineExtension.Projection(B));
                    _heightBtoCAfound = true;
                }
                return _heightBtoCA;
            }
        }

        private Quadruple _heightCtoAB = 0;
        private bool _heightCtoABfound = false;
        public Quadruple HeightCtoAB
        {
            get
            {
                if (!_heightCtoABfound)
                {
                    _heightCtoAB = Point3DQ.Distance(C, EdgeAB.LineExtension.Projection(C));
                    _heightCtoABfound = true;
                }
                return _heightCtoAB;
            }
        }

        public Quadruple MinHeight
        {
            get { return Quadruple.Min(HeightAtoBC, HeightBtoCA, HeightCtoAB); }
        }

        public bool IsCollinear
        {
            get { return HeightAtoBC < Quadruple.ProximityError || HeightBtoCA < Quadruple.ProximityError || HeightCtoAB < Quadruple.ProximityError; }
        }
        private LineSegment3DQ _longestEdge = null;
        public LineSegment3DQ LongestEdge
        {
            get
            {
                if (_longestEdge is null)
                {
                    _longestEdge = GetLongestEdge();
                }
                return _longestEdge;
            }
        }

        private LineSegment3DQ GetLongestEdge()
        {
            if (EdgeAB.Length > EdgeBC.Length && EdgeAB.Length > EdgeCA.Length)
            {
                return EdgeAB;
            }
            if (EdgeBC.Length > EdgeAB.Length && EdgeBC.Length > EdgeCA.Length)
            {
                return EdgeBC;
            }
            return EdgeCA;
        }

        private Quadruple _angleAtA = 0;
        private bool _angleAtAfound = false;
        public Quadruple                                                                                                                                                                                                                                                                                                                                                                                                                                                                                             AngleAtA
        {
            get
            {
                if (!_angleAtAfound)
                {
                    _angleAtA = Vector3DQ.Angle(EdgeAB.Vector, -EdgeCA.Vector);
                    _angleAtAfound = true;
                }
                return _angleAtA;
            }
        }

        private Quadruple _angleAtB = 0;
        private bool _angleAtBfound = false;
        public Quadruple AngleAtB
        {
            get
            {
                if (!_angleAtBfound)
                {
                    _angleAtB = Vector3DQ.Angle(-EdgeAB.Vector, EdgeBC.Vector);
                    _angleAtBfound = true;
                }
                return _angleAtB;
            }
        }

        private Quadruple _angleAtC = 0;
        private bool _angleAtCfound = false;
        public Quadruple AngleAtC
        {
            get
            {
                if (!_angleAtCfound)
                {
                    _angleAtC = Vector3DQ.Angle(EdgeCA.Vector, -EdgeBC.Vector);
                    _angleAtCfound = true;
                }
                return _angleAtC;
            }
        }

        public Quadruple MinimumAngle
        {
            get
            {
                return Quadruple.Min(AngleAtA, AngleAtB, AngleAtC);
            }
        }

        private Vector3DQ _normal = null;
        public Vector3DQ Normal
        {
            get
            {
                if (_normal is null)
                {
                    var vectorAB = C - EdgeAB.LineExtension.Projection(C);
                    var vectorBC = A - EdgeBC.LineExtension.Projection(A);
                    var vectorCA = B - EdgeCA.LineExtension.Projection(B);

                    var factorA = vectorAB.Magnitude * EdgeAB.Length;
                    var factorB = vectorBC.Magnitude * EdgeBC.Length;
                    var factorC = vectorCA.Magnitude * EdgeCA.Length;

                    if (factorA >= factorB && factorA >= factorC)
                    {
                        _normal = Vector3DQ.Cross(vectorAB.Direction, EdgeAB.LineExtension.Vector.Direction).Direction;
                    }
                    else if (factorB >= factorA && factorB >= factorC)
                    {
                        _normal = Vector3DQ.Cross(vectorBC.Direction, EdgeBC.LineExtension.Vector.Direction).Direction;
                    }
                    else
                    {
                        _normal = Vector3DQ.Cross(vectorCA.Direction, EdgeCA.LineExtension.Vector.Direction).Direction;
                    }

                }
                return _normal;
            }
        }

        private PlaneQ _plane = null;
        public PlaneQ Plane
        {
            get
            {
                if (_plane is null)
                {
                    _plane = new PlaneQ(A, Normal);
                }
                return _plane;
            }
        }

        public Triangle3DQ Scale(Quadruple scale)
        {
            Point3DQ center = Center;
            Vector3DQ aCenter = A - center;
            Vector3DQ bCenter = B - center;
            Vector3DQ cCenter = C - center;

            return new Triangle3DQ(center + scale * aCenter, center + scale * bCenter, center + scale * cCenter);
        }

        public Triangle3DQ ProjectionOnto(PlaneQ                                                                                                                                                                                                                                                                                                                                 plane)
        {
            return new Triangle3DQ(plane.Projection(A), plane.Projection(B), plane.Projection(C));
        }

        public Triangle3DQ Margin(double margin)
        {
            var a = (A - Center).Direction;
            var b = (B - Center).Direction;
            var c = (C - Center).Direction;

            var aa = margin / Quadruple.Sin(AngleAtA / 2);
            var bb = margin / Quadruple.Sin(AngleAtB / 2);
            var cc = margin / Quadruple.Sin(AngleAtC / 2);

            return new Triangle3DQ(A + aa * a, B + bb * b, C + cc * c);
        }

        public IEnumerable<Point3DQ> Vertices
        {
            get
            {
                yield return A;
                yield return B;
                yield return C;
            }
        }

        public IEnumerable<Point3DQ> DisjointVertices(Triangle3DQ compare)
        {
            if (A != compare.A && A != compare.B && A != compare.C) { yield return A; }
            if (B != compare.A && B != compare.B && B != compare.C) { yield return B; }
            if (C != compare.A && C != compare.B && C != compare.C) { yield return C; }
        }

        public static IEnumerable<Point3DQ> CommonVertices(Triangle3DQ a, Triangle3DQ b)
        {
            if (Point3DQ.AreEqual(a.A, b.A)) { yield return b.A; }
            if (Point3DQ.AreEqual(a.A, b.B)) { yield return b.B; }
            if (Point3DQ.AreEqual(a.A, b.C)) { yield return b.C; }

            if (Point3DQ.AreEqual(a.B, b.A)) { yield return b.A; }
            if (Point3DQ.AreEqual(a.B, b.B)) { yield return b.B; }
            if (Point3DQ.AreEqual(a.B, b.C)) { yield return b.C; }

            if (Point3DQ.AreEqual(a.C, b.A)) { yield return b.A; }
            if (Point3DQ.AreEqual(a.C, b.B)) { yield return b.B; }
            if (Point3DQ.AreEqual(a.C, b.C)) { yield return b.C; }
        }

        public static Quadruple LengthOfCommonSide(Triangle3DQ a, Triangle3DQ b)
        {
            var commons = Triangle3DQ.CommonVertices(a, b).ToArray();
            if (commons.Length == 2)
            {
                return Point3DQ.Distance(commons[0], commons[1]);
            }
            return System.Double.NaN;
        }

        private Rectangle3DQ _box = null;
        public Rectangle3DQ Box
        {
            get
            {
                if (_box is null)
                {
                    _box = Rectangle3DQ.Containing(A, B, C);
                }
                return _box;
            }
        }

        public Point3DQ[] CardinalPoints
        {
            get { return [A, B, C]; }
        }
        public Vector3DQ[] CardinalVectors { get { return []; } }
        public Triangle3DQ Constructor(Point3DQ[] cardinalPoints, Vector3DQ[] cardinalVectors)
        {
            return new Triangle3DQ(cardinalPoints[0], cardinalPoints[1], cardinalPoints[2]);
        }

        public static bool AreCoplanar(Triangle3DQ a, Triangle3DQ b, double error = Quadruple.ProximityError)
        {
            return a.Plane.PointIsOnPlane(b.A, error) && a.Plane.PointIsOnPlane(b.B, error) && a.Plane.PointIsOnPlane(b.C, error);
        }

        public bool PointIsIn(Point3DQ point)
        {
            return Plane.PointIsOnPlane(point) && !PointIsOnPerimeter(point) && GetBarycentricCoordinate(point).IsInUnitInterval();
        }

        public bool PointIsOn(Point3DQ point)
        {
            return Plane.PointIsOnPlane(point) && (PointIsOnPerimeter(point) || GetBarycentricCoordinate(point).IsOnUnitInterval());
        }

        public bool PointIsContainedOn(Point3DQ point)
        {
            return PointIsOnPerimeter(point) || GetBarycentricCoordinate(point).IsOnUnitInterval();
        }

        public bool PointIsContainedOn(Point3DQ point, double zone)
        {
            return PointIsOnPerimeter(point, zone) || GetBarycentricCoordinate(point).IsOnUnitInterval(zone);
        }

        public bool PointIsContainedIn(Point3DQ point)
        {
            return GetBarycentricCoordinate(point).IsInUnitInterval();
        }

        public bool PointIsOnPerimeter(Point3DQ point)
        {
            return (EdgeAB.LineExtension.PointIsOnLine(point) && EdgeAB.PointIsAtOrBetweenEndpoints(point)) ||
                (EdgeBC.LineExtension.PointIsOnLine(point) && EdgeBC.PointIsAtOrBetweenEndpoints(point)) ||
                (EdgeCA.LineExtension.PointIsOnLine(point) && EdgeCA.PointIsAtOrBetweenEndpoints(point));
        }

        public bool PointIsOnPerimeter(Point3DQ point, double zone)
        {
            return (EdgeAB.LineExtension.PointIsOnLine(point, zone) && EdgeAB.PointIsAtOrBetweenEndpoints(point, zone)) ||
                (EdgeBC.LineExtension.PointIsOnLine(point, zone) && EdgeBC.PointIsAtOrBetweenEndpoints(point, zone)) ||
                (EdgeCA.LineExtension.PointIsOnLine(point, zone) && EdgeCA.PointIsAtOrBetweenEndpoints(point, zone));
        }

        public bool IsOnPlane(PlaneQ plane)
        {
            return plane.PointIsOnPlane(A) && plane.PointIsOnPlane(B) && plane.PointIsOnPlane(C);
        }

        public λQ GetBarycentricCoordinate(Point3DQ point)
        {
            Point3DQ r4 = Center + Normal;

            LinearSystemsQ.Solve3x3(
                A.X - r4.X, B.X - r4.X, C.X - r4.X,
                A.Y - r4.Y, B.Y - r4.Y, C.Y - r4.Y,
                A.Z - r4.Z, B.Z - r4.Z, C.Z - r4.Z,
                point.X - r4.X, point.Y - r4.Y, point.Z - r4.Z,
                out Quadruple λ1, out Quadruple λ2, out Quadruple λ3);
            return new λQ(λ1, λ2, λ3);
        }

        public Point3DQ GetPoint(λ coordinate)
        {
            return coordinate.λ1 * A + coordinate.λ2 * B + coordinate.λ3 * C;
        }

        public Vector3DQ GetNormal(λ coordinate, Vector3DQ a, Vector3DQ b, Vector3DQ c)
        {
            return coordinate.λ1 * a.Direction + coordinate.λ2 * b.Direction + coordinate.λ3 * c.Direction;
        }

        public override string ToString()
        {
            return $"Triangle A: {A} B: {B} C: {C}";
        }

        public static IEnumerable<LineSegment3DQ> LineSegmentIntersections(Triangle3DQ a, Triangle3DQ b, double error = Quadruple.ProximityError)
        {
            if (a.IsCollinear && b.IsCollinear)
            {
                var match = LineSegment3DQ.Intersection(a.LongestEdge, b.LongestEdge);
                if (match is not null) { yield return match; }
                yield break;
            }
            if (a.IsCollinear)
            {
                foreach (var edge in b.Edges)
                {
                    var match = LineSegment3DQ.Intersection(edge, a.LongestEdge);
                    if (match is not null) { yield return match; yield break; }
                }
                yield break;
            }
            if (b.IsCollinear)
            {
                foreach (var edge in a.Edges)
                {
                    var match = LineSegment3DQ.Intersection(edge, b.LongestEdge);
                    if (match is not null) { yield return match; yield break; }
                }
                yield break;
            }

            if (AreCoplanar(a, b, error))
            {
                foreach (var intersection in CoplanarIntersections(a, b)) { yield return intersection; }
                yield break;
            }

            foreach (var edge in a.Edges)
            {
                foreach (var edge2 in b.Edges)
                {
                    var match = LineSegment3DQ.Intersection(edge, edge2);
                    if (match is not null) { if (edge != edge2) yield return match; yield break; }
                }
            }

            foreach (var edge in a.Edges)
            {
                var match = b.LineSegmentIntersection(edge);
                if (match is not null) { yield return match; yield break; }
            }

            foreach (var edge in b.Edges)
            {
                var match = a.LineSegmentIntersection(edge);
                if (match is not null) { yield return match; yield break; }
            }


            Line3DQ line = PlaneQ.Intersection(a.Plane, b.Plane);
            if (line is null) { yield break; }

            var segmentA = a.LineSegmentIntersection(line);
            var segmentB = b.LineSegmentIntersection(line);
            {
                var match = LineSegment3DQ.Intersection(segmentA, segmentB);
                if (match is not null) { yield return match; }
            }

            yield break;
        }

        private static IEnumerable<LineSegment3DQ> CoplanarIntersections(Triangle3DQ a, Triangle3DQ b)
        {
            var output = new List<LineSegment3DQ>();

            foreach (var edge in a.Edges)
            {
                var splits = edge.LineSegmentSplit(b.Edges.ToArray()).Where(s => s != edge).ToArray();
                foreach (var split in splits.Where(s => b.PointIsOn(s.Center))) { output.Add(split); }
            }

            foreach (var edge in b.Edges)
            {
                var splits = edge.LineSegmentSplit(a.Edges.ToArray()).Where(s => s != edge).ToArray();
                foreach (var split in splits.Where(s => a.PointIsOn(s.Center))) { output.Add(split); }
            }

            foreach (var edge in a.Edges.Where(e => !b.Edges.Any(ee => e == ee)))
            {
                if (b.PointIsOn(edge.Start) && b.PointIsOn(edge.End)) { output.Add(edge); }
            }

            foreach (var edge in b.Edges.Where(e => !a.Edges.Any(ee => e == ee)))
            {
                if (a.PointIsOn(edge.Start) && a.PointIsOn(edge.End)) { output.Add(edge); }
            }

            foreach (var element in output.DistinctBy(l => l)) { yield return element; }

        }

        public LineSegment3DQ LineSegmentIntersection(Line3DQ line)
        {
            Point3DQ ab = Line3DQ.PointIntersection(EdgeAB, line);
            Point3DQ bc = Line3DQ.PointIntersection(EdgeBC, line);
            Point3DQ ca = Line3DQ.PointIntersection(EdgeCA, line);

            if (ab is null && bc is not null && ca is not null) { return ReturnLineSegment(new LineSegment3DQ(bc, ca)); }//Check that these points lie within edge segment.
            if (bc is null && ab is not null && ca is not null) { return ReturnLineSegment(new LineSegment3DQ(ab, ca)); }
            if (ca is null && ab is not null && bc is not null) { return ReturnLineSegment(new LineSegment3DQ(ab, bc)); }

            if (ab is not null && bc is null && ca is null) { return ReturnLineSegment(new LineSegment3DQ(C, ab)); }
            if (ab is null && bc is not null && ca is null) { return ReturnLineSegment(new LineSegment3DQ(A, bc)); }
            if (ab is null && bc is null && ca is not null) { return ReturnLineSegment(new LineSegment3DQ(B, ca)); }
            if (ab is not null && bc is not null && ca is not null)
            {
                if (ab == A || ca == A) { return ReturnLineSegment(new LineSegment3DQ(A, bc)); }
                if (ab == B || bc == B) { return ReturnLineSegment(new LineSegment3DQ(B, ca)); }
                if (bc == C || ca == C) { return ReturnLineSegment(new LineSegment3DQ(C, ab)); }
                Console.WriteLine($"Line segment intersection error.");
            }

            return null;
        }

        private LineSegment3DQ ReturnLineSegment(LineSegment3DQ segment)
        {
            return segment is not null && !segment.IsDegenerate ? segment : null;
        }

        public LineSegment3DQ LineSegmentIntersection(LineSegment3DQ segment)
        {
            var line = Plane.Projection(new Line3DQ(segment.Start, segment.Vector.Direction));
            var match = LineSegmentIntersection(line);
            if (match is null) { return null; }
            return LineSegment3DQ.Intersection(match, segment);
        }

        public static bool Overlaps(Triangle3DQ a, Triangle3DQ b, double error = Quadruple.ProximityError)
        {
            if (!AreCoplanar(a, b, error)) { return false; }

            var intersections = LineSegmentIntersections(a, b, error);

            return intersections.Any();
        }
    }
}
