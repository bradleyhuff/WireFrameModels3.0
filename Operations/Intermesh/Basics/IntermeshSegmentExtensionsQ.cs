using BaseObjects;
using BasicObjects.GeometricObjects;
using BasicObjects.MathExtensions;
using BaseObjects.Math;

namespace Operations.Intermesh.Basics
{
    internal static class IntermeshSegmentExtensionsQ
    {
        public static bool IsNearParallel((IntermeshSegmentQ, IntermeshSegmentQ) p)
        {
            return IsNearParallel(p.Item1, p.Item2);
        }
        public static bool IsNearParallel(IntermeshSegmentQ a, IntermeshSegmentQ b)
        {
            if (a is null || b is null) { return false; }
            if (a.Id == b.Id) { return false; }
            if (a.Key == b.Key) { return false; }
            if (a.IsRemoved || b.IsRemoved) { return false; }
            if (Point3DQ.Distance(a.A.Point, b.A.Point) < GapConstantsQ.Resolver && Point3DQ.Distance(a.B.Point, b.B.Point) < GapConstantsQ.Resolver) { return true; }
            if (Point3DQ.Distance(a.A.Point, b.B.Point) < GapConstantsQ.Resolver && Point3DQ.Distance(a.B.Point, b.A.Point) < GapConstantsQ.Resolver) { return true; }
            return false;
        }

        public static bool IsNearInLineParallel((IntermeshSegmentQ, IntermeshSegmentQ) p)
        {
            return IsNearInLineParallel(p.Item1, p.Item2);
        }

        public static bool IsNearInLineParallel(IntermeshSegmentQ a, IntermeshSegmentQ b)
        {
            if (a is null || b is null) { return false; }
            if (a.Id == b.Id) { return false; }

            int matchingPoints = a.Points.IntersectBy(b.Points.Select(p => p.Id), p => p.Id).Count();
            int collinearPoints = 2 - matchingPoints;

            if (collinearPoints <= 0) { return true; }

            var distancesToA = b.Points.Select(p => (a.Segment.ProjectionWithIn(p.Point), p.Point))
                .Where(p => p.Item1 is not null).Select(d => Point3DQ.Distance(d.Item1, d.Item2));
            var distancesToB = a.Points.Select(p => (b.Segment.ProjectionWithIn(p.Point), p.Point))
                .Where(p => p.Item1 is not null).Select(d => Point3DQ.Distance(d.Item1, d.Item2));

            var distances = distancesToA;
            if (distances.Count() < collinearPoints) { distances = distancesToB; }
            if (distances.Count() < collinearPoints) { return false; }

            return distances.All(d => d < GapConstantsQ.Resolver);
        }

        public static bool IsCross((IntermeshSegmentQ, IntermeshSegmentQ) p)
        {
            return IsCross(p.Item1, p.Item2);
        }

        public static bool IsCross(IntermeshSegmentQ a, IntermeshSegmentQ b)
        {
            if (a is null || b is null) { return false; }
            if (a.Id == b.Id) { return false; }
            if (LineSegment3DQ.Distance(a.Segment, b.Segment) > GapConstantsQ.Resolver) { return false; }

            var lineA = a.Segment.LineExtension;
            var lineB = b.Segment.LineExtension;
            var distance1 = lineA.Distance(b.Segment.Start);
            var distance2 = lineA.Distance(b.Segment.End);
            var distance3 = lineB.Distance(a.Segment.Start);
            var distance4 = lineB.Distance(a.Segment.End);

            var maxDistanceA = Quadruple.Max(distance1, distance2);
            var maxDistanceB = Quadruple.Max(distance3, distance4);

            return Quadruple.Max(maxDistanceA, maxDistanceB) > GapConstantsQ.Resolver;
        }

        public static bool IsResolved((IntermeshSegmentQ, IntermeshSegmentQ) p)
        {
            return IsResolved(p.Item1, p.Item2);
        }

        public static bool IsResolved(IntermeshSegmentQ a, IntermeshSegmentQ b)
        {
            var pointsOfA = a.Capsules.SelectMany(c => c.Points).DistinctBy(p => p.Id).ToArray();
            var pointsOfB = b.Capsules.SelectMany(c => c.Points).DistinctBy(p => p.Id).ToArray();

            var sharedPoints = pointsOfA.IntersectBy(pointsOfB.Select(p => p.Id), p => p.Id);
            if (!sharedPoints.Any()) { return false; }

            if (pointsOfB.Any(p => IsANearbyPoint(p, a))) { return false; }
            if (pointsOfA.Any(p => IsANearbyPoint(p, b))) { return false; }
            return true;
        }

        private static bool IsANearbyPoint(IntermeshPointQ p, IntermeshSegmentQ segment)
        {
            foreach (var capsule in segment.Capsules)
            {
                if (p.Id == capsule.A.Id || p.Id == capsule.B.Id) { return false; }
            }

            return segment.Capsules.Any(c => c.Segment.Distance(p.Point) < GapConstantsQ.Resolver);
        }

        public static IEnumerable<IntermeshSegmentQ> NonAdjoining(this IEnumerable<IntermeshSegmentQ> input)
        {
            var previousPoints = new Dictionary<int, bool>();

            foreach (var element in input)
            {
                if (previousPoints.ContainsKey(element.A.Id)) { continue; }
                if (previousPoints.ContainsKey(element.B.Id)) { continue; }
                previousPoints[element.A.Id] = true;
                previousPoints[element.B.Id] = true;
                yield return element;
            }
        }

        public static (IntermeshPointQ A, IntermeshPointQ B, Quadruple Distance) ShortestLink((IntermeshSegmentQ, IntermeshSegmentQ) p)
        {
            var distance = Quadruple.MaxValue;
            IntermeshPointQ a = null;
            IntermeshPointQ b = null;

            var points1 = p.Item1.Capsules.Points();
            var points2 = p.Item2.Capsules.Points();

            foreach (var point1 in points1)
            {
                foreach (var point2 in points2)
                {
                    var distance2 = Point3DQ.Distance(point1.Point, point2.Point);
                    if (distance2 < distance)
                    {
                        distance = distance2;
                        a = point1;
                        b = point2;
                    }
                }
            }

            return (a, b, distance);
        }

        public static (Point3DQ, IntermeshCapsuleQ, IntermeshCapsuleQ, IntermeshSegmentQ, IntermeshSegmentQ) PointIntersection((IntermeshSegmentQ, IntermeshSegmentQ) pair)
        {
            foreach (var capsule1 in pair.Item1.Capsules)
            {
                foreach (var capsule2 in pair.Item2.Capsules)
                {
                    if (capsule1.Id == capsule2.Id) { continue; }
                    var intersection = LineSegment3DQ.PointIntersection(capsule1.Segment, capsule2.Segment, GapConstantsQ.Resolver);
                    if (intersection is not null)
                    {
                        return (intersection, capsule1, capsule2, pair.Item1, pair.Item2);
                    }
                }
            }
            return (null, null, null, pair.Item1, pair.Item2);
        }

        public static bool IsLinked(IntermeshSegmentQ a, IntermeshSegmentQ b)
        {
            if (a.A.Id == b.A.Id) { return true; }
            if (a.A.Id == b.B.Id) { return true; }
            if (a.B.Id == b.A.Id) { return true; }
            if (a.B.Id == b.B.Id) { return true; }
            return false;
        }

        public static IEnumerable<IntermeshSegmentQ> DivisionByCapsules(this IEnumerable<IntermeshSegmentQ> input)
        {
            foreach (var segment in input.Where(s => !s.IsRemoved))
            {
                if (segment.Capsules.Count == 1) { yield return segment; }
                foreach (var capsule in segment.Capsules)
                {
                    yield return new IntermeshSegmentQ(capsule);
                }
            }
        }

        public static IEnumerable<IntermeshSegmentQ> NonRepeating(this IEnumerable<IntermeshSegmentQ> input)
        {
            return input.GroupBy(g => g.Key, Combination2Comparer.Comparer).Select(l => l.First());
        }

        public static IEnumerable<IntermeshSegmentQ> NoSpurs(this IEnumerable<IntermeshSegmentQ> input)
        {
            while (true)
            {
                var pointCount = new GroupingDictionary<int, List<IntermeshSegmentQ>>(() => new List<IntermeshSegmentQ>());
                foreach (var element in input)
                {
                    pointCount[element.A.Id].Add(element);
                    pointCount[element.B.Id].Add(element);
                }

                var spurs = pointCount.Values.Where(v => v.Count == 1).Select(l => l.Single()).ToArray();

                if (!spurs.Any()) { return input; }

                input = input.Where(i => !spurs.Any(s => s.Id == i.Id)).ToArray();
            }
        }
        public static IEnumerable<IntermeshPointQ> Points(this IEnumerable<IntermeshSegmentQ> input)
        {
            return input.SelectMany(s => s.Points).DistinctBy(p => p.Id);
        }

        public static IEnumerable<IntermeshSegmentQ> Between(this IEnumerable<IntermeshSegmentQ> input, IntermeshSegmentQ segment)
        {
            var links = new GroupingDictionary<int, List<IntermeshSegmentQ>>(() => new List<IntermeshSegmentQ>());
            foreach (var element in input)
            {
                links[element.A.Id].Add(element);
                links[element.B.Id].Add(element);
            }

            int depth = 0;
            while (true)
            {
                depth++;
                var output = LinkToDepth(depth, links, segment);
                if (depth > input.Count() || output.Any())
                {
                    return output;
                }
            }
        }

        private static IEnumerable<IntermeshSegmentQ> LinkToDepth(int depth, GroupingDictionary<int, List<IntermeshSegmentQ>> links, IntermeshSegmentQ segment)
        {
            var chain = new List<(int Leader, IntermeshSegmentQ Link)>() { (Leader: segment.A.Id, Link: null) };
            var usedLinks = new Dictionary<int, bool>();

            while (true)
            {
                var chainEnd = chain.Last();
                var newLink = links[chainEnd.Leader].FirstOrDefault(l => !usedLinks.ContainsKey(l.Id));
                if (newLink is null || chain.Count > depth)
                {
                    chain.Remove(chainEnd);
                    if (chainEnd.Link is null) { break; }
                    continue;
                }
                var newLead = newLink.Points.Single(p => p.Id != chainEnd.Leader).Id;

                usedLinks[newLink.Id] = true;
                chain.Add((newLead, newLink));

                if (newLead == segment.B.Id) { return chain.Skip(1).Select(c => c.Link); }
            }
            return Enumerable.Empty<IntermeshSegmentQ>();
        }

        private static Dictionary<(int, int), IntermeshSegmentQ> segmentTable = new Dictionary<(int, int), IntermeshSegmentQ>();

        public static IntermeshSegmentQ Fetch(IntermeshPointQ a, IntermeshPointQ b)
        {
            if (!segmentTable.ContainsKey((a.Id, b.Id))) { segmentTable[(a.Id, b.Id)] = new IntermeshSegmentQ(a, b); }
            return segmentTable[(a.Id, b.Id)];
        }

        public static IntermeshSegmentQ Fetch(IntermeshCapsuleQ  c)
        {
            if (!segmentTable.ContainsKey((c.A.Id, c.B.Id))) { segmentTable[(c.A.Id, c.B.Id)] = new IntermeshSegmentQ(c); }
            return segmentTable[(c.A.Id, c.B.Id)];
        }
    }
}
