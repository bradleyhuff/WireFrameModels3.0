using BaseObjects.Math;
using BasicObjects.GeometricObjects;
using BasicObjects.MathExtensions;
using Collections.Buckets;

namespace Operations.Intermesh.Basics
{
    internal static class IntermeshPointExtensionsQ
    {
        public static void PointTransferFromTo(this BoxBucketQ<IntermeshSegmentQ> bucket, IntermeshPointQ from, IntermeshPointQ to, IntermeshSegmentQ containing = null)
        {
            if (from.Id == to.Id) { return; }

            var distance = Point3DQ.Distance(from.Point, to.Point);
            if (distance > GapConstantsQ.Resolver) { 
                BaseObjects.Console.WriteLine($"Long transfer {new Combination2(from.Id, to.Id)} {distance}", ConsoleColor.Yellow); }

            foreach (var removal in bucket.LinkingSegments(from))
            {
                removal.ReplaceStartAndEndWith(
                    from.ReplaceRemovalPoint(removal.A, to),
                    from.ReplaceRemovalPoint(removal.B, to));
            }

            if (containing is not null)
            {
                foreach (var segment in bucket.LinkingSegments(to))
                {
                    segment.AddRangeContacts(containing.Contacts);
                }
            }
            else
            {
                foreach (var segment in bucket.LinkingSegments(to))
                {
                    segment.AddRangeContacts(bucket.LinkingSegments(from));
                    segment.AddRangeContacts(bucket.LinkingSegments(to));
                }
            }
        }

        public static IntermeshPointQ NearestPoint(this IEnumerable<IntermeshPointQ> points, IntermeshPointQ point)
        {
            var distance = Quadruple.MaxValue;
            IntermeshPointQ nearestPoint = null;
            foreach (var p in points)
            {
                var distance2 = Point3DQ.Distance(point.Point, p.Point);
                if (distance2 < distance) { distance = distance2; nearestPoint = p; }
            }
            return nearestPoint;
        }

        public static IntermeshPointQ FarthestPoint(this IEnumerable<IntermeshPointQ> points, IntermeshPointQ point)
        {
            Quadruple distance = 0;
            IntermeshPointQ farthestPoint = null;
            foreach (var p in points)
            {
                var distance2 = Point3DQ.Distance(point.Point, p.Point);
                if (distance2 > distance) { distance = distance2; farthestPoint = p; }
            }
            return farthestPoint;
        }

        public static IEnumerable<IntermeshSegmentQ> LinkingSegments(this BoxBucketQ<IntermeshSegmentQ> bucket, IntermeshPointQ point)
        {
            return bucket.Fetch(point, 1e-5).Where(p => !p.IsRemoved && (p.A.Id == point.Id || p.B.Id == point.Id));
        }

        private static IntermeshPointQ ReplaceRemovalPoint(this IntermeshPointQ point, IntermeshPointQ removalPoint, IntermeshPointQ addPoint)
        {
            return point.Id == removalPoint.Id ? addPoint : removalPoint;
        }


        private static BoxBucketQ<IntermeshPointQ> bucket = new BoxBucketQ<IntermeshPointQ>();

        internal static IntermeshPointQ Fetch(Point3DQ point)
        {
            var match = bucket.Fetch(new Rectangle3DQ(point, BoxBucketQ.MARGINS));
            var found = match.Where(m => Point3DQ.AreEqual(m.Point, point, 1e-15)).MinBy(p => Point3DQ.Distance(p.Point, point));
            if (found is not null)
            {
                return found;
            }
            var intermeshPoint = new IntermeshPointQ(point);
            bucket.Add(intermeshPoint);
            return intermeshPoint;
        }
    }
}
