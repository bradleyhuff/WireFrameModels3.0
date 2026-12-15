using Collections.WireFrameMesh.Basics;
using BasicObjects.GeometricObjects;
using BaseObjects.Transformations.Interfaces;
using Collections.Buckets;


namespace Collections.WireFrameMesh.Interfaces
{
    public interface IWireFrameMeshQ
    {
        public int Id { get; }
        public int Tag { get; set; }
        public IReadOnlyList<PositionQ> Positions { get; }
        public IReadOnlyList<PositionTriangleQ> Triangles { get; }
        public PositionNormalQ AddPoint(Point3DQ? position);
        public PositionNormalQ AddPoint(Point3DQ? position, Vector3DQ? normal);
        public PositionNormalQ AddPoint(Point3DQ position, Vector3DQ normal, ITransformQ transform);
        public PositionTriangleQ AddTriangle(Point3DQ a, Point3DQ b, Point3DQ c, string trace, int tag);
        public PositionTriangleQ AddTriangle(Ray3DQ a, Ray3DQ b, Ray3DQ c, string trace, int tag);
        public PositionTriangleQ AddTriangle(Triangle3DQ triangle, string trace, int tag);
        public PositionTriangleQ AddTriangle(SurfaceTriangleQ triangle, string trace, int tag);
        public IEnumerable<PositionTriangleQ> AddRangeTriangles(IEnumerable<Triangle3DQ> triangles, string trace, int tag);
        public IEnumerable<PositionTriangleQ> AddRangeTriangles(IEnumerable<SurfaceTriangleQ> triangles, string trace, int tag);
        public IEnumerable<PositionTriangleQ> AddRangeTriangles(IEnumerable<PositionTriangleQ> triangles, string trace, int tag);
        public PositionTriangleQ AddTriangle(Point3DQ a, Vector3DQ aN, Point3DQ b, Vector3DQ bN, Point3DQ c, Vector3DQ cN, string trace, int tag);
        public PositionTriangleQ AddTriangle(PositionNormalQ a, PositionNormalQ b, PositionNormalQ c, string trace, int tag);
        public bool RemoveTriangle(Point3DQ a, Point3DQ b, Point3DQ c);
        public bool RemoveTriangle(PositionNormalQ a, PositionNormalQ b, PositionNormalQ c);
        public bool RemoveTriangle(PositionTriangleQ removalTriangle);
        public int RemoveAllTriangles(IEnumerable<PositionTriangleQ> removalTriangles);
        public IEnumerable<PositionTriangleQ> EndRow();
        public IEnumerable<PositionTriangleQ> EndGrid();
        public IEnumerable<PositionTriangleQ> AddGrid(IWireFrameMeshQ inputMesh);
        public void AddGrids(IEnumerable<IWireFrameMeshQ> grids);
        public IWireFrameMeshQ Clone();
        public IEnumerable<IWireFrameMeshQ> Clones(int number);
        public IWireFrameMeshQ CreateNewInstance();
        public void Apply(ITransformQ transform);
        public IWireFrameMeshQ Clone(ITransformQ transform);
    }
}
