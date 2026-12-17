using BaseObjects;
using BaseObjects.Math;
using BasicObjects;
using BasicObjects.GeometricObjects;
using BasicObjects.MathExtensions;
using Collections.Buckets;
using Collections.WireFrameMesh.Basics;
using Collections.WireFrameMesh.BasicWireFrameMesh;
using Collections.WireFrameMesh.Interfaces;
using FileExportImport;
using Operations.Groupings.Basics;
using Operations.Groupings.FileExportImport;
using Operations.ParallelSurfaces.Internals;
using System.Linq;
using Console = BaseObjects.Console;

namespace Operations.Basics
{
    public static class GridStatusQ
    {
        public static void ShowSegmentLengths(this IWireFrameMeshQ mesh, ConsoleColor color = ConsoleColor.Gray)
        {
            Console.WriteLine();
            Console.WriteLine("Segment lengths", ConsoleColor.Yellow);
            var segments = mesh.Triangles.SelectMany(t => t.Edges).DistinctBy(s => s.Key, Combination2Comparer.Comparer).ToArray();
            Console.WriteLine(segments.GroupCountAccumulates(
                p => (int)Quadruple.Floor(3 * Quadruple.Log10(Point3DQ.Distance(p.A.Position, p.B.Position))).ToDouble(), 
                (key, count, accumulate) => [Quadruple.Pow(10, key / 3.0).ToString("E3") , count.ToString("#,##0"), accumulate.ToString("#,##0")])
                .DisplayByLine());
            Console.WriteLine();
        }

        public static void ShowVitals(this IWireFrameMeshQ mesh)
        {
            var clusters = GroupingCollectionQ.ExtractClusters(mesh.Triangles);
            var surfaces = GroupingCollectionQ.ExtractSurfaces(mesh.Triangles);
            var faces = GroupingCollectionQ.ExtractFaces(mesh.Triangles);

            //WavefrontFileGroups.ExportBySurfaces(mesh, $"Wavefront/VitalSurfaces");

            Console.WriteLine($"Clusters {clusters.Count()}  Surfaces {surfaces.Count()}  Faces {faces.Count()}", ConsoleColor.Yellow);
            Console.WriteLine();
            BaseObjects.Console.WriteLine("Position cardinalities", ConsoleColor.Yellow);
            BaseObjects.Console.WriteLine(mesh.Positions.GroupCounts(g => g.Cardinality).DisplayByLine());
            BaseObjects.Console.WriteLine("AB Adjacency counts", ConsoleColor.Yellow);
            BaseObjects.Console.WriteLine(mesh.Triangles.Select(t => t.ABadjacents).GroupCounts(g => g.Count).DisplayByLine());
            BaseObjects.Console.WriteLine("BC Adjacency counts", ConsoleColor.Yellow);
            BaseObjects.Console.WriteLine(mesh.Triangles.Select(t => t.BCadjacents).GroupCounts(g => g.Count).DisplayByLine());
            BaseObjects.Console.WriteLine("CA Adjacency counts", ConsoleColor.Yellow);
            BaseObjects.Console.WriteLine(mesh.Triangles.Select(t => t.CAadjacents).GroupCounts(g => g.Count).DisplayByLine());

            var tags = mesh.Triangles.Where(t => t.AdjacentAnyCount < 3 && t.Triangle.MaxEdge.Length > 0.0);
            var openEdges = tags.Select(t => new { t, t.OpenEdges }).ToArray();
            if (openEdges.Length == 0) { Console.WriteLine("No open edges"); return; }
            Console.WriteLine($"Open edges {openEdges.Length}");
            WavefrontFileQ.Export(tags.SelectMany(t => t.OpenEdges).DistinctBy(e => e.Id), $"Wavefront/OpenEdges/OpenEdges-{openEdges.Length}");
            WavefrontFileQ.Export(mesh, $"Wavefront/OpenEdges/Grid-{openEdges.Length}");

            var positions = new BoxBucketQ<PositionQ>(mesh.Positions);

            foreach (var openEdge in openEdges)
            {
                Console.WriteLine($"Open edge Triangle {openEdge.t.Id} Tag {openEdge.t.Tag} Length {openEdge.t.Triangle.MaxEdge.Length.ToString("E3")} Aspect {openEdge.t.Triangle.AspectRatio.ToString("E3")} Height {openEdge.t.Triangle.MinHeight.ToString("E3")}\n{string.Join("\n",
                    openEdge.OpenEdges.Select(o => $"{o.Edge.ToString()} Key {o.Key} Segment {o.Segment}"))}\n", ConsoleColor.Red);
            }
        }

        public static void ShowSmallDistances(this IWireFrameMeshQ mesh)
        {
            var bucket = new BoxBucketQ<PositionQ>(mesh.Positions);
            var counts = new Dictionary<int, int>();
            foreach(var position in mesh.Positions)
            {
                var nearbyPoints = bucket.Fetch(new Rectangle3DQ(position.Point, 1e-6)).Where(p => p.Id != position.Id && Point3DQ.Distance(p.Point, position.Point) < 1e-7).ToArray();

                if (!counts.ContainsKey(nearbyPoints.Length)) { counts[nearbyPoints.Length] = 0; }
                counts[nearbyPoints.Length]++;
            }

            foreach (var pair in counts.OrderBy(p => p.Key))
            {
                Console.WriteLine($"{pair.Key}: {pair.Value}");
            }
        }
    }
}
