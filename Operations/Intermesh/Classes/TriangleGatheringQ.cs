using BaseObjects;
using BasicObjects.GeometricObjects;
using Collections.Buckets;
using Collections.Threading;
using Operations.Basics;
using Operations.Intermesh.Basics;

namespace Operations.Intermesh.Classes
{
    internal class TriangleGatheringQ
    {
        internal static void Action(IEnumerable<IntermeshTriangleQ> intermeshTriangles)
        {
            var start = DateTime.Now;
            var gatheringState = new GatheringState(intermeshTriangles);
            var gatheringIterator = new Iterator<IntermeshTriangleQ>(intermeshTriangles.ToArray());
            gatheringIterator.Run<GatheringState, GatheringThread>(GatheringAction, gatheringState);
            AssignIntersectionNodes(intermeshTriangles);
            if (!Mode.ThreadedRun) ConsoleLog.WriteLine($"Triangle gathering. Elapsed time {(DateTime.Now - start).TotalSeconds} seconds. Threads {gatheringState.Threads}");
        }

        internal static void ActionSingle(IEnumerable<IntermeshTriangleQ> intermeshTriangles)
        {
            var start = DateTime.Now;
            var gatheringState = new GatheringState(intermeshTriangles);
            var gatheringIterator = new Iterator<IntermeshTriangleQ>(intermeshTriangles.ToArray());
            gatheringIterator.RunSingle<GatheringState, GatheringThread>(GatheringAction, gatheringState);
            AssignIntersectionNodes(intermeshTriangles);
            if (!Mode.ThreadedRun) ConsoleLog.WriteLine($"Triangle gathering. Elapsed time {(DateTime.Now - start).TotalSeconds} seconds.");
        }

        private static void GatheringAction(IntermeshTriangleQ triangle, GatheringThread threadState, GatheringState state)
        {
            var boxMatches = state.Bucket.Fetch(triangle, BoxBucket.MARGINS).Where(m => m.Id != triangle.Id);
            var planarMatches = boxMatches.Where(b => triangle.Triangle.Plane.Intersects(b.Box.Margin(BoxBucket.MARGINS)));

            triangle.Gathering.AddRange(planarMatches);
        }

        private static void AssignIntersectionNodes(IEnumerable<IntermeshTriangleQ> intermeshTriangles)
        {
            foreach (var element in intermeshTriangles)
            {
                foreach (var gathering in element.Gathering)
                {
                    if (element.GatheringSets.ContainsKey(gathering.Id)) { continue; }
                    var intersection = new Basics.IntermeshIntersectionQ();
                    element.GatheringSets[gathering.Id] = intersection;
                    gathering.GatheringSets[element.Id] = intersection;
                }
            }
        }

        private class GatheringThread : BaseThreadState
        {
        }

        private class GatheringState : BaseState<GatheringThread>
        {
            public GatheringState(IEnumerable<IntermeshTriangleQ> triangles)
            {
                Bucket = new BoxBucketQ<IntermeshTriangleQ>(triangles.ToArray());
            }

            public BoxBucketQ<IntermeshTriangleQ> Bucket { get; }
        }
    }
}
