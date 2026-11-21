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

internal static class GridIntermesh
{
    public static void Intermesh(this IWireFrameMesh mesh)
    {
        DateTime start = DateTime.Now;
        if (!Mode.ThreadedRun) ConsoleLog.Push("Intermesh");
        
        var collection = mesh.Triangles.Select(t => new IntermeshTriangle(t)).ToArray();
        TriangleGathering.Action(collection);
        CalculateIntersections.Action(collection);
        CollectionsForIntersections.Action(ref collection);
        TriangleSegmentAssignments.Action(collection);
        TriangleSegmentContactResolve.Action(collection);
        ExtractFillTriangles.Action(collection);
        UpdateResultsGrid.Action(mesh, collection);
        SurfaceResolve.Action(mesh);

        if (!Mode.ThreadedRun) ConsoleLog.Pop();
        if (!Mode.ThreadedRun) ConsoleLog.WriteLine($"Intermesh: Elapsed time {(DateTime.Now - start).TotalSeconds} seconds.");
    }

    public static void IntermeshSingle(this IWireFrameMesh mesh)
    {
        DateTime start = DateTime.Now;
        if (!Mode.ThreadedRun) ConsoleLog.Push("Intermesh Single");

        var collection = mesh.Triangles.Select(t => new Basics.IntermeshTriangle(t)).ToArray();
        TriangleGathering.ActionSingle(collection);
        CalculateIntersections.ActionSingle(collection);
        CollectionsForIntersections.Action(ref collection);
        TriangleSegmentAssignments.Action(collection);
        TriangleSegmentContactResolve.Action(collection);
        ExtractFillTriangles.Action(collection);
        UpdateResultsGrid.Action(mesh, collection);
        SurfaceResolve.Action(mesh);

        if (!Mode.ThreadedRun) ConsoleLog.Pop();
        if (!Mode.ThreadedRun) ConsoleLog.WriteLine($"Intermesh: Elapsed time {(DateTime.Now - start).TotalSeconds} seconds.");
    }

    public static int ClusterId { get; set; }
}
