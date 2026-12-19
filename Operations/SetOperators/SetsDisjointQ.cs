using BasicObjects.GeometricObjects;
using Collections.Buckets;
using Collections.WireFrameMesh.Basics;
using Collections.WireFrameMesh.Extensions;
using Collections.WireFrameMesh.Interfaces;

namespace Operations.SetOperators
{
    public static class SetsDisjointQ
    {
        public static IEnumerable<IWireFrameMeshQ[]> DisjointGroups(this IEnumerable<IWireFrameMeshQ> meshes)
        {
            var disjointSets = new List<DisjointSetQ>();
            foreach (var element in meshes)
            {
                if (!IsAddedToASet(element, disjointSets))
                {
                    var newDisjointSet = new DisjointSetQ();
                    newDisjointSet.AddToDisjointSet(element);
                    disjointSets.Add(newDisjointSet);
                }
            }

            foreach (var set in disjointSets)
            {
                yield return set.List.ToArray();
            }
        }

        public static IEnumerable<IWireFrameMeshQ> DisjointGroupsCombined(this IEnumerable<IWireFrameMeshQ> meshes)
        {
            return meshes.DisjointGroups().Select(g => g.Combine());
        }

        private static bool IsAddedToASet(IWireFrameMeshQ element, List<DisjointSetQ> list)
        {
            if (!list.Any()) { return false; }
            foreach(var set in list.OrderByDescending(l => l.Size))
            {
                if (set.AddToDisjointSet(element)) { return true; }
            }
            return false;
        }
    }

    internal class DisjointSetQ
    {
        private BoxBucketQ<PositionTriangleQ> _bucket;
        private List<IWireFrameMeshQ> _list = new List<IWireFrameMeshQ>();

        public bool AddToDisjointSet(IWireFrameMeshQ input)
        {
            if(_bucket is null)
            {
                _bucket = new BoxBucketQ<PositionTriangleQ>(input.Triangles);
                Size = input.Triangles.Count;
                _list.Add(input);
                return true;
            }
            if (Intersects(input))
            {
                return false;
            }

            _bucket.AddRange(input.Triangles);
            Size += input.Triangles.Count;
            _list.Add(input);
            return true;
        }

        public int Size { get; private set; }
        public IReadOnlyList<IWireFrameMeshQ> List
        {
            get
            {
                return _list;
            }
        }

        private bool Intersects(IWireFrameMeshQ input)
        {
            foreach (var triangle in input.Triangles)
            {
                var matches = _bucket.Fetch(triangle);

                foreach(var match in matches)
                {
                    if (Triangle3DQ.LineSegmentIntersections(match.Triangle, triangle.Triangle).Any()) { return true; }
                }
            }
            return false;
        }
    }
}
