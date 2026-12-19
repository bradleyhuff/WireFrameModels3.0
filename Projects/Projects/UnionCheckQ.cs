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
    internal class UnionCheckQ : ProjectBase
    {
        protected override void RunProject()
        {
            var import = PntFileQ.Import(WireFrameMeshQ.Create, "Pnt/SphereDifference8 64");
            var clusters = import.BuildFacePlateClusters(-0.000200).ToArray();

            clusters.PlateTrim();

            var output = clusters.Select(c => c.TrimmedClusterGrid).Combine();
            WavefrontFileQ.Export(output, "Wavefront/Output");

            output.ShowVitals();
        }

        private void AddCount(int index, Dictionary<int, int> table)
        {
            if (!table.ContainsKey(index)) { table[index] = 0; }
            table[index]++;
        }

        private IWireFrameMeshQ NormalOverlay(IWireFrameMeshQ input, double radius)
        {
            var output = WireFrameMeshQ.Create();

            foreach (var positionNormal in input.Positions.SelectMany(p => p.PositionNormals))
            {
                output.AddTriangle(positionNormal.Position, Vector3DQ.Zero, 
                    positionNormal.Position + 0.5 * radius * positionNormal.Normal.Direction, Vector3DQ.Zero, 
                    positionNormal.Position + radius * positionNormal.Normal.Direction, Vector3DQ.Zero, 
                    "", 0);
            }

            return output;
        }
    }
}
