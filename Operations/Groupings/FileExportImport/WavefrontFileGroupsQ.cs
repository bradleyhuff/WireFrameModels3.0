using BaseObjects;
using Collections.WireFrameMesh.Basics;
using Collections.WireFrameMesh.BasicWireFrameMesh;
using Collections.WireFrameMesh.Interfaces;
using FileExportImport;
using Operations.Groupings.Basics;
using Console = BaseObjects.Console;

namespace Operations.Groupings.FileExportImport
{
    public static class WavefrontFileGroupsQ
    {
        public static void ExportByFaces(IWireFrameMeshQ mesh, string fileName)
        {
            ExportByFaces(mesh, o => o, fileName);
        }

        public static void ExportByFaces(IWireFrameMeshQ mesh, Func<IWireFrameMeshQ, IWireFrameMeshQ> overlay, string fileName)
        {
            var faces = GroupingCollectionQ.ExtractFaces(mesh.Triangles).ToArray();

            Console.WriteLine();
            Console.WriteLine($"Faces {faces.Count()} [{string.Join(",", faces.Select(s => s.Triangles.Count()))}]", ConsoleColor.Cyan, ConsoleColor.DarkBlue);
            Console.WriteLine();
            var meshes = faces.Select(s => s.Create());
            WavefrontFileQ.Export(meshes.Select(m => overlay(m)), fileName);
        }

        public static void ExportBySurfaces(IWireFrameMeshQ mesh, string fileName)
        {
            ExportBySurfaces(mesh, o => o, fileName);
        }

        public static void ExportBySurfaces(IWireFrameMeshQ mesh, Func<IWireFrameMeshQ, IWireFrameMeshQ> overlay, string fileName)
        {
            var surfaces = GroupingCollectionQ.ExtractSurfaces(mesh.Triangles).ToArray();

            Console.WriteLine();
            Console.WriteLine($"Surfaces {surfaces.Count()} [{string.Join(",", surfaces.Select(s => s.Triangles.Count()))}]", ConsoleColor.Cyan, ConsoleColor.DarkBlue);
            Console.WriteLine();
            var meshes = surfaces.Select(s => s.Create());

            //foreach (var element in meshes)
            //{
            //    BaseObjects.Console.WriteLine("Surface Position cardinalities", ConsoleColor.Green);
            //    BaseObjects.Console.WriteLine(element.Positions.GroupCounts(g => g.Cardinality).DisplayByLine());
            //    BaseObjects.Console.WriteLine("Surface AB Adjacency counts", ConsoleColor.Green);
            //    BaseObjects.Console.WriteLine(element.Triangles.Select(t => t.ABadjacents).GroupCounts(g => g.Count).DisplayByLine());
            //    BaseObjects.Console.WriteLine("Surface BC Adjacency counts", ConsoleColor.Green);
            //    BaseObjects.Console.WriteLine(element.Triangles.Select(t => t.BCadjacents).GroupCounts(g => g.Count).DisplayByLine());
            //    BaseObjects.Console.WriteLine("Surface CA Adjacency counts", ConsoleColor.Green);
            //    BaseObjects.Console.WriteLine(element.Triangles.Select(t => t.CAadjacents).GroupCounts(g => g.Count).DisplayByLine());
            //    BaseObjects.Console.WriteLine();
            //}

            WavefrontFileQ.Export(meshes.Select(m => overlay(m)), fileName);
        }

        public static void ExportByClusters(IWireFrameMeshQ mesh, string fileName)
        {
            ExportByClusters(mesh, o => o, fileName);
        }

        public static void ExportByClusters(IWireFrameMeshQ mesh, Func<IWireFrameMeshQ, IWireFrameMeshQ> overlay, string fileName)
        {
            var clusters = GroupingCollectionQ.ExtractClusters(mesh.Triangles).ToArray();

            Console.WriteLine();
            Console.WriteLine($"Clusters {clusters.Count()} [{string.Join(",", clusters.Select(s => s.Triangles.Count()))}]", ConsoleColor.Cyan, ConsoleColor.DarkBlue);
            Console.WriteLine();
            var meshes = clusters.Select(s => s.Create());
            WavefrontFileQ.Export(meshes.Select(m => overlay(m)), fileName);
        }

        public static void ExportByFolds(IWireFrameMeshQ mesh, string fileName)
        {
            ExportByFolds(mesh, o => o, fileName);
        }

        public static void ExportByFolds(IWireFrameMeshQ mesh, Func<IWireFrameMeshQ, IWireFrameMeshQ> overlay, string fileName)
        {
            var folds = GroupingCollectionQ.ExtractFolds(mesh.Triangles).ToArray();

            Console.WriteLine();
            Console.WriteLine($"Folds {folds.Count()} [{string.Join(",", folds.Select(s => s.Triangles.Count()))}]", ConsoleColor.Cyan, ConsoleColor.DarkBlue);
            Console.WriteLine();
            var meshes = folds.Select(s => s.Create());
            WavefrontFileQ.Export(meshes.Select(m => overlay(m)), fileName);
        }

        public static void ExportByFaceFolds(IWireFrameMeshQ mesh, string fileName)
        {
            ExportByFaceFolds(mesh, o => o, fileName);
        }

        public static void ExportByFaceFolds(IWireFrameMeshQ mesh, Func<IWireFrameMeshQ, IWireFrameMeshQ> overlay, string fileName)
        {
            var faces = GroupingCollectionQ.ExtractFaces(mesh.Triangles).ToArray();
            var folds = faces.SelectMany(f => GroupingCollectionQ.ExtractFolds(f)).ToArray();

            Console.WriteLine();
            Console.WriteLine($"Folds {folds.Count()} [{string.Join(",", folds.Select(s => s.Triangles.Count()))}]", ConsoleColor.Cyan, ConsoleColor.DarkBlue);
            Console.WriteLine();
            var meshes = folds.Select(s => s.Create());
            WavefrontFileQ.Export(meshes.Select(m => overlay(m)), fileName);
        }

        public static void ExportByTraces(IWireFrameMeshQ mesh, string fileName)
        {
            ExportByTraces(mesh, o => o, fileName);
        }

        public static void ExportByTraces(IWireFrameMeshQ mesh, Func<IWireFrameMeshQ, IWireFrameMeshQ> overlay, string fileName)
        {
            var traces = mesh.Triangles.GroupBy(t => t.Trace).ToArray();

            Console.WriteLine();
            Console.WriteLine($"Traces {traces.Count()} [{string.Join(",", traces.Select(t => t.Key))}]", ConsoleColor.Cyan, ConsoleColor.DarkBlue);
            Console.WriteLine();
            var meshes = traces.Select(t => new { Trace = t.Key, Mesh = CreateTraceMesh(t)});
            foreach(var m in meshes)
            {
                WavefrontFileQ.Export(overlay(m.Mesh), $"{fileName}-{m.Trace}");
            }
        }

        private static IWireFrameMeshQ CreateTraceMesh(IEnumerable<PositionTriangleQ> t)
        {
            var output = WireFrameMeshQ.Create();
            output.AddRangeTriangles(t, "", 0);

            return output;
        }
    }
}
