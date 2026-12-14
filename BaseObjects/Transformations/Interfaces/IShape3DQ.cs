using BasicObjects.GeometricObjects;

namespace BaseObjects.Transformations.Interfaces
{
    public interface IShape3DQ<T>
    {
        Point3DQ[] CardinalPoints { get; }
        Vector3DQ[] CardinalVectors { get; }
        T Constructor(Point3DQ[] cardinalPoints, Vector3DQ[] cardinalVectors);
    }
}
