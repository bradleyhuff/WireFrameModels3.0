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
    public static class FacePlateTrimmingQ
    {
        public static void PlateTrim(this IEnumerable<ClusterSetQ> clusters)
        {
            DateTime start = DateTime.Now;
            Mode.ThreadedRun = true;
            ConsoleLog.Push("Cluster plate trim");

            var clusterState = new ClusterState();
            var clusterIterator = new Iterator<ClusterSetQ>(clusters.ToArray());
            clusterIterator.Run<ClusterState, ClusterThread>(ClusterAction, clusterState, 1, 1);

            ConsoleLog.Pop();
            //ConsoleLog.WriteLine($"Cluster plate trim: Clusters {clusters.Count()} Simple {SimpleFillStrategyOLD.Count} NearDegenerate {NearDegenerateFillStrategyOLD.Count} Complex {ComplexFillStrategyOLD.Count} Elapsed time {(DateTime.Now - start).TotalSeconds} seconds.");
            Mode.ThreadedRun = true;
        }

        public static int Set { get; set; }

        private static void ClusterAction(ClusterSetQ cluster, ClusterThread threadState, ClusterState state)
        {
            DateTime start = DateTime.Now;

            var disjointSets = cluster.Faces.Select(f => f.FacePlate).DisjointGroupsCombined().ToArray();
            IWireFrameMeshQ difference = null;
            try
            {
                cluster.TrimmedClusterGrid = WireFrameMeshQ.Create();
                GridIntermesh.ClusterId = cluster.Id;
                difference = cluster.Cluster.Create();
                int i = 0;
                foreach (var set in disjointSets)
                {
                    Set = i;
                    Console.WriteLine($"Set {i}");
                    difference = difference.Difference(set);
                    i++;
                }
                difference.ShowVitals();

                cluster.TrimmedClusterGrid = difference;
                if (!cluster.TrimmedClusterGrid.Triangles.Any()) cluster.OriginalClusterGrid = cluster.Cluster.Create();

            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message, ConsoleColor.Red);
            }
            var clusters = GroupingCollectionQ.ExtractClusters(difference.Triangles);
            Console.WriteLine($"Cluster {cluster.Id} Disjoint sets {disjointSets.Length} Triangles {cluster.TrimmedClusterGrid.Triangles.Count} Clusters [{string.Join(",", clusters.Select(c => c.Triangles.Count()))}] Thread {threadState.ThreadId} Elapsed time {(DateTime.Now - start).TotalSeconds} seconds.",
                cluster.TrimmedClusterGrid.Triangles.Count > 0 ? ConsoleColor.Black : ConsoleColor.White,
                cluster.TrimmedClusterGrid.Triangles.Count > 0 ? (clusters.Count() == 1 ? ConsoleColor.Green : ConsoleColor.Yellow) : ConsoleColor.Red);
        }

        private class ClusterThread : BaseThreadState
        {
        }

        private class ClusterState : BaseState<ClusterThread>
        {

        }
    }
}
