using BasicObjects.GeometricObjects;
using Collections.WireFrameMesh.BasicWireFrameMesh;
using Collections.WireFrameMesh.Interfaces;
using BaseObjects.Math;
using Math = BasicObjects.Math.Math;

namespace FundamentalMeshes
{
    public class CuboidQ
    {
        public static IWireFrameMeshQ Create(double width, int widthSubdivisions, double height, int heightSubdivisions, double depth, int depthSubdivisions)
        {
            Quadruple xDelta = width / widthSubdivisions;
            Quadruple yDelta = height / heightSubdivisions;
            Quadruple zDelta = depth / depthSubdivisions;

            IWireFrameMeshQ block = WireFrameMeshQ.Create();

            for (int i = 0; i <= widthSubdivisions; i++)
            {
                for (int j = 0; j <= heightSubdivisions; j++)
                {
                    block.AddPoint(new Point3DQ(i * xDelta, j * yDelta, 0), new Vector3DQ(0, 0, -1));
                }
                block.EndRow();
            }
            block.EndGrid();

            for (int i = 0; i <= widthSubdivisions; i++)
            {
                for (int j = 0; j <= heightSubdivisions; j++)
                {
                    block.AddPoint(new Point3DQ(i * xDelta, j * yDelta, depth), new Vector3DQ(0, 0, 1));
                }
                block.EndRow();
            }
            block.EndGrid();

            for (int i = 0; i <= widthSubdivisions; i++)
            {
                for (int j = 0; j <= depthSubdivisions; j++)
                {
                    block.AddPoint(new Point3DQ(i * xDelta, 0, j * zDelta), new Vector3DQ(0, -1, 0));
                }
                block.EndRow();
            }
            block.EndGrid();

            for (int i = 0; i <= widthSubdivisions; i++)
            {
                for (int j = 0; j <= depthSubdivisions; j++)
                {
                    block.AddPoint(new Point3DQ(i * xDelta, height, j * zDelta), new Vector3DQ(0, 1, 0));
                }
                block.EndRow();
            }
            block.EndGrid();

            for (int i = 0; i <= heightSubdivisions; i++)
            {
                for (int j = 0; j <= depthSubdivisions; j++)
                {
                    block.AddPoint(new Point3DQ(0, i * yDelta, j * zDelta), new Vector3DQ(-1, 0, 0));
                }
                block.EndRow();
            }
            block.EndGrid();

            for (int i = 0; i <= heightSubdivisions; i++)
            {
                for (int j = 0; j <= depthSubdivisions; j++)
                {
                    block.AddPoint(new Point3DQ(width, i * yDelta, j * zDelta), new Vector3DQ(1, 0, 0));
                }
                block.EndRow();
            }
            block.EndGrid();

            return block;
        }
    }
}
