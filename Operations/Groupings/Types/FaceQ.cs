
using Collections.WireFrameMesh.Basics;
using Operations.Groupings.Basics;
using Operations.Groupings.Interface;

namespace Operations.Groupings.Types
{
    internal class FaceQ : IGroupingQ
    {
        public GroupingTriangleQ FirstTriangle { get; set; }
        public bool EdgeFilter(GroupingTriangleQ t, IEnumerable<GroupingTriangleQ> triangles)
        {
            return triangles.Count() == 1;
        }

        public void SeedSet(GroupingTriangleQ triangle)
        {
            triangle.Seed = 0;
        }

        public bool TriangleFilter(GroupingTriangleQ a, GroupingTriangleQ b)
        {
            return !TriangleIsAtEdge(a, b);
        }

        private bool TriangleIsAtEdge(GroupingTriangleQ f, GroupingTriangleQ t)
        {
            if (PositionsMatch(f.A, f.B, t.A, t.B))
            {
                return !IndiciesMatch(f.A, f.B, t.A, t.B);
            }
            if (PositionsMatch(f.A, f.B, t.B, t.C))
            {
                return !IndiciesMatch(f.A, f.B, t.B, t.C);
            }
            if (PositionsMatch(f.A, f.B, t.C, t.A))
            {
                return !IndiciesMatch(f.A, f.B, t.C, t.A);
            }
            if (PositionsMatch(f.B, f.C, t.A, t.B))
            {
                return !IndiciesMatch(f.B, f.C, t.A, t.B);
            }
            if (PositionsMatch(f.B, f.C, t.B, t.C))
            {
                return !IndiciesMatch(f.B, f.C, t.B, t.C);
            }
            if (PositionsMatch(f.B, f.C, t.C, t.A))
            {
                return !IndiciesMatch(f.B, f.C, t.C, t.A);
            }
            if (PositionsMatch(f.C, f.A, t.A, t.B))
            {
                return !IndiciesMatch(f.C, f.A, t.A, t.B);
            }
            if (PositionsMatch(f.C, f.A, t.B, t.C))
            {
                return !IndiciesMatch(f.C, f.A, t.B, t.C);
            }
            if (PositionsMatch(f.C, f.A, t.C, t.A))
            {
                return !IndiciesMatch(f.C, f.A, t.C, t.A);
            }

            return true;
        }

        private bool PositionsMatch(PositionNormalQ fa, PositionNormalQ fb, PositionNormalQ ta, PositionNormalQ tb)
        {
            return (fa.PositionObject?.Id == ta.PositionObject?.Id && fb.PositionObject?.Id == tb.PositionObject?.Id) ||
                (fa.PositionObject?.Id == tb.PositionObject?.Id && fb.PositionObject?.Id == ta.PositionObject?.Id);
        }

        private bool IndiciesMatch(PositionNormalQ fa, PositionNormalQ fb, PositionNormalQ ta, PositionNormalQ tb)
        {
            return fa.Id == ta.Id || fb.Id == tb.Id || fa.Id == tb.Id || fb.Id == ta.Id;
        }
    }
}
