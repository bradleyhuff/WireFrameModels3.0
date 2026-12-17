using Operations.SurfaceSegmentChaining.Basics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Operations.SurfaceSegmentChaining.Interfaces
{
    internal interface ISurfaceSegmentCollectionsQ<G, T> where G : class
    {
        IReadOnlyList<SurfaceRayContainerQ<T>> ReferenceArray { get; }
        IReadOnlyCollection<LinkedSurfaceSegmentQ<G>> LinkedSegments { get; }
        ProtectedLinkedIndexSegments<G, T> ProtectedLinkedIndexSegments { get; }
    }
}
