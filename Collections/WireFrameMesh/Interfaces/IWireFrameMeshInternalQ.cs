using Collections.WireFrameMesh.Basics;

namespace Collections.WireFrameMesh.Interfaces
{
    internal interface IWireFrameMeshInternalQ
    {
        int Id { get; }
        void IncrementMark();
        int Mark { get; }
        bool AddNewTriangle(PositionTriangleQ triangle);
        PositionTriangleQ AddTriangle(PositionNormalQ a, PositionNormalQ b, PositionNormalQ c, string trace, int tag);
        int RemoveAllTriangles(IEnumerable<PositionTriangleQ> removalTriangles);
    }
}
