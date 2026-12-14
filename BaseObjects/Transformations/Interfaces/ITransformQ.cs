using BasicObjects.GeometricObjects;

namespace BaseObjects.Transformations.Interfaces
{
    public interface ITransformQ
    {
        Point3DQ Apply(Point3DQ point);
        Vector3DQ Apply(Vector3DQ normal);
        Triangle3DQ Apply(Triangle3DQ normal);
    }
}
