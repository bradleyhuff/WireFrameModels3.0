using BaseObjects;
using BasicObjects.GeometricObjects;
using BasicObjects.MathExtensions;
using Collections.Buckets;
using Collections.WireFrameMesh.Basics;
using Collections.WireFrameMesh.Interfaces;
using Operations.Basics;
using Operations.Intermesh.Basics;
using Operations.Intermesh.Classes;
using System.Net.Sockets;

namespace Operations.Intermesh;

internal static class GridIntermeshQ
{
    public static void Intermesh(this IWireFrameMeshQ mesh)
    {
        DateTime start = DateTime.Now;
        if (!Mode.ThreadedRun) ConsoleLog.Push("Intermesh");
        
        var collection = mesh.Triangles.Select(t => new IntermeshTriangleQ(t)).ToArray();
        TriangleGatheringQ.Action(collection);
        CalculateIntersectionsQ.Action(collection);
        CollectionsForIntersectionsQ.Action(ref collection);
        TriangleSegmentAssignmentsQ.Action(collection);
        TriangleSegmentContactResolveQ.Action(collection);
        ExtractFillTrianglesQ.Action(collection);
        UpdateResultsGridQ.Action(mesh, collection);
        SurfaceResolveQ.Action(mesh);

        if (!Mode.ThreadedRun) ConsoleLog.Pop();
        if (!Mode.ThreadedRun) ConsoleLog.WriteLine($"Intermesh: Elapsed time {(DateTime.Now - start).TotalSeconds} seconds.");
    }

    public static void IntermeshSingle(this IWireFrameMeshQ mesh)
    {
        DateTime start = DateTime.Now;
        if (!Mode.ThreadedRun) ConsoleLog.Push("Intermesh Single");

        var collection = mesh.Triangles.Select(t => new IntermeshTriangleQ(t)).ToArray();
        TriangleGatheringQ.ActionSingle(collection);
        CalculateIntersectionsQ.ActionSingle(collection);
        CollectionsForIntersectionsQ.Action(ref collection);
        TriangleSegmentAssignmentsQ.Action(collection);
        TriangleSegmentContactResolveQ.Action(collection);
        ExtractFillTrianglesQ.Action(collection);
        UpdateResultsGridQ.Action(mesh, collection);
        SurfaceResolveQ.Action(mesh);

        if (!Mode.ThreadedRun) ConsoleLog.Pop();
        if (!Mode.ThreadedRun) ConsoleLog.WriteLine($"Intermesh: Elapsed time {(DateTime.Now - start).TotalSeconds} seconds.");
    }

    public static int ClusterId { get; set; }
}
