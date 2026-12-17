using BaseObjects;
using Collections.Buckets;
using Collections.WireFrameMesh.Basics;
using Operations.Basics;
using Operations.Intermesh.Basics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Operations.Intermesh.Classes
{
    internal class CollectionsForIntersectionsQ
    {
        internal static void Action(ref IntermeshTriangleQ[] collection)
        {
            DateTime start = DateTime.Now;
            BaseObjects.Console.WriteLine($"Full collection {collection.Length}");

            var bucket = new BoxBucketQ<IntermeshTriangleQ>(collection);


            var table = new Dictionary<int, IntermeshTriangleQ>();
            foreach (var triangle in collection)
            {
                table[triangle.PositionTriangle.Id] = triangle;
            }

            collection = collection.Where(c => c.HasGatheringIntersections()).ToArray();
            BaseObjects.Console.WriteLine($"Gathered collection {collection.Length}");

            var list = new Dictionary<int, IntermeshTriangleQ>();
            foreach (var triangle in collection)
            {
                list[triangle.Id] = triangle;
                var matches = bucket.Fetch(triangle, 1e-2).ToArray();
                foreach (var match in matches)
                {
                    list[match.Id] = match;
                }
            }
            collection = list.Values.ToArray();

            BaseObjects.Console.WriteLine($"Adjacent collection {collection.Length}");
            if (!Mode.ThreadedRun) ConsoleLog.WriteLine($"Collections for intersections. Elapsed time {(DateTime.Now - start).TotalSeconds} seconds.");
        }
    }
}
