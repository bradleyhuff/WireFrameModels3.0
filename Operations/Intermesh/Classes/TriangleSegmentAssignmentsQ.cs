using BaseObjects;
using BasicObjects.GeometricObjects;
using BasicObjects.MathExtensions;
using Collections.Buckets;
using Operations.Basics;
using Operations.Intermesh.Basics;
using Operations.ParallelSurfaces.Internals;

namespace Operations.Intermesh.Classes
{
    internal static class TriangleSegmentAssignmentsQ
    {
        internal static void Action(IEnumerable<IntermeshTriangleQ> intermeshTriangles)
        {
            DateTime start = DateTime.Now;

            //Triangle perimeter assignments
            var segments  = new Combination2Dictionary<IntermeshSegmentQ>();
            var slots = new Combination2Dictionary<IntermeshEdgeSlotQ>();
            foreach (var triangle in intermeshTriangles)
            {
                var a = IntermeshPointExtensionsQ.Fetch(triangle.PositionTriangle.A.Position);
                var b = IntermeshPointExtensionsQ.Fetch(triangle.PositionTriangle.B.Position);
                var c = IntermeshPointExtensionsQ.Fetch(triangle.PositionTriangle.C.Position);

                triangle.AB = triangle.AB ?? FetchEdgeSlot(FetchSegment(a, b, segments), slots);
                triangle.BC = triangle.BC ?? FetchEdgeSlot(FetchSegment(b, c, segments), slots);
                triangle.CA = triangle.CA ?? FetchEdgeSlot(FetchSegment(c, a, segments), slots);
            }

            // Triangle intersection segment assignments
            foreach (var triangle in intermeshTriangles)
            {
                foreach (var set in triangle.GatheringSets)
                {
                    foreach (var intersection in set.Value.Intersections ?? new LineSegment3DQ[0])
                    {
                        var a = IntermeshPointExtensionsQ.Fetch(intersection.Start);
                        var b = IntermeshPointExtensionsQ.Fetch(intersection.End);

                        if (a.Id == b.Id) { continue; }
                        triangle.AddIntersectionSlot(FetchEdgeSlot(FetchSegment(a, b, segments), slots));
                    }
                }
            }
            var intersections = intermeshTriangles.SelectMany(t => t.GatheringSets.Select(i => i.Value)).Where(i => i is not null).SelectMany(i => i.Intersections).Count();
            ConsoleLog.WriteLine($"Intersections {intersections}");

            if (!Mode.ThreadedRun) ConsoleLog.WriteLine($"Triangle segment assignments. Elapsed time {(DateTime.Now - start).TotalSeconds} seconds.");
        }

        private static IntermeshEdgeSlotQ FetchEdgeSlot(IntermeshSegmentQ segment, Combination2Dictionary<IntermeshEdgeSlotQ> slots)
        {
            var key = segment.Key;
            if (!slots.ContainsKey(key)) { slots[key] = new IntermeshEdgeSlotQ(segment); }
            return slots[key];
        }

        private static IntermeshSegmentQ FetchSegment(IntermeshPointQ a, IntermeshPointQ b, Combination2Dictionary<IntermeshSegmentQ> segments)
        {
            var key = new Combination2(a.Id, b.Id);
            if (!segments.ContainsKey(key)) { segments[key] = new IntermeshSegmentQ(a, b); }
            return segments[key];
        }
    }
}
