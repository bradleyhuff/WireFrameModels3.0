using BaseObjects;
using BaseObjects.Math;
using BaseObjects.Transformations;
using BasicObjects.GeometricObjects;
using BasicObjects.MathExtensions;
using Collections.WireFrameMesh.Basics;
using Collections.WireFrameMesh.Interfaces;
using FileExportImport;
using Operations.Basics;
using Operations.Groupings.Basics;
using Operations.Groupings.FileExportImport;
using Operations.Intermesh;
using Operations.ParallelSurfaces;
using Operations.Regions;
using Operations.Diagnostics.Intermesh;
using Console = BaseObjects.Console;

namespace Operations.SetOperators
{
    public static class SetsQ
    {
        public static IWireFrameMeshQ Difference(this IWireFrameMeshQ gridA, IWireFrameMeshQ gridB)
        {
            return Run("Difference", gridA, gridB, (a, b) => (a == Region.OnBoundary && b == Region.Exterior) || (a == Region.Interior && b == Region.OnBoundary));
        }

        public static IWireFrameMeshQ Intersection(this IWireFrameMeshQ gridA, IWireFrameMeshQ gridB)
        {
            return Run("Intersection", gridA, gridB, (a, b) => (a == Region.OnBoundary && b != Region.Exterior) || (a != Region.Exterior && b == Region.OnBoundary));
        }

        public static IWireFrameMeshQ Union(this IWireFrameMeshQ gridA, IWireFrameMeshQ gridB)
        {
            return Run("Union", gridA, gridB, (a, b) => (a == Region.OnBoundary && b != Region.Interior) || (a != Region.Interior && b == Region.OnBoundary));
        }

        private static int count = 1;

        public static IWireFrameMeshQ Sum(this IWireFrameMeshQ gridA, IWireFrameMeshQ gridB)
        {
            return Run("Sum", gridA, gridB, (a, b) => true);
        }
        private static IWireFrameMeshQ Run(string note, IWireFrameMeshQ gridA, IWireFrameMeshQ gridB, Func<Region, Region, bool> includeGroup)
        {
            ConsoleLog.MaximumLevels = 8;

            DateTime start = DateTime.Now;
            if (!Mode.ThreadedRun) ConsoleLog.Push(note);
            //WavefrontFile.Export(gridB, $"Wavefront/RemainingGroups/Set-{FacePlateTrimming.Set}/Difference");
            var sum = CombineAndMark(gridA, gridB, out SpaceQ space);
            if (Mode.ThreadedRun)
            {
                sum.IntermeshSingle();
            }
            else
            {
                sum.Intermesh();
            }

            var surfaces = GroupingCollectionQ.ExtractSurfaces(sum.Triangles).ToArray();

            //Console.WriteLine($"Surfaces {surfaces.Count()} [{string.Join(",", surfaces.Select(s => s.Triangles.Count()))}]", ConsoleColor.Cyan, ConsoleColor.DarkBlue);

            count++;

            var groups = SurfaceExtraction(sum);
            var remainingGroups = TestAndRemoveSurfaces(sum, groups, space, includeGroup);
            IncludedGroupInverts(remainingGroups);

            //ConsoleLog.MaximumLevels = 8;
            //sum.RemoveShortSegments(1e-6);
            //sum.RemoveCollinearEdgePoints();
            //sum.RemoveCoplanarSurfacePoints();

            FoldPrimming(sum);
            int removedTags = RemoveTags(sum);
            //if (removedTags > 0) { BaseObjects.Console.WriteLine($"Tags removed {removedTags}", ConsoleColor.White, ConsoleColor.Red); }

            int removedSpikes = RemoveSpikes(sum);
            //if (removedSpikes > 0) { BaseObjects.Console.WriteLine($"Spikes removed {removedSpikes}", ConsoleColor.Black, ConsoleColor.Yellow); }

            if (!Mode.ThreadedRun) ConsoleLog.Pop();
            if (!Mode.ThreadedRun) ConsoleLog.WriteLine($"{note}: Elapsed time {(DateTime.Now - start).TotalSeconds.ToString("#,##0.00")} seconds.\n");
            ConsoleLog.MaximumLevels = 1;
            return sum;
        }

        public static bool OutputGroups { get; set; } = false;

        private static IWireFrameMeshQ CombineAndMark(IWireFrameMeshQ gridA, IWireFrameMeshQ gridB, out SpaceQ space)
        {
            var start = DateTime.Now;

            foreach (var triangle in gridA.Triangles) { triangle.Tag = 1; }
            foreach (var triangle in gridB.Triangles) { triangle.Tag = 2; }

            space = new SpaceQ(gridA.Triangles.Select(t => t).Concat(gridB.Triangles.Select(t => t)).ToArray());

            var result = gridA.Clone();
            result.AddGrid(gridB);
            if (!Mode.ThreadedRun) ConsoleLog.WriteLine($"Combine and mark: Elapsed time {(DateTime.Now - start).TotalSeconds.ToString("#,##0.00")} seconds.");
            return result;
        }

        private static GroupingCollectionQ[] SurfaceExtraction(IWireFrameMeshQ intermesh)
        {
            var start = DateTime.Now;
            var surfaces = GroupingCollectionQ.ExtractSurfaces(intermesh.Triangles).ToArray();
            ConsoleLog.WriteLine($"Surface extraction: Groups {surfaces.Length} Elapsed time {(DateTime.Now - start).TotalSeconds.ToString("#,##0.00")} seconds.");
            return surfaces;
        }

        private static GroupingCollectionQ[] ClusterExtraction(IWireFrameMeshQ intermesh)
        {
            var start = DateTime.Now;
            var clusters = GroupingCollectionQ.ExtractClusters(intermesh.Triangles).ToArray();
            ConsoleLog.WriteLine($"Cluster extraction: Groups {clusters.Length} Elapsed time {(DateTime.Now - start).TotalSeconds.ToString("#,##0.00")} seconds.");
            return clusters;
        }

        private static List<GroupingCollectionQ> TestAndRemoveSurfaces(IWireFrameMeshQ grid, GroupingCollectionQ[] surfaces, SpaceQ space, Func<Region, Region, bool> includeGroup)
        {
            var start = DateTime.Now;
            var remainingSurfaces = new List<GroupingCollectionQ>();
            foreach (var surface in surfaces)
            {
                var testTriangle = GetTestTriangle(surface.Triangles);
                if (testTriangle?.Triangle?.Center is null)
                {
                    continue;
                }

                if (surface.Triangles.Count() < 2)
                {
                    //BaseObjects.Console.WriteLine($"Remove surface by-pass Triangle id: {surface.Triangles.First().Id}: {surface.Triangles.Count()}",ConsoleColor.Black, ConsoleColor.Yellow);
                    remainingSurfaces.Add(surface);
                    continue;
                }
                var tag1Region = Region.OnBoundary;
                var tag2Region = Region.OnBoundary;
                var tag = testTriangle.Tag;

                    if (tag == 1) { tag2Region = space.RegionOfPoint(testTriangle.Triangle.Center, 2); }
                    if (tag == 2) { tag1Region = space.RegionOfPoint(testTriangle.Triangle.Center, 1); }

                if (!includeGroup(tag1Region, tag2Region))
                {
                    grid.RemoveAllTriangles(surface.Triangles);
                }
                else
                {
                    remainingSurfaces.Add(surface);
                }
            }
            if (!Mode.ThreadedRun) ConsoleLog.WriteLine($"Test and remove surfaces: Remaining surfaces {remainingSurfaces.Count} Elapsed time {(DateTime.Now - start).TotalSeconds.ToString("#,##0.00")} seconds.");
            return remainingSurfaces;
        }

        private static void IncludedGroupInverts(List<GroupingCollectionQ> remainingGroups)
        {
            var start = DateTime.Now;
            var resultShell = new SpaceQ(remainingGroups.SelectMany(g => g.Triangles.Select(t => t.Triangle)).ToArray());
            var inverted = new Dictionary<int, bool>();
            int invertedGroups = 0;
            foreach (var group in remainingGroups)
            {
                var interiorTestPoint = GetInternalTestPoint(group.Triangles);
                if (interiorTestPoint is null || interiorTestPoint.IsNaN)
                {
                    continue;
                }
                var region = resultShell.RegionOfPoint(interiorTestPoint);
                if (region == Region.Exterior)
                {
                    foreach (var triangle in group.Triangles)
                    {
                        if (!inverted.ContainsKey(triangle.A.Id))
                        {
                            triangle.A.Normal = -triangle.A.Normal;
                            inverted[triangle.A.Id] = true;
                        }

                        if (!inverted.ContainsKey(triangle.B.Id))
                        {
                            triangle.B.Normal = -triangle.B.Normal;
                            inverted[triangle.B.Id] = true;
                        }

                        if (!inverted.ContainsKey(triangle.C.Id))
                        {
                            triangle.C.Normal = -triangle.C.Normal;
                            inverted[triangle.C.Id] = true;
                        }
                    }
                    invertedGroups++;
                }
            }
            if (!Mode.ThreadedRun) ConsoleLog.WriteLine($"Included group and invert: Groups inverted {invertedGroups} Elapsed time {(DateTime.Now - start).TotalSeconds.ToString("#,##0.00")} seconds.");
        }

        private const double SpikeThresehold = 1e-5;

        private static PositionTriangleQ GetTestTriangle(IEnumerable<PositionTriangleQ> triangles)
        {
            return triangles.Where(t => t.Triangle.MinHeight > SpikeThresehold).OrderByDescending(t => t.Triangle.Area).FirstOrDefault();
        }

        private static Point3DQ GetInternalTestPoint(IEnumerable<PositionTriangleQ> triangles)
        {
            var triangle = triangles.Where(t => t.Triangle.MinHeight > SpikeThresehold).OrderByDescending(t => t.Triangle.Area).FirstOrDefault();
            if (triangle is null)
            {
                return null;
            }

            var direction = Vector3DQ.Average([triangle.A.Normal, triangle.B.Normal, triangle.C.Normal]);
            return triangle.Triangle.Center + -1e-6 * direction;
        }

        internal static void FoldPrimming(this IWireFrameMeshQ output)
        {
            var start = DateTime.Now;
            var foldedTriangles = output.Triangles.Where(t => t.IsFolded).ToArray();
            if (!foldedTriangles.Any()) { return; }

            var space = new SpaceQ(output.Triangles.Select(t => t.Triangle).ToArray());
            var straightenedNormals = new Dictionary<int, Vector3DQ>();
            foreach (var foldedTriangle in foldedTriangles)
            {
                var principleNormal = foldedTriangle.Triangle.Normal.Direction;
                var testPoint = foldedTriangle.Triangle.Center + 1e-6 * principleNormal;
                var spaceRegion = space.RegionOfPoint(testPoint);
                if (spaceRegion == Region.Interior) { principleNormal = -principleNormal; }

                ApplyPrincipleNormal(straightenedNormals, foldedTriangle.A, principleNormal);
                ApplyPrincipleNormal(straightenedNormals, foldedTriangle.B, principleNormal);
                ApplyPrincipleNormal(straightenedNormals, foldedTriangle.C, principleNormal);
            }

            var replacements = new List<SurfaceTriangleQ>();

            foreach (var foldedTriangle in foldedTriangles)
            {
                Ray3DQ a = PositionNormalQ.GetRay(foldedTriangle.A);
                Ray3DQ b = PositionNormalQ.GetRay(foldedTriangle.B);
                Ray3DQ c = PositionNormalQ.GetRay(foldedTriangle.C);
                if (straightenedNormals.ContainsKey(foldedTriangle.A.Id)) { a = new Ray3DQ(foldedTriangle.A.Position, straightenedNormals[foldedTriangle.A.Id].Direction); }
                if (straightenedNormals.ContainsKey(foldedTriangle.B.Id)) { b = new Ray3DQ(foldedTriangle.B.Position, straightenedNormals[foldedTriangle.B.Id].Direction); }
                if (straightenedNormals.ContainsKey(foldedTriangle.C.Id)) { c = new Ray3DQ(foldedTriangle.C.Position, straightenedNormals[foldedTriangle.C.Id].Direction); }
                replacements.Add(new SurfaceTriangleQ(a, b, c));
            }

            output.RemoveAllTriangles(foldedTriangles);
            output.AddRangeTriangles(replacements, "", 0);

            if (!Mode.ThreadedRun) ConsoleLog.WriteLine($"Fold Priming Elapsed time {(DateTime.Now - start).TotalSeconds.ToString("#,##0.00")} seconds.");
        }

        public static bool ToRemoveTags { get; set; } = true;

        private static int RemoveTags(IWireFrameMeshQ output)
        {
            var start = DateTime.Now;
            var tags = output.Triangles.Where(t => t.AdjacentAnyCount < 3).ToArray();
            //BaseObjects.Console.WriteLine($"Remove \n{string.Join("\n", tags.Select(t => $"{t.Id} {t.Key} {t.Triangle.MinimumHeight.Normal.Magnitude.ToString("E2")}"))}");
            var table = tags.ToDictionary(t => t.Id, t => t);
            while (tags.Any())
            {
                tags = tags.SelectMany(t => t.SingleAdjacents).Where(t => !table.ContainsKey(t.Id)).DistinctBy(t => t.Id).ToArray();
                //BaseObjects.Console.WriteLine($"Remove \n{string.Join("\n", tags.Select(t => $"{t.Id} {t.Key} {t.Triangle.MinimumHeight.Normal.Magnitude.ToString("E2")}"))}");
                foreach (var tag in tags) { table[tag.Id] = tag; }
            }
            output.RemoveAllTriangles(table.Values);
            if (!Mode.ThreadedRun) ConsoleLog.WriteLine($"Remove tags {table.Values.Count} {(DateTime.Now - start).TotalSeconds.ToString("#,##0.00")} seconds.");
            return table.Values.Count;
        }

        private static int RemoveSpikes(IWireFrameMeshQ output)
        {
            int count = 0;
            var clusters = ClusterExtraction(output);
            foreach (var cluster in clusters)
            {
                if (cluster.Triangles.All(t => t.Triangle.MinHeight < SpikeThresehold)) { output.RemoveAllTriangles(cluster.Triangles); count++; }
            }
            return count;
        }

        public static void NearCollinearTrianglePairs(this IWireFrameMeshQ mesh)
        {
            var nearCollinearTriangles = mesh.Triangles.Where(t => t.Triangle.MinHeight < 1e-7);
            //Console.WriteLine($"Near Collinear Triangles: {nearCollinearTriangles.Count()} [{string.Join(",",nearCollinearTriangles.Select(t => t.Id))}]");
            Console.WriteLine($"Near Collinear Triangles: {nearCollinearTriangles.Count()}");
            Console.WriteLine($"Minimum heights: {string.Join(",", nearCollinearTriangles.Select(t => t.Triangle.MinHeight.ToString("e1")))}");
            Console.WriteLine($"Cardinalities  : {string.Join(",", nearCollinearTriangles.Select(t => t.PositionCardinalities))}");
            Console.WriteLine($"Maximum lengths: {string.Join(",", nearCollinearTriangles.Select(t => t.Triangle.MaxEdge.Length.ToString("e1")))}");
            Console.WriteLine($"Adjacent counts: {string.Join(",", nearCollinearTriangles.Select(t => $"({t.ABadjacents.Count}, {t.BCadjacents.Count}, {t.CAadjacents.Count})"))}");

            RunDividingTriangles(mesh);
            var continueRun = RunStartingTriangles(mesh);
            nearCollinearTriangles = mesh.Triangles.Where(t => t.Triangle.MinHeight < 1e-7);
            Console.WriteLine($"Near Collinear Triangles: {nearCollinearTriangles.Count()}");
            while (continueRun)
            {
                RunDividingTriangles(mesh);
                continueRun = RunStartingTriangles(mesh);

                nearCollinearTriangles = mesh.Triangles.Where(t => t.Triangle.MinHeight < 1e-7);
                Console.WriteLine($"Near Collinear Triangles: {nearCollinearTriangles.Count()}");
            }
            Console.WriteLine($"Minimum heights: {string.Join(",", nearCollinearTriangles.Select(t => t.Triangle.MinHeight.ToString("e1")))}");
            Console.WriteLine($"Cardinalities  : {string.Join(",", nearCollinearTriangles.Select(t => t.PositionCardinalities))}");
            Console.WriteLine($"Maximum lengths: {string.Join(",", nearCollinearTriangles.Select(t => t.Triangle.MaxEdge.Length.ToString("e1")))}");
            Console.WriteLine($"Adjacent counts: {string.Join(",", nearCollinearTriangles.Select(t => $"({t.ABadjacents.Count}, {t.BCadjacents.Count}, {t.CAadjacents.Count})"))}");
            mesh.ShowSmallDistances();
        }

        private static void RunDividingTriangles(IWireFrameMeshQ mesh)
        {
            var dividableTriangles = mesh.Triangles.Where(t =>
            {
                if (t.Triangle.MinHeight < 2e-7) { return false; }
                int count = 0;
                if (ABpairQualifies(t)) { count++; }
                if (BCpairQualifies(t)) { count++; }
                if (CApairQualifies(t)) { count++; }
                return count > 1;
            });

            var removals = new List<PositionTriangleQ>();
            var additions = new List<SurfaceTriangleQ>();

            foreach (var triangle in dividableTriangles)
            {
                removals.Add(triangle);

                var centerRay = new Ray3DQ(triangle.Triangle.Center, triangle.Triangle.Normal);

                additions.Add(new SurfaceTriangleQ(PositionNormalQ.GetRay(triangle.A), PositionNormalQ.GetRay(triangle.B), centerRay));
                additions.Add(new SurfaceTriangleQ(PositionNormalQ.GetRay(triangle.B), PositionNormalQ.GetRay(triangle.C), centerRay));
                additions.Add(new SurfaceTriangleQ(PositionNormalQ.GetRay(triangle.C), PositionNormalQ.GetRay(triangle.A), centerRay));
            }

            //Console.WriteLine($"Dividable triangles {dividableTriangles.Count()} Removals {removals.Count} Additions {additions.Count}");

            mesh.RemoveAllTriangles(removals);
            mesh.AddRangeTriangles(additions, "", 0);
        }

        private static bool RunStartingTriangles(IWireFrameMeshQ mesh)
        {
            var startingTriangles = mesh.Triangles.Where(t =>
            {
                if (t.Triangle.MinHeight < 1e-7) { return false; }
                int count = 0;
                if (ABpairQualifies(t)) { count++; }
                if (BCpairQualifies(t)) { count++; }
                if (CApairQualifies(t)) { count++; }
                return count == 1;
            });
            //Console.WriteLine($"Starting triangles {startingTriangles.Count()}");

            var removals = new List<PositionTriangleQ>();
            var additions = new List<SurfaceTriangleQ>();
            foreach (var triangle in startingTriangles)
            {
                var pair = GetPair(triangle);
                //Console.Write($"{triangle.Id} {pair.Id}");
                //Console.WriteLine(Rediagonalize(triangle, pair));
                Rediagonalize(triangle, pair, removals, additions);
            }

            //Console.WriteLine($"Triangles to remove {removals.Count} Triangles to add {additions.Count}");
            if (!removals.Any()) { return false; }
            mesh.RemoveAllTriangles(removals);
            mesh.AddRangeTriangles(additions, "", 0);
            return true;
        }

        private static bool ABpairQualifies(PositionTriangleQ t)
        {
            if (t.ABadjacents.Count() != 1) { return false; }
            var pair = t.ABadjacents.Single();
            if (pair.Triangle.MinHeight > 1e-7) { return false; }

            var side = pair.Triangle.GetEdgeMatch(t.Triangle.EdgeAB.Length);
            if (side == Triangle3DQ.Matching.AB) { return !pair.Triangle.CoverhangsAB; }
            if (side == Triangle3DQ.Matching.BC) { return !pair.Triangle.AoverhangsBC; }
            if (side == Triangle3DQ.Matching.CA) { return !pair.Triangle.BoverhangsCA; }
            return false;
        }

        private static bool BCpairQualifies(PositionTriangleQ t)
        {
            if (t.BCadjacents.Count() != 1) { return false; }
            var pair = t.BCadjacents.Single();
            if (pair.Triangle.MinHeight > 1e-7) { return false; }

            var side = pair.Triangle.GetEdgeMatch(t.Triangle.EdgeBC.Length);
            if (side == Triangle3DQ.Matching.AB) { return !pair.Triangle.CoverhangsAB; }
            if (side == Triangle3DQ.Matching.BC) { return !pair.Triangle.AoverhangsBC; }
            if (side == Triangle3DQ.Matching.CA) { return !pair.Triangle.BoverhangsCA; }
            return false;
        }

        private static bool CApairQualifies(PositionTriangleQ t)
        {
            if (t.CAadjacents.Count() != 1) { return false; }
            var pair = t.CAadjacents.Single();
            if (pair.Triangle.MinHeight > 1e-7) { return false; }

            var side = pair.Triangle.GetEdgeMatch(t.Triangle.EdgeCA.Length);
            if (side == Triangle3DQ.Matching.AB) { return !pair.Triangle.CoverhangsAB; }
            if (side == Triangle3DQ.Matching.BC) { return !pair.Triangle.AoverhangsBC; }
            if (side == Triangle3DQ.Matching.CA) { return !pair.Triangle.BoverhangsCA; }
            return false;
        }
        private static PositionTriangleQ GetPair(PositionTriangleQ t)
        {
            if (ABpairQualifies(t)) { return t.ABadjacents.Single(); }
            if (BCpairQualifies(t)) { return t.BCadjacents.Single(); }
            if (CApairQualifies(t)) { return t.CAadjacents.Single(); }
            return null;
        }

        private static string Rediagonalize(PositionTriangleQ a, PositionTriangleQ b)
        {
            var positions = new[] { a.Positions, b.Positions }.SelectMany(p => p);
            var groups = positions.GroupBy(p => p.Id);
            var edges = groups.Where(g => g.Count() == 2).Select(g => g.First()).ToArray();
            var corners = groups.Where(g => g.Count() == 1).Select(g => g.First()).ToArray();
            if (edges.Length != 2 || corners.Length != 2) { return $"Triangles {a.Id}, {b.Id} are separate."; }

            var edges2 = corners;
            var corners2 = edges;

            var a2 = new[] { edges2[0], edges2[1], corners2[0] };
            var b2 = new[] { edges2[0], edges2[1], corners2[1] };

            var triangleA = new Triangle3DQ(a2[0].Position, a2[1].Position, a2[2].Position);
            var triangleB = new Triangle3DQ(b2[0].Position, b2[1].Position, b2[2].Position);

            var minAB = Quadruple.Min(a.Triangle.MinHeight, b.Triangle.MinHeight);
            var minAB2 = Quadruple.Min(triangleA.MinHeight, triangleB.MinHeight);

            return $"[{a.Triangle.MinHeight.ToString("e1")}, {b.Triangle.MinHeight.ToString("e1")}] => [{triangleA.MinHeight.ToString("e1")}, {triangleB.MinHeight.ToString("e1")}] {(minAB2 * 0.95 > minAB ? "**" : minAB2 > minAB ? "*" : "")}";
        }

        private static void Rediagonalize(PositionTriangleQ a, PositionTriangleQ b, List<PositionTriangleQ> removal, List<SurfaceTriangleQ> additions)
        {
            var positions = new[] { a.Positions, b.Positions }.SelectMany(p => p);
            var groups = positions.GroupBy(p => p.Id);
            var edges = groups.Where(g => g.Count() == 2).Select(g => g.First()).ToArray();
            var corners = groups.Where(g => g.Count() == 1).Select(g => g.First()).ToArray();
            if (edges.Length != 2 || corners.Length != 2) { return; }

            var edges2 = corners;
            var corners2 = edges;

            var a2 = new[] { edges2[0], edges2[1], corners2[0] };
            var b2 = new[] { edges2[0], edges2[1], corners2[1] };

            var triangleA = new Triangle3DQ(a2[0].Position, a2[1].Position, a2[2].Position);
            var triangleB = new Triangle3DQ(b2[0].Position, b2[1].Position, b2[2].Position);

            var minAB = Quadruple.Min(a.Triangle.MinHeight, b.Triangle.MinHeight);
            var minAB2 = Quadruple.Min(triangleA.MinHeight, triangleB.MinHeight);

            if (minAB2 * 0.95 > minAB)
            {
                removal.Add(a);
                removal.Add(b);

                additions.Add(new SurfaceTriangleQ(PositionNormalQ.GetRay(a2[0]), PositionNormalQ.GetRay(a2[1]), PositionNormalQ.GetRay(a2[2])));
                additions.Add(new SurfaceTriangleQ(PositionNormalQ.GetRay(b2[0]), PositionNormalQ.GetRay(b2[1]), PositionNormalQ.GetRay(b2[2])));
            }
        }

        private static void ApplyPrincipleNormal(Dictionary<int, Vector3DQ> straightenedNormals, PositionNormalQ position, Vector3DQ principleNormal)
        {
            if (Vector3DQ.Dot(position.Normal, principleNormal) < 0)
            {
                if (!straightenedNormals.ContainsKey(position.Id))
                {
                    straightenedNormals[position.Id] = principleNormal;
                }
                else
                {
                    straightenedNormals[position.Id] += principleNormal;
                }
            }
        }
    }
}
