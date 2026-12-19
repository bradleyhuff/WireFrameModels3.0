using BaseObjects.Transformations;
using BasicObjects.GeometricObjects;
using BasicObjects.MathExtensions;
using Collections.Buckets;
using Collections.WireFrameMesh.Basics;
using Collections.WireFrameMesh.Interfaces;
using FileExportImport;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Operations.Diagnostics.Intermesh
{
    public static class WireFrameGridDiagnosticsQ
    {
        public static void ShowSurfaceBoundary(this IWireFrameMeshQ mesh)
        {
            var surfaceBoundaryEdges = GetSurfaceBoundaryEdges(mesh.Triangles);
            if (!surfaceBoundaryEdges.Any()) { return; }
            var pointCount = GetPointCount(surfaceBoundaryEdges);
            var summary = new Dictionary<int, int>();

            //var pointCountOne = pointCount.Where(p => p.Value.Count == 1);

            foreach (var pair in pointCount)
            {
                if (!summary.ContainsKey(pair.Value.Count)) { summary[pair.Value.Count] = 0; }
                summary[pair.Value.Count]++;
            }

            var singlePoints = pointCount.Where(p => p.Value.Count == 1).Select(p => p.Value.Single().Positions.Single(s => s.PositionObject.Id == p.Key).PositionObject).ToArray();
            if (!singlePoints.Any()) { return; }
            BaseObjects.Console.WriteLine("Surface boundary [Cardinality, Count]", ConsoleColor.Yellow);
            BaseObjects.Console.WriteLine(string.Join("\n", summary.OrderBy(s => s.Key).Select(s => $"{s.Key}: {s.Value}")), ConsoleColor.Yellow);
            BaseObjects.Console.WriteLine();
            BaseObjects.Console.WriteLine($"Single Points: \n{string.Join("\n", singlePoints.Select(p => $"{p.Id} {p.Point}"))}", ConsoleColor.Yellow);

            var triangleLinks = new Dictionary<int, List<int>>();
            foreach (var point in singlePoints)
            {
                foreach (var triangle in point.Triangles) {
                    if (!triangleLinks.ContainsKey(triangle.Id)) { triangleLinks[triangle.Id] = new List<int>(); }
                    triangleLinks[triangle.Id].Add(point.Id);
                }
            }

            var links = triangleLinks.Select(t => new Combination(t.Value)).DistinctBy(c => c, CombinationComparer.Comparer).Where(l => l.Array.Length > 1);
            if (links.Any()) { BaseObjects.Console.WriteLine($"Links: {string.Join(", ", links)}"); }

        }

        private static Dictionary<int, List<PositionEdgeQ>> GetPointCount(Combination2Dictionary<PositionEdgeQ> edges)
        {
            var pointCount = new Dictionary<int, List<PositionEdgeQ>>();
            foreach (var edge in edges.Values)
            {
                if (!pointCount.ContainsKey(edge.A.PositionObject.Id)) { pointCount[edge.A.PositionObject.Id] = new List<PositionEdgeQ>(); }
                if (!pointCount.ContainsKey(edge.B.PositionObject.Id)) { pointCount[edge.B.PositionObject.Id] = new List<PositionEdgeQ>(); }
                pointCount[edge.A.PositionObject.Id].Add(edge);
                pointCount[edge.B.PositionObject.Id].Add(edge);
            }

            return pointCount;
        }

        private static Combination2Dictionary<PositionEdgeQ> GetSurfaceBoundaryEdges(IEnumerable<PositionTriangleQ> triangles)
        {
            var edges = new Combination2Dictionary<PositionEdgeQ>();
            foreach (var triangle in triangles)
            {
                foreach (var edge in triangle.Edges.Where(e => e.Triangles.Count(t => t.Id != triangle.Id) > 1))
                {
                    if (!edges.ContainsKey(edge.Key)) { edges[edge.Key] = edge; }
                }
            }

            return edges;
        }
    }
}
