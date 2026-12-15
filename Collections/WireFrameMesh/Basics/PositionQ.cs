using Collections.Buckets.Interfaces;
using BasicObjects.GeometricObjects;
using Collections.Buckets;
namespace Collections.WireFrameMesh.Basics
{
    public class PositionQ : IBoxQ
    {
        private static int _id = 0;
        private static object lockObject = new object();

        internal PositionQ(Point3DQ point)
        {
            _position = point;

            lock (lockObject)
            {
                Id = _id++;
            }
        }

        public int Id { get; }

        public override int GetHashCode()
        {
            return Id;
        }

        public override bool Equals(object? obj)
        {
            if (obj == null || obj is not PositionQ) { return false; }
            PositionQ compare = (PositionQ)obj;
            return Id == compare.Id;
        }

        private Point3DQ _position;
        private Rectangle3DQ _box;

        internal List<PositionNormalQ> _positionNormals { get; } = new List<PositionNormalQ>();

        public IReadOnlyList<PositionNormalQ> PositionNormals 
        {
            get { return _positionNormals; }
        }

        public IEnumerable<PositionTriangleQ> Triangles
        {
            get { return _positionNormals.SelectMany(p => p.Triangles); }
        }

        public int Cardinality
        {
            get { return _positionNormals.Count; }
        }

        public Point3DQ Point
        {
            get { return _position; }
            set
            {
                _position = value;
                _box = null;
            }
        }

        public Vector3DQ Normal
        {
            get
            {
                return Vector3DQ.Average(_positionNormals.Select(p => p.Normal));
            }
        }

        public Rectangle3DQ Box
        {
            get
            {
                if (_box is null && _position is not null)
                {
                    _box = new Rectangle3DQ(_position, BoxBucket.MARGINS);
                }
                return _box;
            }
        }

        internal bool Disabled { get; set; }
    }
}
