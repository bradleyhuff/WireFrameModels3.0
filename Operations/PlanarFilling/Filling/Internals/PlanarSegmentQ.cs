using BasicObjects.GeometricObjects;
using Collections.Buckets;
using Collections.Buckets.Interfaces;

namespace Operations.PlanarFilling.Filling.Internals
{
    internal class PlanarSegmentQ<T> : IBoxQ
    {
        public PlanarSegmentQ(Point3DQ a, Point3DQ b, PlanarLoopQ<T> parentLoop = null)
        {
            Segment = new LineSegment3DQ(a, b);
            var box = Rectangle3DQ.Containing(a, b);
            Box = new Rectangle3DQ(box.MinPoint, box.MaxPoint + new Vector3DQ(BoxBucket.MARGINS, BoxBucket.MARGINS, BoxBucket.MARGINS));
            ParentLoop = parentLoop;
        }
        public PlanarLoopQ<T> ParentLoop { get; }
        public LineSegment3DQ Segment { get; private set; }
        public Rectangle3DQ Box { get; private set; }

        public static IEnumerable<PlanarSegmentQ<T>> GetLoop(PlanarLoopQ<T> parentLoop, Point3DQ[] points)
        {
            for (int i = 0; i < points.Length - 1; i++)
            {
                yield return new PlanarSegmentQ<T>(points[i], points[i + 1], parentLoop);
            }
            yield return new PlanarSegmentQ<T>(points[points.Length - 1], points[0], parentLoop);
        }
    }
}
