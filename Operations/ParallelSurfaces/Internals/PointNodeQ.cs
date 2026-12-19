using BasicObjects.GeometricObjects;
using Collections.Buckets.Interfaces;

namespace Operations.ParallelSurfaces.Internals
{
    public class PointNodeQ : IBoxQ
    {
        private static int _id = 0;
        private static object lockObject = new object();

        public PointNodeQ(Point3DQ point)
        {
            Point = point;
            lock (lockObject)
            {
                Id = _id++;
            }
        }

        public int Id { get; }
        public Point3DQ Point { get; }

        private Rectangle3DQ _box = null;
        public Rectangle3DQ Box
        {
            get
            {
                if (_box is null)
                {
                    _box = Point.Margin(1e-6);
                }
                return _box;
            }
        }
    }
}
