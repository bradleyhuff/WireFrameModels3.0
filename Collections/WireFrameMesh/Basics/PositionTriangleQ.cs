using Collections.Buckets.Interfaces;
using BasicObjects.GeometricObjects;
using Collections.Buckets;
using Collections.WireFrameMesh.Interfaces;
using BasicObjects.MathExtensions;

namespace Collections.WireFrameMesh.Basics
{
    public class PositionTriangleQ : IBoxQ, ITriangleQ
    {
        private static int _id = 0;
        private static object lockObject = new object();
        internal PositionTriangleQ(PositionNormalQ a, PositionNormalQ b, PositionNormalQ c)
        {
            A = a;
            B = b;
            C = c;
            Key = new Combination3(a.PositionObject.Id, b.PositionObject.Id, c.PositionObject.Id);
            SurfaceKey = new Combination3(a.Id, b.Id, c.Id);
            lock (lockObject)
            {
                Id = _id++;
            }
            ParentGrid = A.Mesh.Id;
            if (a.Position == b.Position || a.Position == c.Position || b.Position == c.Position) { return; }
            if (!A.Mesh.AddNewTriangle(this)) { return; }
            A._triangles.Add(this);
            B._triangles.Add(this);
            C._triangles.Add(this);
            }
        internal PositionTriangleQ(PositionNormalQ a, PositionNormalQ b, PositionNormalQ c, string trace, int tag) : this(a, b, c)
        {
            Trace = trace;
            Tag = tag;
        }

        public int Id { get; }
        public string Trace { get; set; }
        public int Tag { get; set; }

        public int ParentGrid { get; private set; }

        public void GridClearMarks()
        {
            A.Mesh.IncrementMark();
        }

        private int _mark = 0;
        public void Mark()
        {
            _mark = A.Mesh.Mark;
        }
        public void ClearMark()
        {
            _mark--;
        }
        public bool IsMarked { get { return _mark == A.Mesh.Mark; } }

        public Combination3 Key { get; }
        public Combination3 SurfaceKey { get; }

        public override int GetHashCode()
        {
            return Id;
        }

        public override bool Equals(object? obj)
        {
            if (obj == null || obj is not PositionTriangleQ) { return false; }
            PositionTriangleQ compare = (PositionTriangleQ)obj;
            return Id == compare.Id;
        }

        public PositionNormalQ A { get; private set; }
        public PositionNormalQ B { get; private set; }
        public PositionNormalQ C { get; private set; }

        public bool IsFolded
        {
            get
            {
                if (Vector3DQ.Dot(A.Normal, B.Normal) < 0) return true;
                if (Vector3DQ.Dot(A.Normal, C.Normal) < 0) return true;
                if (Vector3DQ.Dot(B.Normal, C.Normal) < 0) return true;

                return false;
            }
        }

        public IEnumerable<PositionEdgeQ> Edges
        {
            get
            {
                yield return new PositionEdgeQ(A, B, this, PositionEdgeQ.EdgeType.AB);
                yield return new PositionEdgeQ(B, C, this, PositionEdgeQ.EdgeType.BC);
                yield return new PositionEdgeQ(C, A, this, PositionEdgeQ.EdgeType.CA);
            }
        }

        public IEnumerable<PositionEdgeQ> OpenEdges
        {
            get
            {
                if (!ABadjacents.Any()) yield return new PositionEdgeQ(A, B, this, PositionEdgeQ.EdgeType.AB);
                if (!BCadjacents.Any()) yield return new PositionEdgeQ(B, C, this, PositionEdgeQ.EdgeType.BC);
                if (!CAadjacents.Any()) yield return new PositionEdgeQ(C, A, this, PositionEdgeQ.EdgeType.CA);
            }
        }

        public IEnumerable<PositionEdgeQ> ClosedEdges
        {
            get
            {
                if (ABadjacents.Any()) yield return new PositionEdgeQ(A, B, this, PositionEdgeQ.EdgeType.AB);
                if (BCadjacents.Any()) yield return new PositionEdgeQ(B, C, this, PositionEdgeQ.EdgeType.BC);
                if (CAadjacents.Any()) yield return new PositionEdgeQ(C, A, this, PositionEdgeQ.EdgeType.CA);
            }
        }

        public IEnumerable<PositionNormalQ> ClosedPoints
        {
            get
            {
                if (CAadjacents.Any() && ABadjacents.Any()) yield return A;
                if (ABadjacents.Any() && BCadjacents.Any()) yield return B;
                if (BCadjacents.Any() && CAadjacents.Any()) yield return C;
            }
        }

        public bool Disabled { get; private set; }
        public void Disable()
        {
            Disabled = true;
        }

        internal void DelinkPositionNormals()
        {
            A._triangles.Remove(this);
            B._triangles.Remove(this);
            C._triangles.Remove(this);
            Disable();
        }

        public IReadOnlyList<PositionTriangleQ> ABadjacents
        {
            get
            {
                return A.PositionObject.Triangles.Intersect(B.PositionObject.Triangles).Where(t => t.Id != Id).ToList();
            }
        }

        public IReadOnlyList<PositionTriangleQ  > BCadjacents
        {
            get
            {
                return B.PositionObject.Triangles.Intersect(C.PositionObject.Triangles).Where(t => t.Id != Id).ToList();
            }
        }

        public IReadOnlyList<PositionTriangleQ> CAadjacents
        {
            get
            {
                return C.PositionObject.Triangles.Intersect(A.PositionObject.Triangles).Where(t => t.Id != Id).ToList();
            }
        }

        public IEnumerable<PositionTriangleQ> AllAdjacents
        {
            get
            {
                foreach (var adjacent in ABadjacents) { yield return adjacent; }
                foreach (var adjacent in BCadjacents) { yield return adjacent; }
                foreach (var adjacent in CAadjacents) { yield return adjacent; }
            }
        }

        public IEnumerable<PositionTriangleQ> SingleAdjacents
        {
            get
            {
                if (ABadjacents.Count() == 1) { yield return ABadjacents[0]; }
                if (BCadjacents.Count() == 1) { yield return BCadjacents[0]; }
                if (CAadjacents.Count() == 1) { yield return CAadjacents[0]; }
            }
        }

        public IEnumerable<PositionTriangleQ> SingleAdjacentsWithCondition(Func<PositionTriangleQ, PositionTriangleQ, bool> condition)
        {
            if (ABadjacents.Count(a => condition(this, a)) == 1) { yield return ABadjacents[0]; }
            if (BCadjacents.Count(a => condition(this, a)) == 1) { yield return BCadjacents[0]; }
            if (CAadjacents.Count(a => condition(this, a)) == 1) { yield return CAadjacents[0]; }
        }

        public int AdjacentAnyCount
        {
            get { return (ABadjacents.Any() ? 1 : 0) + (BCadjacents.Any() ? 1 : 0) + (CAadjacents.Any() ? 1 : 0); }
        }

        public int AdjacentAnyWithCondition(Func<PositionTriangleQ, PositionTriangleQ, bool> condition)
        {
            return (ABadjacents.Any(a => condition(this, a)) ? 1 : 0) + (BCadjacents.Any(a => condition(this, a)) ? 1 : 0) + (CAadjacents.Any(a => condition(this, a)) ? 1 : 0);
        }

        public IReadOnlyList<PositionTriangleQ> Averticies
        {
            get
            {
                return A.PositionObject.PositionNormals.SelectMany(p => p.Triangles).Where(t => t.Id != Id).ToList();
            }
        }

        public IReadOnlyList<PositionTriangleQ> Bverticies
        {
            get
            {
                return B.PositionObject.PositionNormals.SelectMany(p => p.Triangles).Where(t => t.Id != Id).ToList();
            }
        }

        public IReadOnlyList<PositionTriangleQ> Cverticies
        {
            get
            {
                return C.PositionObject.PositionNormals.SelectMany(p => p.Triangles).Where(t => t.Id != Id).ToList();
            }
        }

        public IEnumerable<PositionTriangleQ> AllVerticies
        {
            get
            {
                foreach (var vertex in Averticies)
                {
                    yield return vertex;
                }
                foreach (var vertex in Bverticies)
                {
                    yield return vertex;
                }
                foreach (var vertex in Cverticies)
                {
                    yield return vertex;
                }
            }
        }

        public IReadOnlyList<PositionTriangleQ> AexclusiveVerticies
        {
            get
            {
                return A.PositionObject.PositionNormals.SelectMany(p => p.Triangles).Where(t => t.Id != Id &&
                    !ABadjacents.Any(a => a.Id == t.Id) && !CAadjacents.Any(a => a.Id == t.Id)).ToList();
            }
        }

        public IReadOnlyList<PositionTriangleQ> BexclusiveVerticies
        {
            get
            {
                return B.PositionObject.PositionNormals.SelectMany(p => p.Triangles).Where(t => t.Id != Id &&
                    !ABadjacents.Any(a => a.Id == t.Id) && !BCadjacents.Any(a => a.Id == t.Id)).ToList();
            }
        }

        public IReadOnlyList<PositionTriangleQ> CexclusiveVerticies
        {
            get
            {
                return C.PositionObject.PositionNormals.SelectMany(p => p.Triangles).Where(t => t.Id != Id &&
                    !BCadjacents.Any(a => a.Id == t.Id) && !CAadjacents.Any(a => a.Id == t.Id)).ToList();
            }
        }

        private Rectangle3DQ _box = null;
        public Rectangle3DQ Box
        {
            get
            {
                if (_box is null && Triangle is not null)
                {
                    _box = Triangle.Box.Margin(BoxBucket.MARGINS);
                }
                return _box;
            }
        }

        public IEnumerable<PositionNormalQ> Positions
        {
            get
            {
                yield return A;
                yield return B;
                yield return C;
            }
        }

        private Triangle3DQ _triangle = null;
        public Triangle3DQ Triangle
        {
            get
            {
                if (_triangle is null)
                {
                    _triangle = new Triangle3DQ(
                        A.Position,
                        B.Position,
                        C.Position);
                }
                return _triangle;
            }
        }

        public static SurfaceTriangleQ GetSurfaceTriangle(PositionTriangleQ triangle)
        {
            return new SurfaceTriangleQ(
                PositionNormalQ.GetRay(triangle.A),
                PositionNormalQ.GetRay(triangle.B),
                PositionNormalQ.GetRay(triangle.C));
        }

        public IEnumerable<Point3DQ> Points
        {
            get
            {
                yield return A.Position;
                yield return B.Position;
                yield return C.Position;
            }
        }

        public Tuple<int, int, int> PositionCardinalities
        {
            get { return new Tuple<int, int, int>(A.PositionObject.Cardinality, B.PositionObject.Cardinality, C.PositionObject.Cardinality); }
        }

        public void ExportWithCenterNormal(IWireFrameMeshQ mesh)
        {
            mesh.AddTriangle(A.Position, A.Normal, B.Position, B.Normal, C.Position, C.Normal, "", 0);
            mesh.AddTriangle(Triangle.Center, Vector3DQ.Zero, Triangle.Center + 0.005 * Triangle.Normal.Direction, Vector3DQ.Zero, Triangle.Center + 0.01 * Triangle.Normal.Direction, Vector3DQ.Zero, "", 0);
        }
    }
}
