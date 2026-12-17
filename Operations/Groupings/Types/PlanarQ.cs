
using BasicObjects.GeometricObjects;
using BaseObjects.Math;
using Operations.Groupings.Basics;
using Operations.Groupings.Interface;
using Double = BasicObjects.Math.Double;

namespace Operations.Groupings.Types
{
    internal class PlanarQ : IGroupingQ
    {
        public GroupingTriangleQ FirstTriangle { get; set; }
        public bool EdgeFilter(GroupingTriangleQ t, IEnumerable<GroupingTriangleQ> triangles)
        {
            return true;
        }

        public void SeedSet(GroupingTriangleQ triangle)
        {
            GetSeedValue(triangle);
        }

        public bool TriangleFilter(GroupingTriangleQ a, GroupingTriangleQ b)
        {
            return IsOnPlane(a, b, FirstTriangle.Triangle.Plane);
        }

        private bool IsOnPlane(GroupingTriangleQ f, GroupingTriangleQ t, PlaneQ plane)
        {
            return f.Triangle.IsOnPlane(plane) && t.Triangle.IsOnPlane(plane);
        }

        private void GetSeedValue(GroupingTriangleQ triangle)
        {
            var minHeight = Quadruple.Max(triangle.Triangle.MinHeight, Quadruple.DifferenceError);
            var heightIndex = -Quadruple.Log10(minHeight) * 100;
            triangle.Seed = (int)heightIndex.ToFloat();
        }
    }
}
