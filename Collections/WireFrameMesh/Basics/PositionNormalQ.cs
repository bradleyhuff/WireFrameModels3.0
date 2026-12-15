using Collections.Buckets.Interfaces;
using BasicObjects.GeometricObjects;
using M = BasicObjects.Math;
using Collections.Buckets;
using Collections.WireFrameMesh.Interfaces;

namespace Collections.WireFrameMesh.Basics
{
    public class PositionNormalQ : IBoxQ, IId
    {
        private static int _id = 0;
        private static object lockObject = new object();

        internal PositionNormalQ(Point3DQ position, Vector3DQ normal, IWireFrameMeshInternalQ mesh)
        {
            _position = position;
            _normal = normal;
            Mesh = mesh;
            lock (lockObject)
            {
                Id = _id++;
            }
        }

        public int Id { get; }
        internal IWireFrameMeshInternalQ Mesh { get; }
        public PositionQ? PositionObject { get; private set; }

        internal List<PositionTriangleQ> _triangles { get; } = new List<PositionTriangleQ>();

        public IReadOnlyList<PositionTriangleQ> Triangles
        {
            get { return _triangles; }
        }
        private Rectangle3DQ _box;
        public Rectangle3DQ Box
        {
            get
            {
                if (PositionObject is null) {
                    if(_box is null)
                    {
                        _box = new Rectangle3DQ(_position, BoxBucket.MARGINS);
                    }
                    return _box; 
                }
                return PositionObject.Box;
            }
        }

        private Point3DQ _position;
        private Vector3DQ _normal;

        public Point3DQ Position
        {
            get 
            {
                if (PositionObject is not null) { return PositionObject.Point; }
                return _position;
            }
            set
            {
                if (PositionObject is not null) { PositionObject.Point = value; }
                _position = value;
                _box = null;
            }
        }

        public Vector3DQ Normal
        {
            get { return _normal; }
            set { _normal = value; }
        }

        public static Ray3DQ GetRay(PositionNormalQ element)
        {
            return new Ray3DQ(element.Position, element.Normal);
        }

        internal void LinkPosition(PositionQ positionObject)
        {
            DelinkPosition();
            PositionObject = positionObject;
            PositionObject._positionNormals.Add(this);
        }

        internal void DelinkPosition()
        {
            if(PositionObject is null) { return; }
            PositionObject._positionNormals.Remove(this);
            PositionObject = null;
        }

        public override int GetHashCode()
        {
            return Id;
        }
        public override bool Equals(object? obj)
        {
            if (obj == null || obj is not PositionNormalQ) { return false; }
            PositionNormalQ compare = (PositionNormalQ)obj;
            return Id == compare.Id;
        }

        public void MergeFrom(PositionNormalQ other)
        {
            var triangles = other.PositionObject.Triangles;

            foreach (var triangle in triangles)
            {
                Mesh.AddTriangle(
                    triangle.A.Id == other.Id ? this : triangle.A,
                    triangle.B.Id == other.Id ? this : triangle.B,
                    triangle.C.Id == other.Id ? this : triangle.C,
                    triangle.Trace, triangle.Tag);
            }

            Mesh.RemoveAllTriangles(triangles);
        }
    }
}
