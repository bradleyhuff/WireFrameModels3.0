
using Operations.Groupings.Basics;
using Operations.Groupings.Interface;

namespace Operations.Groupings.Types
{
    internal class ClusterQ : IGroupingQ
    {
        public GroupingTriangleQ FirstTriangle { get; set; }
        public bool EdgeFilter(GroupingTriangleQ t, IEnumerable<GroupingTriangleQ> triangles)
        {
            return triangles.Any();
        }

        public void SeedSet(GroupingTriangleQ triangle)
        {
            triangle.Seed = 0;
        }

        public bool TriangleFilter(GroupingTriangleQ a, GroupingTriangleQ b)
        {
            return true;
        }
    }
}
