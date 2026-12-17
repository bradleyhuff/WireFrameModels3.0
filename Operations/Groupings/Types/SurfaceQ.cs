
using Operations.Groupings.Basics;
using Operations.Groupings.Interface;

namespace Operations.Groupings.Types
{
    internal class SurfaceQ : IGroupingQ
    {
        public GroupingTriangleQ FirstTriangle { get; set; }
        public bool EdgeFilter(GroupingTriangleQ element, IEnumerable<GroupingTriangleQ> triangles)
        {
            return triangles.Count() == 1;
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
