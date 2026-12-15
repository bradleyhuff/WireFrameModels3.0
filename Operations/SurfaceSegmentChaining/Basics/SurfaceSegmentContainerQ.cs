using BasicObjects.GeometricObjects;
using BasicObjects.MathExtensions;
using Collections.WireFrameMesh.Basics;

namespace Operations.SurfaceSegmentChaining.Basics
{
    internal class SurfaceSegmentContainerQ<T> where T: IId
    {
        public SurfaceSegmentContainerQ(SurfaceRayContainerQ<T> a, SurfaceRayContainerQ<T> b)
        {
            A = a;
            B = b;
            Segment = new SurfaceLineSegmentQ(a, b);
            Key = new Combination2(a.Reference.Id, b.Reference.Id);
        }

        public Combination2 Key { get; }

        public SurfaceLineSegmentQ Segment { get; }

        public SurfaceRayContainerQ<T> A { get; }
        public SurfaceRayContainerQ<T> B { get; }

        public IEnumerable<SurfaceRayContainerQ<T>> Points
        {
            get
            {
                yield return A; yield return B;
            }
        }
    }
}
