using Collections.WireFrameMesh.Basics;
using Collections.WireFrameMesh.Interfaces;
using BasicObjects.GeometricObjects;
using Collections.Buckets;
using BaseObjects.Transformations.Interfaces;
using BasicObjects.MathExtensions;

namespace Collections.WireFrameMesh.BasicWireFrameMesh
{
    public class WireFrameMeshQ : PositionTriangleMeshQ, IWireFrameMeshQ, IWireFrameMeshInternalQ
    {
        private static int _id = 0;
        private static object lockObject = new object();
        internal WireFrameMeshQ() 
        {
            lock (lockObject)
            {
                Id = _id++;
            }
        }

        private bool _triangleWasRemoved = false;
        private bool _positionWasRemoved = false;
        private DisabledPositionsQ _positions = new DisabledPositionsQ(new List<PositionQ>());
        private DisabledPositionTrianglesQ _triangles = new DisabledPositionTrianglesQ(new List<PositionTriangleQ>());
        private Combination3Dictionary<PositionTriangleQ> _keys = new Combination3Dictionary<PositionTriangleQ>();
        private BoxBucketQ<PositionQ> _bucket = new BoxBucketQ<PositionQ>(Enumerable.Empty<PositionQ>());

        public int Id { get; }
        public int Tag { get; set; }

        private int _mark = 1;

        public void IncrementMark() { _mark++; }
        public int Mark { get { return _mark; } }

        public IReadOnlyList<PositionQ> Positions
        {
            get
            {
                return _positions.Get(ref _positionWasRemoved);
            }
        }

        public IReadOnlyList<PositionTriangleQ> Triangles { 
            get 
            {
                return _triangles.Get(ref _triangleWasRemoved);
            } 
        }

        public bool AddNewTriangle(PositionTriangleQ triangle)
        {
            if (_keys.ContainsKey(triangle.Key)) { return false; }
            _triangles.Get(ref _triangleWasRemoved).Add(triangle);
            _keys[triangle.Key] = triangle;
            return true;
        }

        public PositionNormalQ AddPoint(Point3DQ position)
        {
            return AddPoint(position, Vector3DQ.Zero);
        }
        public PositionNormalQ AddPoint(Point3DQ position, Vector3DQ normal)
        {
            var positionNormal = AddPointNoRow(position, normal);
            AddPoint(positionNormal);
            return positionNormal;
        }

        public PositionNormalQ AddPoint(Point3DQ position, Vector3DQ normal, ITransformQ transform)
        {
            return AddPoint(transform.Apply(position), transform.Apply(normal));
        }

        public PositionTriangleQ AddTriangle(Point3DQ a, Point3DQ b, Point3DQ c, string trace, int tag)
        {
            return AddTriangle(a, Vector3DQ.Zero, b, Vector3DQ.Zero, c, Vector3DQ.Zero, trace, tag);
        }

        public PositionTriangleQ AddTriangle(Ray3DQ a, Ray3DQ b, Ray3DQ c, string trace, int tag)
        {
            return AddTriangle(a.Point, a.Normal, b.Point, b.Normal, c.Point, c.Normal, trace, tag);
        }

        public PositionTriangleQ AddTriangle(Triangle3DQ triangle, string trace, int tag)
        {
            return AddTriangle(triangle.A, triangle.B, triangle.C, trace, tag);
        }

        public PositionTriangleQ AddTriangle(SurfaceTriangleQ triangle, string trace, int tag)
        {
            return AddTriangle(triangle.A, triangle.B, triangle.C, trace, tag);
        }

        public IEnumerable<PositionTriangleQ> AddRangeTriangles(IEnumerable<Triangle3DQ> triangles, string trace, int tag)
        {
            return AddRangeTrianglesIterate(triangles, trace, tag).ToArray();
        }

        public IEnumerable<PositionTriangleQ> AddRangeTriangles(IEnumerable<PositionTriangleQ> triangles, string trace, int tag)
        {
            return AddRangeTrianglesIterate(triangles.Select(PositionTriangleQ.GetSurfaceTriangle), trace, tag).ToArray();
        }

        private IEnumerable<PositionTriangleQ> AddRangeTrianglesIterate(IEnumerable<Triangle3DQ> triangles, string trace, int tag)
        {
            foreach (var triangle in triangles)
            {
                yield return AddTriangle(triangle, trace, tag);
            }
        }

        public IEnumerable<PositionTriangleQ> AddRangeTriangles(IEnumerable<SurfaceTriangleQ> triangles, string trace, int tag)
        {
            return AddRangeTrianglesIterate(triangles, trace, tag).ToArray();
        }

        private IEnumerable<PositionTriangleQ> AddRangeTrianglesIterate(IEnumerable<SurfaceTriangleQ> triangles, string trace, int tag)
        {
            foreach (var triangle in triangles)
            {
                yield return AddTriangle(triangle, trace, tag);
            }
        }

        public PositionTriangleQ AddTriangle(PositionNormalQ a, PositionNormalQ b, PositionNormalQ c, string trace, int tag)
        {
            return new PositionTriangleQ(a, b, c, trace, tag);
        }

        public PositionTriangleQ AddTriangle(Point3DQ a, Vector3DQ aN, Point3DQ b, Vector3DQ bN, Point3DQ c, Vector3DQ cN, string trace, int tag)
        {
            var aa = AddPointNoRow(a, aN);
            var bb = AddPointNoRow(b, bN);
            var cc = AddPointNoRow(c, cN);
            return new PositionTriangleQ(aa, bb, cc, trace, tag);
        }

        public bool RemoveTriangle(Point3DQ a, Point3DQ b, Point3DQ c)
        {
            var aa = _bucket.Fetch(new Rectangle3DQ(a, BoxBucket.MARGINS)).SingleOrDefault(p => !p.Disabled && p.Point == a);
            var bb = _bucket.Fetch(new Rectangle3DQ(b, BoxBucket.MARGINS)).SingleOrDefault(p => !p.Disabled && p.Point == b);
            var cc = _bucket.Fetch(new Rectangle3DQ(c, BoxBucket.MARGINS)).SingleOrDefault(p => !p.Disabled && p.Point == c);

            if (aa is null || bb is null || cc is null) { return false; }
            var key = new Combination3(aa.Id, bb.Id, cc.Id);
            if (!_keys.ContainsKey(key)) { return false; }
            var removalTriangle = _keys[key];
            RemoveTriangle(removalTriangle);
            return true;
        }

        public bool RemoveTriangle(PositionNormalQ a, PositionNormalQ b, PositionNormalQ c)
        {
            var aa = a.PositionObject;
            var bb = b.PositionObject;
            var cc = c.PositionObject;
            var key = new Combination3(aa.Id, bb.Id, cc.Id);
            if (!_keys.ContainsKey(key)) { return false; }
            var removalTriangle = _keys[key];
            RemoveTriangle(removalTriangle);
            return true;
        }

        public bool RemoveTriangle(PositionTriangleQ removalTriangle)
        {
            var result = _keys.Remove(removalTriangle.Key);
            if (!result) { 
                return false; 
            }
            var aa = removalTriangle.A.PositionObject;
            var bb = removalTriangle.B.PositionObject;
            var cc = removalTriangle.C.PositionObject;

            removalTriangle.DelinkPositionNormals();
            _triangleWasRemoved = true;
            if (!removalTriangle.A._triangles.Any()) { removalTriangle.A.DelinkPosition(); }
            if (!removalTriangle.B._triangles.Any()) { removalTriangle.B.DelinkPosition(); }
            if (!removalTriangle.C._triangles.Any()) { removalTriangle.C.DelinkPosition(); }

            if (!aa.PositionNormals.Any())
            {
                aa.Disabled = true;
                _positionWasRemoved = true;
            }
            if (!bb.PositionNormals.Any())
            {
                bb.Disabled = true;
                _positionWasRemoved = true;
            }
            if (!cc.PositionNormals.Any())
            {
                cc.Disabled = true;
                _positionWasRemoved = true;
            }
            return true;
        }

        public int RemoveAllTriangles(IEnumerable<PositionTriangleQ> removalTriangles)
        {
            int count = 0;
            foreach(var triangle in removalTriangles.ToArray())
            {
                count += RemoveTriangle(triangle)? 1: 0;
            }
            return count;
        }

        private PositionNormalQ AddPointNoRow(Point3DQ position, Vector3DQ normal)
        {
            var positionObject = _bucket.Fetch(new Rectangle3DQ(position, BoxBucket.MARGINS)).Where(p => p.Point == position).MinBy(p => Point3DQ.Distance(p.Point, position));
            if (positionObject is null)
            {
                var positionNormal = new PositionNormalQ(position, normal, this);
                positionObject = new PositionQ(position);
                positionNormal.LinkPosition(positionObject);
                _bucket.Add(positionObject);
                _positions.Get(ref _positionWasRemoved).Add(positionObject);
                return positionNormal;
            }

            if (positionObject.Disabled)
            {
                _positions.Get(ref _positionWasRemoved).Add(positionObject);
                positionObject.Disabled = false;
            }

            var existingPositionNormal = positionObject.PositionNormals.FirstOrDefault(pn => Vector3DQ.AreParallel(pn.Normal, normal));
            if (existingPositionNormal is not null) { return existingPositionNormal; }
            {
                var positionNormal = new PositionNormalQ(position, normal, this);
                positionNormal.LinkPosition(positionObject);
                return positionNormal;
            }
        }

        private PositionNormalQ CloneAddOrExisting(PositionNormalQ positionNormal)
        {
            var positionObject = _bucket.Fetch(positionNormal).SingleOrDefault(p => p.Point == positionNormal.Position);
            if (positionObject is null)
            {
                var clone = new PositionNormalQ(positionNormal.Position, positionNormal.Normal, this);
                positionObject = new PositionQ(positionNormal.Position);
                clone.LinkPosition(positionObject);
                _bucket.Add(positionObject);
                _positions.Get(ref _positionWasRemoved).Add(positionObject);
                return clone;
            }

            if (positionObject.Disabled)
            {               
                _positions.Get(ref _positionWasRemoved).Add(positionObject);
                positionObject.Disabled = false;
            }

            var existingPositionNormal = positionObject.PositionNormals.SingleOrDefault(pn => Vector3DQ.AreParallel(pn.Normal, positionNormal.Normal));
            if (existingPositionNormal is not null) { return existingPositionNormal; }
            {
                var clone = new PositionNormalQ(positionNormal.Position, positionNormal.Normal, this);
                clone.LinkPosition(positionObject);
                return clone;
            }
        }

        public IEnumerable<PositionTriangleQ> AddGrid(IWireFrameMeshQ inputMesh)
        {
            EndGrid();

            Dictionary<int, Element> mapping = new Dictionary<int, Element>();
            var output = new List<PositionTriangleQ>();

            foreach (var position in inputMesh.Positions)
            {
                foreach (var positionNormal in position.PositionNormals)
                {
                    foreach (var triangle in positionNormal.Triangles)
                    {
                        if (!mapping.ContainsKey(triangle.Id)) { mapping[triangle.Id] = new Element(); }
                        var element = mapping[triangle.Id];
                        element.PositionNormals.Add(CloneAddOrExisting(positionNormal));
                        element.Trace = triangle.Trace;
                        element.Tag = triangle.Tag;
                    }
                }
            }
            foreach (var element in mapping.Values.Where(v => v.PositionNormals.Count == 3))
            {
                output.Add(new PositionTriangleQ(element.PositionNormals[0], element.PositionNormals[1], element.PositionNormals[2], element.Trace, element.Tag));
            }
            EndGrid();
            return output;
        }
        public void AddGrids(IEnumerable<IWireFrameMeshQ> grids)
        {
            foreach (var grid in grids)
            {
                AddGrid(grid);
            }
        }
        private class Element
        {
            public List<PositionNormalQ> PositionNormals { get; set; } = new List<PositionNormalQ>(3);
            public string Trace { get; set; }
            public int Tag { get; set; }
        }

        public IWireFrameMeshQ Clone()
        {
            var clone = new WireFrameMeshQ();

            Dictionary<int, Element> mapping = new Dictionary<int, Element>();

            foreach (var position in Positions)
            {
                foreach (var positionNormal in position.PositionNormals)
                {
                    foreach (var triangle in positionNormal.Triangles)
                    {
                        if (!mapping.ContainsKey(triangle.Id)) { mapping[triangle.Id] = new Element(); }
                        var element = mapping[triangle.Id];
                        element.PositionNormals.Add(clone.CloneAddOrExisting(positionNormal));
                        element.Trace = triangle.Trace;
                        element.Tag = triangle.Tag;
                    }
                }
            }

            foreach (var element in mapping.Where(v => v.Value.PositionNormals.Count == 3))
            {
                new PositionTriangleQ(element.Value.PositionNormals[0], element.Value.PositionNormals[1], element.Value.PositionNormals[2], element.Value.Trace, element.Value.Tag);
            }

            return clone;
        }

        public IEnumerable<IWireFrameMeshQ> Clones(int number)
        {
            var clones = new IWireFrameMeshQ[number];

            for (int i = 0; i < number; i++)
            {
                clones[i] = Clone();
            }

            return clones;
        }

        public void Apply(ITransformQ transform)
        {
            foreach (var position in Positions)
            {
                position.Point = transform.Apply(position.Point);
                foreach (var positionNormal in position.PositionNormals)
                {
                    positionNormal.Normal = transform.Apply(positionNormal.Normal);
                }
            }
            _bucket = new BoxBucketQ<PositionQ>(Positions);
        }

        public IWireFrameMeshQ Clone(ITransformQ transform)
        {
            var clone = Clone();
            clone.Apply(transform);
            return clone;
        }

        //public void Transformation(Func<Point3D, Point3D> pointTransform, Func<Vector3D, Vector3D> normalTransform)
        //{
        //    foreach (var position in Positions)
        //    {
        //        position.Point = pointTransform(position.Point);
        //        foreach (var positionNormal in position.PositionNormals)
        //        {
        //            positionNormal.Normal = normalTransform(positionNormal.Normal);
        //        }

        //        //var point = position.Point;
        //        //var pointT = pointTransform(position.Point);
        //        //position.Point = pointT;
        //        //foreach (var positionNormal in position.PositionNormals)
        //        //{
        //        //    var pointOffsetT = transform(position.Point + positionNormal.Normal);
        //        //    positionNormal.Normal = (pointOffsetT - pointT).Direction;
        //        //}
        //        //position.Point = pointT;
        //    }
        //    //foreach (var positionNormal in Positions.SelectMany(p => p.PositionNormals))
        //    //{
        //    //    var triangles = positionNormal.Triangles;
        //    //    var angles = triangles.Select(t => t.Triangle.AngleAtPoint(positionNormal.Position)).ToArray();
        //    //    double totalAngle = angles.Sum();
        //    //    var weights = angles.Select(a => a / totalAngle).ToArray();
        //    //    var normals = triangles.Select(t => t.Triangle.Normal).ToArray();
        //    //    Vector3D weightedSum = Vector3D.Zero;
        //    //    for (int i = 0; i < weights.Length; i++)
        //    //    {
        //    //        weightedSum += weights[i] * normals[i];
        //    //    }
        //    //    //var sum = Vector3D.Average(normals);
        //    //    positionNormal.Normal = weightedSum.Direction;
        //    //}
        //    _bucket = new BoxBucket<Position>(Positions);
        //}

        public IWireFrameMeshQ CreateNewInstance()
        {
            return new WireFrameMeshQ();
        }

        public static IWireFrameMeshQ Create()
        {
            return new WireFrameMeshQ();
        }

    }
}
