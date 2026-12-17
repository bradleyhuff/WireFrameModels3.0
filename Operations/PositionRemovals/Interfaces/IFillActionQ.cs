using Collections.WireFrameMesh.Basics;
using Operations.PlanarFilling.Filling.Internals;
using Operations.SurfaceSegmentChaining.Basics;

namespace Operations.PositionRemovals.Interfaces
{
    internal interface IFillActionQ<T>
    {
        public IFillConditionalsQ FillConditions { get; }
        public void PresetMatching(PositionQ position, SurfaceRayContainerQ<PositionNormalQ>[] perimeterPoints);
        public List<IndexSurfaceTriangle> Run(PlanarLoopQ<T> planarFilling);
    }
}
