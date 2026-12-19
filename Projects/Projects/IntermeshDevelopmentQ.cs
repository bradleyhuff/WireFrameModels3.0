using BaseObjects;
using BaseObjects.Transformations;
using BasicObjects;
using BasicObjects.GeometricObjects;
using Collections.WireFrameMesh.Basics;
using Collections.WireFrameMesh.BasicWireFrameMesh;
using Collections.WireFrameMesh.Interfaces;
using FileExportImport;
using FundamentalMeshes;
using Operations.Basics;
using Operations.Groupings.Basics;
using Console = BaseObjects.Console;
using Operations.SetOperators;
using WireFrameModels3._0;
using Operations.PositionRemovals;

namespace Projects.Projects
{
    public class IntermeshDevelopmentQ : ProjectBase
    {
        protected override void RunProject()
        {
            ConsoleLog.MaximumLevels = 1;
            CubeSphereTestOne(64);
        }

        private void CubeSphereTestOne(int resolution)
        {
            var cube = CuboidQ.Create(1, 2, 1, 2, 1, 2);
            var spheres = CreateTestSpheres(resolution);
            var output = cube.Difference(spheres);
            output.ShowVitals();
            var spheres2 = spheres.Clone();

            spheres2.Apply(TransformQ.Translation(new Vector3DQ(1, 0, 0)));
            output = output.Difference(spheres2);
            output.ShowVitals();

            var spheres3 = spheres.Clone();
            spheres3.Apply(TransformQ.Translation(new Vector3DQ(0, 1, 0)));
            output = output.Difference(spheres3);
            output.ShowVitals();

            var spheres4 = spheres.Clone();
            spheres4.Apply(TransformQ.Translation(new Vector3DQ(0, 0, 1)));
            output = output.Difference(spheres4);
            output.ShowVitals();

            var spheres5 = spheres.Clone();
            spheres5.Apply(TransformQ.Translation(new Vector3DQ(0, 1, 1)));
            output = output.Difference(spheres5);
            output.ShowVitals();

            var spheres6 = spheres.Clone();
            spheres6.Apply(TransformQ.Translation(new Vector3DQ(1, 0, 1)));
            output = output.Difference(spheres6);
            output.ShowVitals();

            var spheres7 = spheres.Clone();
            spheres7.Apply(TransformQ.Translation(new Vector3DQ(1, 1, 0)));
            output = output.Difference(spheres7);
            output.ShowVitals();

            var spheres8 = spheres.Clone();
            spheres8.Apply(TransformQ.Translation(new Vector3DQ(1, 1, 1)));
            output = output.Difference(spheres8);

            output.ShowSegmentLengths();
            output.ShowVitals();

            PntFileQ.Export(output, $"Pnt/SphereDifference8B {resolution}");
            WavefrontFileQ.Export(output, $"Wavefront/SphereDifference8B {resolution}");
            //WavefrontFile.Export(spheres3A, $"Wavefront/Sphere3 {resolution}");
            //WavefrontFileGroups.ExportByClusters(output, "Wavefront/Clusters");
            {
                var test = WireFrameMeshQ.Create();
                var openEdges = output.Triangles.SelectMany(t => t.OpenEdges);
                //Console.WriteLine($"Triangles {string.Join(",", output.Triangles.Select(t => t.Key))}");
                Console.WriteLine($"Open edges {string.Join(",", openEdges.Select(o => o.Segment))}");
                Console.WriteLine($"Open edges {string.Join(",", openEdges.Select(o => $"[{o.A.PositionObject.Point}<{o.A.PositionObject.Id}>, {o.B.PositionObject.Point}<{o.B.PositionObject.Id}>]"))}");
                Console.WriteLine($"Open edges {string.Join(",", openEdges.Select(o => $"[{o.A.Normal}<{o.A.PositionObject.Id}>, {o.B.Normal}<{o.B.PositionObject.Id}>]"))}");
                test.AddRangeTriangles(openEdges.Select(e => e.Plot), "", 0);
                WavefrontFileQ.Export(test, $"Wavefront/TagOpenEdges");
            }
        }

        private void CubeSphereTestTwo(int resolution)
        {

            var output = PntFileQ.Import(WireFrameMeshQ.Create, $"Pnt/SphereDifference7 {resolution}");
            output.ShowVitals();
            var spheres = CreateTestSpheres(resolution);

            var spheres8 = spheres.Clone();
            spheres8.Apply(TransformQ.Translation(new Vector3DQ(1, 1, 1)));
            output = output.Difference(spheres8);

            output.ShowSegmentLengths();
            output.ShowVitals();

            //var preFragments = output.Triangles.Where(t => t.Id == 2728611 || t.Id == 2601493);
            //Console.WriteLine($"Prefragments {preFragments.Count()}");
            //{
            //    var test = WireFrameMesh.Create();
            //    test.AddRangeTriangles(preFragments.Select(f => f.Triangle));
            //    WavefrontFile.Export(test, "Wavefront/Prefragments");
            //}

            PntFileQ.Export(output, $"Pnt/SphereDifference8 {resolution}");
            WavefrontFileQ.Export(output, $"Wavefront/SphereDifference8 {resolution}");
            {
                var test = WireFrameMeshQ.Create();
                var openEdges = output.Triangles.SelectMany(t => t.OpenEdges);
                Console.WriteLine($"Open edges {string.Join(",", openEdges.Select(o => o.Segment))}");
                Console.WriteLine($"Open edges {string.Join(",", openEdges.Select(o => $"[{o.A.PositionObject.Point}<{o.A.PositionObject.Id}>, {o.B.PositionObject.Point}<{o.B.PositionObject.Id}>]"))}");
                Console.WriteLine($"Open edges {string.Join(",", openEdges.Select(o => $"[{o.A.Normal}<{o.A.PositionObject.Id}>, {o.B.Normal}<{o.B.PositionObject.Id}>]"))}");
                test.AddRangeTriangles(openEdges.Select(e => e.Plot), "", 0);
                WavefrontFileQ.Export(test, $"Wavefront/TagOpenEdges");
            }
        }

        private IWireFrameMeshQ CreateTestSpheres(int resolution)
        {
            var sphere = SphereQ.Create(1, resolution);
            var sphere2 = sphere.Clone();
            var sphere3 = sphere.Clone();
            var sphere4 = sphere.Clone();
            var sphere5 = sphere.Clone();
            var sphere6 = sphere.Clone();

            sphere.Apply(TransformQ.Scale(0.70));
            sphere2.Apply(TransformQ.Scale(0.65));
            sphere3.Apply(TransformQ.Scale(0.60));
            sphere4.Apply(TransformQ.Scale(0.55));
            sphere5.Apply(TransformQ.Scale(0.75));
            sphere6.Apply(TransformQ.Scale(0.80));

            var spheres = sphere;
            spheres.AddGrid(sphere2);
            spheres.AddGrid(sphere3);
            spheres.AddGrid(sphere4);
            spheres.AddGrid(sphere5);
            spheres.AddGrid(sphere6);

            return spheres;
        }

        private IWireFrameMeshQ CreateTestSpheres2(int resolution)
        {
            var sphere = SphereQ.Create(1, resolution);
            var sphere2 = sphere.Clone();
            var sphere3 = sphere.Clone();
            var sphere4 = sphere.Clone();
            var sphere5 = sphere.Clone();

            sphere.Apply(TransformQ.Scale(0.70));
            sphere2.Apply(TransformQ.Scale(0.65));
            sphere3.Apply(TransformQ.Scale(0.60));
            sphere4.Apply(TransformQ.Scale(0.55));
            sphere5.Apply(TransformQ.Scale(0.75));

            var spheres = sphere;
            spheres.AddGrid(sphere2);
            spheres.AddGrid(sphere3);
            spheres.AddGrid(sphere4);
            spheres.AddGrid(sphere5);

            return spheres;
        }

        private IWireFrameMeshQ NormalOverlay(IWireFrameMeshQ input, double radius)
        {
            var output = WireFrameMeshQ.Create();

            foreach (var positionNormal in input.Positions.SelectMany(p => p.PositionNormals))
            {
                output.AddTriangle(
                    positionNormal.Position, Vector3DQ.Zero, 
                    positionNormal.Position + 0.5 * radius * positionNormal.Normal.Direction, Vector3DQ.Zero, 
                    positionNormal.Position + radius * positionNormal.Normal.Direction, Vector3DQ.Zero, "", 0);
            }

            return output;
        }
    }
}
