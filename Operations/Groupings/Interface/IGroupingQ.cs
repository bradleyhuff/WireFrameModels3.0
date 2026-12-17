using Operations.Groupings.Basics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Operations.Groupings.Interface
{
    internal interface IGroupingQ
    {
        public GroupingTriangleQ FirstTriangle { get; set; }
        public bool EdgeFilter(GroupingTriangleQ t, IEnumerable<GroupingTriangleQ> triangles);
        public bool TriangleFilter(GroupingTriangleQ a, GroupingTriangleQ b);
        public void SeedSet(GroupingTriangleQ triangle);
    }
}
