using BaseObjects;
using BaseObjects.Transformations;
using BasicObjects.GeometricObjects;
using BasicObjects.MathExtensions;
using Collections.WireFrameMesh.Basics;
using Collections.WireFrameMesh.BasicWireFrameMesh;
using Collections.WireFrameMesh.Extensions;
using Collections.WireFrameMesh.Interfaces;
using FileExportImport;
using Operations.Basics;
using Operations.Groupings.Basics;
using Operations.Groupings.FileExportImport;
using Operations.ParallelSurfaces;
using WireFrameModels3._0;
using Console = BaseObjects.Console;

namespace Projects.Projects
{
    internal class UnionCheck : ProjectBase
    {
        protected override void RunProject()
        {
            var import = PntFile.Import(WireFrameMesh.Create, "Pnt/SphereDifference8 64");
            //var clusters = import.BuildFacePlateClusters(-0.001240).ToArray();
            //var clusters = import.BuildFacePlateClusters(-0.001253).ToArray();
            //var clusters = import.BuildFacePlateClusters(-0.004000).ToArray();
            var clusters = import.BuildFacePlateClusters(-0.000200).ToArray();

            clusters.PlateTrim();

            var output = clusters.Select(c => c.TrimmedClusterGrid).Combine();
            //var output = clusters.First().TrimmedClusterGrid;

            //var surfaces = GroupingCollection.ExtractSurfaces(output.Triangles);
            //output = surfaces.First().Create();

            WavefrontFile.Export(output, "Wavefront/Output");

            output.ShowVitals();

            //var surfaces = GroupingCollection.ExtractSurfaces(output.Triangles);
            //int index = 0;
            //foreach (var surface in surfaces)
            //{
            //    WavefrontFile.Export(surface.Create(), $"Wavefront/Surface-{index}");

            //    index++;
            //}

            //var focusAt = new Point3D(0.340518189192871, 0.499999999999922, 0.998223810162009);
            //var focusAtB = new Point3D(0.340518189195709, 0.500000000000000, 0.998223810335592);
            //var magnification = 1e9;
            //var zone = new Rectangle3D(focusAt, 1 / magnification);
            //WavefrontFile.Export(zone.LineSegments.Select(z => z.TranslateToPointAndScale(focusAt, magnification)), $"Wavefront/Surfaces/Zone");
            //var clippedRegion = zone.Clip(output.Triangles.SelectMany(t => t.Edges.Select(e => e.Segment)));
            //clippedRegion = clippedRegion.Select(c => c.TranslateToPointAndScale(focusAt, magnification));
            //WavefrontFile.Export(clippedRegion, $"Wavefront/Surfaces/Graph");
            //var gapSegment = new LineSegment3D(focusAt, focusAtB);
            //var gapSegments = zone.Clip([gapSegment]);
            //gapSegments = gapSegments.Select(c => c.TranslateToPointAndScale(focusAt, magnification));
            //WavefrontFile.Export(gapSegments, $"Wavefront/Surfaces/Gap");

            //WavefrontFile.Export(zone.Clip(borderTriangle1.Triangle).Select(c => c.TranslateToPointAndScale(focusAt, magnification)), $"Wavefront/Surfaces/BorderTriangles1");
            //WavefrontFile.Export(zone.Clip(borderTriangle2.Triangle).Select(c => c.TranslateToPointAndScale(focusAt, magnification)), $"Wavefront/Surfaces/BorderTriangles2");

            //WavefrontFile.Export(zone.Clip(cornerTriangle1.Triangle).Select(c => c.TranslateToPointAndScale(focusAt, magnification)), $"Wavefront/Surfaces/CornerTriangles1");
            //WavefrontFile.Export(zone.Clip(cornerTriangle2.Triangle).Select(c => c.TranslateToPointAndScale(focusAt, magnification)), $"Wavefront/Surfaces/CornerTriangles2");
            //WavefrontFile.Export(zone.Clip(cornerTriangle3.Triangle).Select(c => c.TranslateToPointAndScale(focusAt, magnification)), $"Wavefront/Surfaces/CornerTriangles3");
            //WavefrontFile.Export(zone.Clip(cornerTriangle4.Triangle).Select(c => c.TranslateToPointAndScale(focusAt, magnification)), $"Wavefront/Surfaces/CornerTriangles4");
            //WavefrontFile.Export(zone.Clip(cornerTriangle5.Triangle).Select(c => c.TranslateToPointAndScale(focusAt, magnification)), $"Wavefront/Surfaces/CornerTriangles5");
            //WavefrontFile.Export(zone.Clip(cornerTriangle6.Triangle).Select(c => c.TranslateToPointAndScale(focusAt, magnification)), $"Wavefront/Surfaces/CornerTriangles6");
            //WavefrontFile.Export(zone.Clip(cornerTriangle7.Triangle).Select(c => c.TranslateToPointAndScale(focusAt, magnification)), $"Wavefront/Surfaces/CornerTriangles7");
            //WavefrontFile.Export(zone.Clip(cornerTriangle8.Triangle).Select(c => c.TranslateToPointAndScale(focusAt, magnification)), $"Wavefront/Surfaces/CornerTriangles8");
            //WavefrontFile.Export(zone.Clip(cornerTriangle9.Triangle).Select(c => c.TranslateToPointAndScale(focusAt, magnification)), $"Wavefront/Surfaces/CornerTriangles9");
            //WavefrontFile.Export(zone.Clip(cornerTriangle10.Triangle).Select(c => c.TranslateToPointAndScale(focusAt, magnification)), $"Wavefront/Surfaces/CornerTriangles10");
            //WavefrontFile.Export(zone.Clip(cornerTriangle11.Triangle).Select(c => c.TranslateToPointAndScale(focusAt, magnification)), $"Wavefront/Surfaces/CornerTriangles11");
            //WavefrontFile.Export(zone.Clip(cornerTriangle12.Triangle).Select(c => c.TranslateToPointAndScale(focusAt, magnification)), $"Wavefront/Surfaces/CornerTriangles12");

        }

        private void AddCount(int index, Dictionary<int, int> table)
        {
            if (!table.ContainsKey(index)) { table[index] = 0; }
            table[index]++;
        }

        private IWireFrameMesh NormalOverlay(IWireFrameMesh input, double radius)
        {
            var output = WireFrameMesh.Create();

            foreach (var positionNormal in input.Positions.SelectMany(p => p.PositionNormals))
            {
                output.AddTriangle(positionNormal.Position, Vector3D.Zero, positionNormal.Position + 0.5 * radius * positionNormal.Normal.Direction, Vector3D.Zero, positionNormal.Position + radius * positionNormal.Normal.Direction, Vector3D.Zero, "", 0);
            }

            return output;
        }
    }
}
