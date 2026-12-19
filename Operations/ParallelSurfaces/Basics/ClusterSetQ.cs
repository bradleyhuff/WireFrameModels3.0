using Collections.WireFrameMesh.Interfaces;
using Operations.Groupings.Basics;

namespace Operations.ParallelSurfaces.Basics
{
    public class ClusterSetQ
    {
        private static int _id = 0;
        private static object lockObject = new object();
        public ClusterSetQ(GroupingCollectionQ cluster) 
        { 
            Cluster = cluster;
            lock (lockObject)
            {
                Id = _id++;
            }
        }
        public GroupingCollectionQ Cluster { get; }
        public IWireFrameMeshQ TrimmedClusterGrid { get; set; }
        public IWireFrameMeshQ OriginalClusterGrid { get; set; }

        public int Id { get; }
        public List<FaceSetQ> Faces { get; set; } = new List<FaceSetQ>();
    }
}
