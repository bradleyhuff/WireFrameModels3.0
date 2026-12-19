using BasicObjects.GeometricObjects;
using Collections.WireFrameMesh.Interfaces;
using Operations.Intermesh.Basics;

namespace Operations.ParallelSurfaces.Internals
{
    internal class ParallelSurfaceSetQ
    {
        public IWireFrameMeshQ Mesh { get; set; }
        public int Index { get; set; }
        public List<Point3DQ[]> SurfaceLoops { get; set; }
        public List<QuadrangleQ> QuadrangleSets { get; set; }

        public IEnumerable<IPerimeterChainLinkQ> BasePerimeterLinks { get; set; }

        public Dictionary<int, IntermeshPointQ> ParallelSurfaceMatch { get; } = new Dictionary<int, IntermeshPointQ>();
    }
}
