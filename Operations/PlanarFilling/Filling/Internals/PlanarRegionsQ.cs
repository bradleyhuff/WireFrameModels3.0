using BaseObjects.Math;
using BasicObjects.GeometricObjects;
using Collections.Buckets;
using Operations.Intermesh.Basics;
using Operations.Regions;
using Double = BasicObjects.Math.Double;

namespace Operations.PlanarFilling.Filling.Internals
{
    internal class PlanarRegionsQ<T>
    {
        private Quadruple _testSegmentLength = 0;
        private IEnumerable<PlanarSegmentQ<T>> _segments;
        private PlaneQ _plane;

        public PlanarRegionsQ(PlaneQ plane, Quadruple testSegmentLength)
        {
            _plane = plane;
            _testSegmentLength = testSegmentLength;
        }

        private BoxBucketQ<PlanarSegmentQ<T>> _bucket = null;

        private BoxBucketQ<PlanarSegmentQ<T>> Bucket
        {
            get
            {
                if (_bucket is null)
                {
                    _bucket = new BoxBucketQ<PlanarSegmentQ<T>>(_segments.ToArray());
                }
                return _bucket;
            }
        }

        public void Load(IEnumerable<PlanarSegmentQ<T>> segments)
        {
            _segments = segments;
            _bucket = null;
        }

        public bool CrossesInterior(PlanarSegmentQ<T> testSegment)
        {
            return RegionOfTestSegment(testSegment) == Region.Interior;
        }

        public bool IsAtBoundary(PlanarSegmentQ<T> testSegment)
        {
            return RegionOfTestSegment(testSegment) == Region.OnBoundary;
        }

        public bool CrossesInteriorOrAtBoundary(PlanarSegmentQ<T> testSegment)
        {
            var region = RegionOfTestSegment(testSegment);
            return region == Region.Interior || region == Region.OnBoundary;
        }

        private Region RegionOfTestSegment(PlanarSegmentQ<T> testSegment)
        {
            var testPoint = 0.5 * testSegment.Segment.Start + 0.5 * testSegment.Segment.End;
            return RegionOfProjectedPoint(testPoint);
        }

        public Region RegionOfProjectedPoint(Point3DQ point)
        {
            point = _plane.Projection(point);

            var xPlane = new PlaneQ(point, Vector3DQ.BasisX);
            var yPlane = new PlaneQ(point, Vector3DQ.BasisY);
            var zPlane = new PlaneQ(point, Vector3DQ.BasisZ);
            var crossX = PlaneQ.Cross(xPlane, _plane);
            var crossY = PlaneQ.Cross(yPlane, _plane);
            var crossZ = PlaneQ.Cross(zPlane, _plane);

            var sequence =  new (Quadruple Magnitude, PlaneQ Plane)[] { (crossX.Magnitude, xPlane), (crossY.Magnitude, yPlane), (crossZ.Magnitude, zPlane) };
            sequence = sequence.Where(o => o.Magnitude > 1e-9).OrderByDescending(o => o.Magnitude).ToArray();

            foreach (var direction in sequence)
            {
                var region = GetRegion(point, direction.Plane);
                if (region != Region.Indeterminant) { return region; }
            }
            Console.WriteLine($"Indeterminant point {point}");
            return Region.Indeterminant;
        }

        private Region GetRegion(Point3DQ point, PlaneQ directionPlane)
        {
            var line = PlaneQ.Intersection(directionPlane, _plane);
            var testSegment = new PlanarSegmentQ<T>(point + -_testSegmentLength * line.Vector.Direction, point + _testSegmentLength * line.Vector.Direction);
            var matches = GetNonLinkingSegments(Bucket.Fetch(testSegment), testSegment).ToArray();
            if (IsOnBoundary(point, matches)) { return Region.OnBoundary; }
            var checkingPoints = GetCheckingPoints(line, matches).ToArray();
            return ManifoldQ.GetRegion(point, checkingPoints);
        }

        private IEnumerable<PlanarSegmentQ<T>> GetNonLinkingSegments(IEnumerable<PlanarSegmentQ<T>> matches, PlanarSegmentQ<T> segment)
        {
            return matches.Where(n => LineSegment3DQ.IsNonLinking(n.Segment, segment.Segment));
        }

        private bool IsOnBoundary(Point3DQ point, IEnumerable<PlanarSegmentQ<T>> matches)
        {
            foreach (var match in matches)
            {
                if (match.Segment.PointIsOnSegment(point, GapConstants.Proximity)) { return true; }
            }
            return false;
        }

        private IEnumerable<Point3DQ> GetCheckingPoints(Line3DQ test, IEnumerable<PlanarSegmentQ<T>> matches)
        {
            SeparateSegments(test, matches, out List<PlanarSegmentQ<T>> links, out List<PlanarSegmentQ<T>> collinears);

            var checkingPoints = GetIntersections(test, links).ToArray();// regular point by point checking

            var groups = BuildCollinearGroups(collinears, links);
            if (!groups.Any()) { return checkingPoints; }
            var applicableGroups = groups.Where(g => g.IsApplicable()).ToArray();
            checkingPoints = checkingPoints.Where(c => !groups.Any(g => g.Segment.PointIsOnSegment(c))).ToArray();
            checkingPoints = checkingPoints.Concat(applicableGroups.Select(ag => ag.GetApplicablePoint())).ToArray();
            return checkingPoints;
        }

        private void SeparateSegments(Line3DQ test, IEnumerable<PlanarSegmentQ<T>> matches, out List<PlanarSegmentQ<T>> links, out List<PlanarSegmentQ<T>> collinears)
        {
            links = new List<PlanarSegmentQ<T>>();
            collinears = new List<PlanarSegmentQ<T>>();
            foreach (var match in matches)
            {
                if (test.SegmentIsOnLine(match.Segment)) { collinears.Add(match); }
                else
                {
                    links.Add(match);
                }
            }
        }

        private IEnumerable<Point3DQ> GetIntersections(Line3DQ test, IEnumerable<PlanarSegmentQ<T>> links)
        {
            foreach (var link in links)
            {
                var intersection = Line3DQ.PointIntersectionOpen(link.Segment, test);
                if (intersection is null) { continue; }
                yield return intersection;
            }

            var rays = GetTouchingRays(test, links).ToArray();

            var groups = rays.GroupBy(r => r.Point).Where(g => g.Count() == 2).ToArray();

            foreach(var group in groups)
            {
                var testRays = group.ToArray();
                var testPoints = testRays.Select(r => r.Point + r.Normal).ToArray();
                var testSegment = new LineSegment3DQ(testPoints[0], testPoints[1]);

                var intersection = Line3DQ.PointIntersection(testSegment, test);
                if(intersection is not null)
                {
                    yield return group.Key;
                }
            }
        }

        private IEnumerable<Ray3DQ> GetTouchingRays(Line3DQ test, IEnumerable<PlanarSegmentQ<T>> links)
        {
            foreach(var link in links)
            {
                if (test.PointIsOnLine(link.Segment.Start) && !test.PointIsOnLine(link.Segment.End)) 
                {
                    yield return new Ray3DQ(link.Segment.Start, (link.Segment.End - link.Segment.Start).Direction);
                }
                if (test.PointIsOnLine(link.Segment.End) && !test.PointIsOnLine(link.Segment.Start))
                {
                    yield return new Ray3DQ(link.Segment.End, (link.Segment.Start - link.Segment.End).Direction);
                }
            }
        }

        private List<CollinearGroupQ<T>> BuildCollinearGroups(IEnumerable<PlanarSegmentQ<T>> collinears, IEnumerable<PlanarSegmentQ<T>> links)
        {
            List<CollinearGroupQ<T>> groups = new List<CollinearGroupQ<T>>();
            var nonLinkedCollinears = collinears.ToList();

            while (nonLinkedCollinears.Any())
            {
                var group = new CollinearGroupQ<T>(_plane);
                var groupAdded = false;
                do
                {
                    groupAdded = false;
                    foreach (var collinear in collinears)
                    {
                        if (group.AddCollinear(collinear)) { nonLinkedCollinears.Remove(collinear); groupAdded = true; }
                    }
                    collinears = nonLinkedCollinears.ToList();
                } while (groupAdded);
                if (group.HasElements) { groups.Add(group); }
            }

            foreach (var group in groups)
            {
                foreach (var link in links)
                {
                    group.AddLink(link);
                }
            }
            return groups;
        }

        public bool HasIntersection(PlanarSegmentQ<T> testSegment)
        {
            var nonLinkingSegments = GetNonLinkingSegments(Bucket.Fetch(testSegment), testSegment);
            var intersectionDistances = nonLinkingSegments.Select(m => new
            {
                Distance = Point3DQ.Distance(testSegment.Segment.Start, LineSegment3DQ.PointIntersection(m.Segment, testSegment.Segment))
            }).Where(d => Quadruple.IsValid(d.Distance) && d.Distance > GapConstants.Proximity);
            return intersectionDistances.Any();
        }

        public PlanarSegmentQ<T> GetNearestIntersectingSegment(PlanarSegmentQ<T> testSegment)
        {
            var nonLinkingSegments = GetNonLinkingSegments(Bucket.Fetch(testSegment), testSegment);

            var intersectionDistances = nonLinkingSegments.Select(m => new
            {
                Segment = m,
                Distance = Point3DQ.Distance(testSegment.Segment.Start, LineSegment3DQ.PointIntersection(m.Segment, testSegment.Segment))
            }).Where(d => Quadruple.IsValid(d.Distance) && d.Distance > GapConstants.Proximity);

            if (!intersectionDistances.Any()) { return null; }

            var minDistance = intersectionDistances.Min(d => d.Distance);

            return intersectionDistances.FirstOrDefault(d => d.Distance == minDistance)?.Segment;
        }
    }
}
