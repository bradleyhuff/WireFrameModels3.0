using BasicObjects.GeometricObjects;

namespace Operations.SurfaceSegmentChaining.Basics
{
    public class SurfaceRayContainerQ<T> : Ray3DQ
    {
        public SurfaceRayContainerQ(Ray3DQ ray, Vector3DQ triangleNormal, int index, T reference) : base(ray.Point, ray.Normal)
        {
            Reference = reference;
            Index = index;
            TriangleNormal = triangleNormal;
        }
        public T Reference { get; }
        public Vector3DQ TriangleNormal { get; }
        public int Index { get; }
    }
}
