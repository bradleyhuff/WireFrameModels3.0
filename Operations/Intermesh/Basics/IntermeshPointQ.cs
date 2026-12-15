using BasicObjects.GeometricObjects;
using Collections.Buckets;
using Collections.Buckets.Interfaces;
using Collections.WireFrameMesh.Basics;

namespace Operations.Intermesh.Basics
{
    public class IntermeshPointQ : IBoxQ, IId
    {
        private static int _id = 0;
        private static object lockObject = new object();
        public IntermeshPointQ(Point3DQ point)
        {
            Point = point;
            lock (lockObject)
            {
                Id = _id++;
            }
        }

        public int Id { get; }
        public Point3DQ Point { get; }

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
        public override int GetHashCode()
        {
            return Id;
        }
    }
}
