using BasicObjects.GeometricObjects;
using Collections.WireFrameMesh.Basics;
using Collections.WireFrameMesh.BasicWireFrameMesh;
using Collections.WireFrameMesh.Interfaces;
using Operations.Groupings.Interface;
using Operations.Groupings.Types;

namespace Operations.Groupings.Basics
{
    public class GroupingCollectionQ
    {
        private static int _id = 0;
        private static object lockObject = new object();
        private IEnumerable<PositionTriangleQ> _gridTriangles;
        private IReadOnlyList<GroupingTriangleQ> _triangles;
        private Dictionary<PositionTriangleQ, GroupingTriangleQ> _lookup = new Dictionary<PositionTriangleQ, GroupingTriangleQ>();

        public GroupingCollectionQ(IEnumerable<PositionTriangleQ> triangles)
        {
            _gridTriangles = triangles;
            lock (lockObject)
            {
                Id = _id++;
            }
        }

        internal GroupingCollectionQ(IEnumerable<GroupingTriangleQ> triangles)
        {
            _triangles = triangles.ToList();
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
            if (obj == null || obj is not GroupingCollectionQ) { return false; }
            GroupingCollectionQ compare = (GroupingCollectionQ)obj;
            return Id == compare.Id;
        }

        public static IEnumerable<GroupingCollectionQ> ExtractSurfaces(IEnumerable<PositionTriangleQ> triangles)
        {
            if (triangles is null) { return Array.Empty<GroupingCollectionQ>(); }
            var grouping = new GroupingCollectionQ(triangles);
            return grouping.ExtractSurfaces();
        }
        public static IEnumerable<GroupingCollectionQ> ExtractSurfaces(GroupingCollectionQ collection)
        {
            var grouping = new GroupingCollectionQ(collection.GroupingTriangles);
            return grouping.ExtractSurfaces();
        }
        public static IEnumerable<GroupingCollectionQ> ExtractFaces(IEnumerable<PositionTriangleQ> triangles)
        {
            if (triangles is null) { return Array.Empty<GroupingCollectionQ>(); }
            var grouping = new GroupingCollectionQ(triangles);
            return grouping.ExtractFaces();
        }
        public static IEnumerable<GroupingCollectionQ> ExtractFaces(GroupingCollectionQ collection)
        {
            var grouping = new GroupingCollectionQ(collection.GroupingTriangles);
            return grouping.ExtractFaces();
        }
        public static IEnumerable<GroupingCollectionQ> ExtractClusters(IEnumerable<PositionTriangleQ> triangles)
        {
            if (triangles is null) { return Array.Empty<GroupingCollectionQ>(); }
            var grouping = new GroupingCollectionQ(triangles);
            return grouping.ExtractClusters();
        }
        public static IEnumerable<GroupingCollectionQ> ExtractClusters(GroupingCollectionQ collection)
        {
            var grouping = new GroupingCollectionQ(collection.GroupingTriangles);
            return grouping.ExtractClusters();
        }
        public static IEnumerable<GroupingCollectionQ> ExtractPlanars(IEnumerable<PositionTriangleQ> triangles)
        {
            if (triangles is null) { return Array.Empty<GroupingCollectionQ>(); }
            var grouping = new GroupingCollectionQ(triangles);
            return grouping.ExtractPlanars();
        }
        public static IEnumerable<GroupingCollectionQ> ExtractPlanars(GroupingCollectionQ collection)
        {
            var grouping = new GroupingCollectionQ(collection.GroupingTriangles);
            return grouping.ExtractPlanars();
        }

        public static IEnumerable<GroupingCollectionQ> ExtractFolds(IEnumerable<PositionTriangleQ> triangles)
        {
            if (triangles is null) { return Array.Empty<GroupingCollectionQ>(); }
            var grouping = new GroupingCollectionQ(triangles);
            return grouping.ExtractFolds();
        }
        public static IEnumerable<GroupingCollectionQ> ExtractFolds(GroupingCollectionQ collection)
        {
            var grouping = new GroupingCollectionQ(collection.GroupingTriangles);
            return grouping.ExtractFolds();
        }

        public IWireFrameMeshQ Create()
        {
            return Create(WireFrameMeshQ.Create());
        }

        public IWireFrameMeshQ Create(IWireFrameMeshQ mesh)
        {
            foreach (var triangle in GroupingTriangles)
            {
                triangle.AddWireFrameTriangle(mesh);
            }
            return mesh;
        }

        internal IReadOnlyList<GroupingTriangleQ> GroupingTriangles
        {
            get
            {
                if (_triangles is null && _gridTriangles is not null)
                {
                    _triangles = _gridTriangles.Select(GetTriangle).ToList();
                }
                return _triangles;
            }
        }

        public IEnumerable<PositionTriangleQ> Triangles
        {
            get
            {
                return GroupingTriangles.Select(t => t.PositionTriangle);
            }
        }

        private List<GroupEdgeQ> _perimeterEdges;

        public IReadOnlyList<GroupEdgeQ> PerimeterEdges
        {
            get
            {
                if (_perimeterEdges is null)
                {
                    _perimeterEdges = GetPerimeterEdges().ToList();
                }
                return _perimeterEdges;
            }
        }

        private List<PositionQ> _internalPoints;

        public IReadOnlyList<PositionQ> InternalPoints
        {
            get
            {
                if (_internalPoints is null)
                {
                    _internalPoints = GetInternalPoints().DistinctBy(p => p.Id).ToList();
                }
                return _internalPoints;
            }
        }

        private IEnumerable<GroupEdgeQ> GetPerimeterEdges()
        {
            return GetPerimeterEdges(GroupingTriangles.Select(g => g.PositionTriangle));
        }

        public static IEnumerable<GroupEdgeQ> GetPerimeterEdges(IEnumerable<PositionTriangleQ> groupTriangles)
        {
            var table = groupTriangles.Select(v => new KeyValuePair<int, bool>(v.Id, true)).ToDictionary(p => p.Key, p => p.Value);
            foreach (var triangle in groupTriangles)
            {
                if (!triangle.ABadjacents.Any() ||
                    triangle.ABadjacents.All(t => !table.ContainsKey(t.Id))) { yield return new GroupEdgeQ(triangle.A, triangle.B); }

                if (!triangle.BCadjacents.Any() ||
                    triangle.BCadjacents.All(t => !table.ContainsKey(t.Id))) { yield return new GroupEdgeQ(triangle.B, triangle.C); }

                if (!triangle.CAadjacents.Any() ||
                    triangle.CAadjacents.All(t => !table.ContainsKey(t.Id))) { yield return new GroupEdgeQ(triangle.C, triangle.A); }
            }
        }

        private IEnumerable<PositionQ> GetInternalPoints()
        {
            var perimeterPoints = PerimeterEdges.SelectMany(e => e.Positions.Select(p => p.PositionObject)).
                DistinctBy(p => p.Id).Select(p => new KeyValuePair<int, bool>(p.Id, true)).ToDictionary(p => p.Key, p => p.Value);

            var allPoints = GroupingTriangles.SelectMany(t => t.PositionTriangle.Positions.Select(p => p.PositionObject)).DistinctBy(p => p.Id).ToArray();

            return allPoints.Where(p => !perimeterPoints.ContainsKey(p.Id));
        }

        private GroupingTriangleQ GetTriangle(PositionTriangleQ triangle)
        {
            if (!_lookup.ContainsKey(triangle)) { _lookup[triangle] = new GroupingTriangleQ(triangle, _lookup); }
            return _lookup[triangle];
        }

        private IEnumerable<GroupingCollectionQ> ExtractSurfaces()
        {
            return Extract(new SurfaceQ());
        }
        private IEnumerable<GroupingCollectionQ> ExtractFaces()
        {
            return Extract(new FaceQ());
        }
        private IEnumerable<GroupingCollectionQ> ExtractClusters()
        {
            return Extract(new ClusterQ());
        }
        private IEnumerable<GroupingCollectionQ> ExtractPlanars()
        {
            return Extract(new PlanarQ());
        }
        private IEnumerable<GroupingCollectionQ> ExtractFolds()
        {
            return Extract(new FoldQ());
        }

        internal IEnumerable<GroupingCollectionQ> Extract(IGroupingQ grouping)
        {
            List<GroupingCollectionQ> groups = new List<GroupingCollectionQ>();
            GroupingTriangleQ[] array = GetSortedArray(grouping);
            if (!array.Any()) { return groups; }

            var table = array.Select(v => new KeyValuePair<int, bool>(v.Id, true)).ToDictionary(p => p.Key, p => p.Value);

            int startIndex = 0;
            foreach (var element in array) { element.Spanned = false; }
            while (true)
            {
                var first = GetStart(array, ref startIndex);
                if (first is null) { break; }
                grouping.FirstTriangle = first;
                var newGroupTriangles = PullGroup(first, table, grouping).ToArray();
                var newGroup = new GroupingCollectionQ(newGroupTriangles);
                groups.Add(newGroup);
            }
            foreach (var element in array) { element.Spanned = false; }
            return groups;
        }

        private GroupingTriangleQ[] GetSortedArray(IGroupingQ grouping)
        {
            foreach (var element in GroupingTriangles) { grouping.SeedSet(element); }
            return GroupingTriangles.OrderBy(e => e.Seed).ToArray();
        }

        private GroupingTriangleQ GetStart(GroupingTriangleQ[] input, ref int index)
        {
            int count = 0;

            while (input[index].Spanned)
            {
                index++;
                count++;
                index = index % input.Length;
                if (count > input.Length) { return null; }
            }

            return input[index];
        }

        private IEnumerable<GroupingTriangleQ> PullGroup(GroupingTriangleQ first,
            Dictionary<int, bool> table, IGroupingQ grouping)
        {
            List<GroupingTriangleQ> list = new List<GroupingTriangleQ>() { first };

            do
            {
                list = GetSpanning(list, table, first, grouping).ToList();
                foreach (var element in list)
                {
                    yield return element;
                }
            }
            while (list.Count > 0);
        }

        private IEnumerable<GroupingTriangleQ> GetSpanning(IEnumerable<GroupingTriangleQ> input, Dictionary<int, bool> table, GroupingTriangleQ first,
            IGroupingQ grouping)
        {
            if (!first.Spanned && table.ContainsKey(first.Id))
            {
                first.Spanned = true;
                yield return first;
            }

            foreach (var element in input)
            {
                foreach (var node in element.Adjacents.Where(a => grouping.EdgeFilter(element, a)).SelectMany(e => e.Select(t => t)).
                    Where(t => !t.Spanned && table.ContainsKey(t.Id) && grouping.TriangleFilter(element, t)))
                {
                    node.Spanned = true;
                    yield return node;
                }
            }
        }
    }
}
