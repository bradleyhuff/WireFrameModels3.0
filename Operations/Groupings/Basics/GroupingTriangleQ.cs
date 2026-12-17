using BasicObjects.GeometricObjects;
using Collections.WireFrameMesh.Basics;
using Collections.WireFrameMesh.Interfaces;

namespace Operations.Groupings.Basics
{
    internal class GroupingTriangleQ
    {
        private static int _id = 0;
        private static object lockObject = new object();
        private PositionTriangleQ _triangle;
        private Dictionary<PositionTriangleQ, GroupingTriangleQ> _lookup;
        internal GroupingTriangleQ(PositionTriangleQ triangle, Dictionary<PositionTriangleQ, GroupingTriangleQ> lookup)
        {
            A = triangle.A;
            B = triangle.B;
            C = triangle.C;
            _triangle = triangle;
            _lookup = lookup;
            Trace = triangle.Trace;
            Tag = triangle.Tag;
            lock (lockObject)
            {
                Id = _id++;
            }
        }

        public int Id { get; }
        public string Trace { get; }
        public int Tag { get; }

        public PositionNormalQ A { get; private set; }
        public PositionNormalQ B { get; private set; }
        public PositionNormalQ C { get; private set; }

        public PositionTriangleQ PositionTriangle
        {
            get { return _triangle; }
        }

        public override int GetHashCode()
        {
            return Id;
        }

        public override bool Equals(object? obj)
        {
            if (obj == null || obj is not GroupingTriangleQ) { return false; }
            GroupingTriangleQ compare = (GroupingTriangleQ)obj;
            return Id == compare.Id;
        }

        private IReadOnlyList<GroupingTriangleQ> _abAdjacents;
        private IReadOnlyList<GroupingTriangleQ> _bcAdjacents;
        private IReadOnlyList<GroupingTriangleQ> _caAdjacents;

        public IReadOnlyList<GroupingTriangleQ> ABadjacents
        {
            get
            {
                if (_abAdjacents is null)
                {
                    _abAdjacents = _triangle.ABadjacents.Select(GetTriangle).ToList();
                }
                return _abAdjacents;
            }
        }

        public IReadOnlyList<GroupingTriangleQ> BCadjacents
        {
            get
            {
                if (_bcAdjacents is null)
                {
                    _bcAdjacents = _triangle.BCadjacents.Select(GetTriangle).ToList();
                }
                return _bcAdjacents;
            }
        }

        public IReadOnlyList<GroupingTriangleQ> CAadjacents
        {
            get
            {
                if (_caAdjacents is null)
                {
                    _caAdjacents = _triangle.CAadjacents.Select(GetTriangle).ToList();
                }
                return _caAdjacents;
            }
        }

        private GroupingTriangleQ GetTriangle(PositionTriangleQ triangle)
        {
            if (!_lookup.ContainsKey(triangle)) { _lookup[triangle] = new GroupingTriangleQ(triangle, _lookup); }
            return _lookup[triangle];
        }

        public Triangle3DQ Triangle
        {
            get { return _triangle.Triangle; }
        }

        public int GroupId { get; set; }
        public bool Spanned { get; set; }
        public int Seed { get; set; }//lower seed values seed first
        public IEnumerable<IReadOnlyList<GroupingTriangleQ>> Adjacents
        {
            get
            {
                yield return ABadjacents;
                yield return BCadjacents;
                yield return CAadjacents;
            }
        }

        public void AddWireFrameTriangle(IWireFrameMeshQ mesh)
        {
            mesh.AddTriangle(A.Position, A.Normal, B.Position, B.Normal, C.Position, C.Normal, Trace, Tag);
        }
    }
}
