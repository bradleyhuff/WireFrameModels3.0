using BasicObjects.GeometricObjects;

namespace Collections.WireFrameMesh.Basics
{
    public interface ITriangleQ
    {
        Triangle3DQ Triangle { get; }
        int Tag { get; }
    }
}
