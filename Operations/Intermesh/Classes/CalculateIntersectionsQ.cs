using BaseObjects;
using BasicObjects.GeometricObjects;
using Collections.Threading;
using Operations.Basics;
using Operations.Intermesh.Basics;

namespace Operations.Intermesh.Classes
{
    internal class CalculateIntersectionsQ
    {
        internal static void Action(IEnumerable<IntermeshTriangleQ> intermeshTriangles)
        {
            DateTime start = DateTime.Now;

            var calculationState = new CalculationState();
            var calculationIterator = new Iterator<IntermeshTriangleQ>(intermeshTriangles.ToArray());
            calculationIterator.Run<CalculationState, CalculationThread>(CalculationAction, calculationState);
            if (!Mode.ThreadedRun) ConsoleLog.WriteLine($"Calculate intersections. Elapsed time {(DateTime.Now - start).TotalSeconds} seconds. Threads {calculationState.Threads}");
        }

        internal static void ActionSingle(IEnumerable<IntermeshTriangleQ> intermeshTriangles)
        {
            DateTime start = DateTime.Now;

            var calculationState = new CalculationState();
            var calculationIterator = new Iterator<IntermeshTriangleQ>(intermeshTriangles.ToArray());
            calculationIterator.RunSingle<CalculationState, CalculationThread>(CalculationAction, calculationState);
            if (!Mode.ThreadedRun) ConsoleLog.WriteLine($"Calculate intersections. Elapsed time {(DateTime.Now - start).TotalSeconds} seconds.");
        }

        private static void CalculationAction(IntermeshTriangleQ triangle, CalculationThread threadState, CalculationState state)
        {
            foreach (var gathering in triangle.Gathering)
            {
                var intersectionSet = triangle.GatheringSets[gathering.Id];
                if (intersectionSet.IsSet) { continue; }
                intersectionSet.IsSet = true;

                var gatheringTriangle = gathering.Triangle;
                var triangleTriangle = triangle.Triangle;
                //if (Rectangle3DQ.Overlaps(gatheringTriangle.Box, triangleTriangle.Box))
                {
                    if (Triangle3DQ.AreCoplanar(triangle.Triangle, gathering.Triangle, 1e-18))
                    {
                        triangleTriangle = triangle.Triangle.ProjectionOnto(gathering.Triangle.Plane);
                    }
                    var intersections = Triangle3DQ.LineSegmentIntersections(triangleTriangle, gatheringTriangle).ToArray();//
                    intersectionSet.Intersections = intersections;
                }
                intersectionSet.IntersectedTriangle = triangle.Triangle;
                intersectionSet.GatheringTriangle = gathering.Triangle;
            }
            foreach (var gathering in triangle.Gathering)
            {
                var intersectionSet = triangle.GatheringSets[gathering.Id];
                var intersections = intersectionSet.Intersections;
                if (intersections is not null && intersections.Any())
                {
                    triangle.IntersectingTriangles.Add(gathering);
                }
            }
        }

        private class CalculationThread : BaseThreadState
        {
        }

        private class CalculationState : BaseState<CalculationThread>
        {
        }

    }
}
