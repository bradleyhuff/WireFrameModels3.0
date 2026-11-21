using BaseObjects;
using BasicObjects.GeometricObjects;
using Collections.Buckets;
using Collections.Threading;
using Collections.WireFrameMesh.Basics;
using Collections.WireFrameMesh.BasicWireFrameMesh;
using Collections.WireFrameMesh.Interfaces;
using FileExportImport;
using Operations.Basics;
using Operations.Groupings.Basics;
using Operations.Groupings.FileExportImport;
using Operations.Intermesh;
using Operations.Intermesh.Classes.Support.ExtractFillTriangles;
using Operations.ParallelSurfaces.Basics;
using Operations.SetOperators;
using Console = BaseObjects.Console;

namespace Operations.ParallelSurfaces
{
    public static class FacePlateTrimming
    {
        public static void PlateTrim(this IEnumerable<ClusterSet> clusters)
        {
            DateTime start = DateTime.Now;
            Mode.ThreadedRun = true;
            ConsoleLog.Push("Cluster plate trim");

            var clusterState = new ClusterState();
            var clusterIterator = new Iterator<ClusterSet>(clusters.ToArray());
            clusterIterator.Run<ClusterState, ClusterThread>(ClusterAction, clusterState, 1, 1);

            ConsoleLog.Pop();
            //ConsoleLog.WriteLine($"Cluster plate trim: Clusters {clusters.Count()} Simple {SimpleFillStrategyOLD.Count} NearDegenerate {NearDegenerateFillStrategyOLD.Count} Complex {ComplexFillStrategyOLD.Count} Elapsed time {(DateTime.Now - start).TotalSeconds} seconds.");
            Mode.ThreadedRun = true;
        }

        public static int Set { get; set; }

        private static void ClusterAction(ClusterSet cluster, ClusterThread threadState, ClusterState state)
        {
            DateTime start = DateTime.Now;

            var disjointSets = cluster.Faces.Select(f => f.FacePlate).DisjointGroupsCombined().ToArray();
            IWireFrameMesh difference = null;
            try
            {
                cluster.TrimmedClusterGrid = WireFrameMesh.Create();
                GridIntermesh.ClusterId = cluster.Id;
                difference = cluster.Cluster.Create();
                //var screens = cluster.Faces.Select(f => f.FaceScreen).ToArray();
                int i = 0;
                foreach (var set in disjointSets)
                {
                    //Sets.ToRemoveTags = i != 1 && i != 2 && i != 3;
                    Set = i;
                    Console.WriteLine($"Set {i}");
                    difference = difference.Difference(set);
                    //WavefrontFile.Export(difference, $"Wavefront/Difference/Set-{FacePlateTrimming.Set}");
                    i++;
                }
                //difference.IntermeshSingle();
                //SurfaceScreen(difference, screens);
                difference.ShowVitals();

                cluster.TrimmedClusterGrid = difference;
                if (!cluster.TrimmedClusterGrid.Triangles.Any()) cluster.OriginalClusterGrid = cluster.Cluster.Create();

            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message, ConsoleColor.Red);
            }
            var clusters = GroupingCollection.ExtractClusters(difference.Triangles);
            Console.WriteLine($"Cluster {cluster.Id} Disjoint sets {disjointSets.Length} Triangles {cluster.TrimmedClusterGrid.Triangles.Count} Clusters [{string.Join(",", clusters.Select(c => c.Triangles.Count()))}] Thread {threadState.ThreadId} Elapsed time {(DateTime.Now - start).TotalSeconds} seconds.",
                cluster.TrimmedClusterGrid.Triangles.Count > 0 ? ConsoleColor.Black : ConsoleColor.White,
                cluster.TrimmedClusterGrid.Triangles.Count > 0 ? (clusters.Count() == 1 ? ConsoleColor.Green : ConsoleColor.Yellow) : ConsoleColor.Red);
        }

        private static void SurfaceScreen(IWireFrameMesh difference, IWireFrameMesh[] screens)
        {
            return;
            var bucket = new BoxBucket<PositionTriangle>(difference.Triangles);
            var surfaces = GroupingCollection.ExtractSurfaces(difference.Triangles).ToArray();
            for (int i = 0; i < surfaces.Length; i++)
            {
                foreach (var triangle in surfaces[i].Triangles) { triangle.Tag = i; }
            }

            var removedSurfaces = new Dictionary<int, bool>();
            int ii = 0;
            foreach (var screen in screens)
            {
                //WavefrontFile.Export(screen, $"Wavefront/Difference/Screen-{ii}");
                ii++;
                foreach (var screenTriangle in screen.Triangles)
                {
                    var matches = bucket.Fetch(screenTriangle).ToArray();
                    foreach (var match in matches)
                    {
                        if (removedSurfaces.ContainsKey(match.Tag)) { continue; }
                        var intersections = Triangle3D.LineSegmentIntersections(match.Triangle, screenTriangle.Triangle);
                        if (intersections.Any())
                        {
                            if (!removedSurfaces.ContainsKey(match.Tag))
                            {
                                removedSurfaces[match.Tag] = true;
                                difference.RemoveAllTriangles(surfaces[match.Tag].Triangles);
                            }
                        }
                    }
                }
            }

            //if (surfaces.Count() > 1) { difference.RemoveAllTriangles(surfaces[1].Triangles); }

            //difference = surfaces.First().Create();
        }
        private class ClusterThread : BaseThreadState
        {
        }

        private class ClusterState : BaseState<ClusterThread>
        {

        }
    }
}
