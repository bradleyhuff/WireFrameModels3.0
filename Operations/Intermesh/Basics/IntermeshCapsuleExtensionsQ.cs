using BasicObjects.GeometricObjects;
using BaseObjects.Math;

namespace Operations.Intermesh.Basics
{
    internal static class IntermeshCapsuleExtensionsQ
    {
        public static IntermeshCapsuleQ Nearest(this IEnumerable<IntermeshCapsuleQ> line, IntermeshPointQ p)
        {
            IntermeshCapsuleQ output = null;
            Quadruple outSideDistance = Quadruple.MaxValue;

            foreach (var element in line)
            {
                var distance = element.Segment.OutsideDistance(p.Point);
                if (distance < outSideDistance)
                {
                    outSideDistance = distance;
                    output = element;
                }
            }

            return output;
        }

        public static bool IsNearParallel(IntermeshCapsuleQ a, IntermeshCapsuleQ b)
        {
            if (a is null || b is null) { return false; }
            if (a.Key == b.Key) { return false; }
            if (Point3DQ.Distance(a.A.Point, b.A.Point) < GapConstantsQ.Resolver && Point3DQ.Distance(a.B.Point, b.B.Point) < GapConstantsQ.Resolver) { return true; }
            if (Point3DQ.Distance(a.A.Point, b.B.Point) < GapConstantsQ.Resolver && Point3DQ.Distance(a.B.Point, b.A.Point) < GapConstantsQ.Resolver) { return true; }
            return false;
        }

        public static IEnumerable<IntermeshPointQ> Points(this IEnumerable<IntermeshCapsuleQ> capsules)
        {
            if (!capsules.Any()) { yield break; }

            yield return capsules.First().A;
            foreach (var capsule in capsules)
            {
                yield return capsule.B;
            }
        }

        public static bool CapsuleSplit(this IEnumerable<IntermeshSegmentQ> segments, IntermeshPointQ p)
        {
            var capsules = segments.SelectMany(s => s.Capsules);
            var split = capsules.GetCapsuleToSplit(p);
            if (split is not null)
            {
                var split1 = Fetch(split.A, p);
                var split2 = Fetch(p, split.B);

                if (capsules.Any(c => c.Id == split1.Id)) { return false; }
                if (capsules.Any(c => c.Id == split2.Id)) { return false; }

                bool replaced = false;
                foreach (var segment in segments)
                {
                    if (segment.CapsuleReplace(split, [split1, split2]))
                    {
                        replaced = true;
                    }
                }
                return replaced;
            }

            return false;
        }

        private static IntermeshCapsuleQ GetCapsuleToSplit(this IEnumerable<IntermeshCapsuleQ> capsules, IntermeshPointQ p)
        {
            return capsules.GetEligibleCapsuleToSplit(p).Nearest(p);
        }
        private static IEnumerable<IntermeshCapsuleQ> GetEligibleCapsuleToSplit(this IEnumerable<IntermeshCapsuleQ> capsules, IntermeshPointQ p)
        {
            foreach (var capsule in capsules.Where(c => c.A.Id != p.Id && c.B.Id != p.Id))
            {
                var projection = capsule.Segment.Projection(p.Point, GapConstantsQ.Resolver);
                if (projection is null) { continue; }
                var distance = Point3DQ.Distance(projection, p.Point);
                if (distance < GapConstantsQ.Resolver)
                {
                    yield return capsule;
                }
            }
        }

        private static Dictionary<(int, int), IntermeshCapsuleQ> segmentTable = new Dictionary<(int, int), IntermeshCapsuleQ>();

        public static IntermeshCapsuleQ Fetch(IntermeshPointQ a, IntermeshPointQ b)
        {
            if (!segmentTable.ContainsKey((a.Id, b.Id))) { segmentTable[(a.Id, b.Id)] = new IntermeshCapsuleQ(a, b); }
            return segmentTable[(a.Id, b.Id)];
        }

        public static IntermeshCapsuleQ Fetch(Point3DQ a, Point3DQ b)
        {
            return Fetch(IntermeshPointExtensionsQ.Fetch(a), IntermeshPointExtensionsQ.Fetch(b));
        }
    }
}
