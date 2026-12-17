
using Operations.SurfaceSegmentChaining.Basics;
using Operations.SurfaceSegmentChaining.Basics.Abstractions;

namespace Operations.SurfaceSegmentChaining.Interfaces
{
    public interface ISurfaceSegmentChainingQ<G, T> where G: LoopGroupObjects
    {
        IReadOnlyList<SurfaceRayContainerQ<T>> ReferenceArray { get; }
        IReadOnlyDictionary<int, int> BackReference { get; }
        ProtectedIndexedLoops ProtectedIndexedLoops { get; }
        IReadOnlyList<int> PerimeterLoopGroupKeys { get; }
        IReadOnlyList<int> DividingLoopGroupKeys { get; }
        IReadOnlyList<int> SpurredLoopGroupKeys { get; }
        IReadOnlyList<int> SpurGroupKeys { get; }
        IReadOnlyList<G> PerimeterLoopGroupObjects { get; }
        IReadOnlyList<G> DividingLoopGroupObjects { get; }
        IReadOnlyList<G> SpurredLoopGroupObjects { get; }
        IReadOnlyList<G> SpurGroupObjects { get; }
        IReadOnlyList<SurfaceRayContainerQ<T>[]> PerimeterLoops { get; }
        IReadOnlyList<SurfaceRayContainerQ<T>[]> DividingLoops { get; }
        IReadOnlyList<SurfaceRayContainerQ<T>[]> SpurredLoops { get; }
        IReadOnlyList<SurfaceRayContainerQ<T>[]> Spurs { get; }
    }
}
