using BasicObjects.GeometricObjects;
using Collections.Buckets.Interfaces;
using Collections.Buckets;

namespace Operations.ParallelSurfaces.Internals
{
    internal class SurfacePointNodeQ : IBoxQ
    {
        public SurfacePointNodeQ(Point3DQ point, int circuit, int index)
        {
            Point = point;
            Circuit = circuit;
            Index = index;
        }

        public Point3DQ Point { get; }
        public int Circuit { get; }
        public int Index { get; }

        private Rectangle3DQ _box;
        public Rectangle3DQ Box
        {
            get
            {
                if (_box is null && Point is not null)
                {
                    _box = new Rectangle3DQ(Point, BoxBucket.MARGINS);
                }
                return _box;
            }
        }
    }
}
