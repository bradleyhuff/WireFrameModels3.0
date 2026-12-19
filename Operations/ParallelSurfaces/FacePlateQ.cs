using BaseObjects;
using BaseObjects.Transformations;
using BasicObjects.GeometricObjects;
using BasicObjects.MathExtensions;
using Collections.Buckets;
using Collections.Threading;
using Collections.WireFrameMesh.Basics;
using Collections.WireFrameMesh.BasicWireFrameMesh;
using Collections.WireFrameMesh.Interfaces;
using FileExportImport;
using Operations.Basics;
using Operations.Groupings.Basics;
using Operations.Groupings.Types;
using Operations.Intermesh;
using Operations.Intermesh.Basics;
using Operations.ParallelSurfaces.Basics;
using Operations.ParallelSurfaces.Internals;
using Operations.PlanarFilling.Basics;
using Operations.Regions;
using Operations.SetOperators;
using Operations.SurfaceSegmentChaining.Basics;
using Operations.SurfaceSegmentChaining.Chaining;
using Operations.SurfaceSegmentChaining.Collections;
using System;
using static System.Net.Mime.MediaTypeNames;

namespace Operations.ParallelSurfaces
{
    public static class FacePlateQ
    {
        public static IEnumerable<ClusterSetQ> BuildFacePlateClusters(this IWireFrameMeshQ mesh, double thickness)
        {
            DateTime start = DateTime.Now;
            Mode.ThreadedRun = true;
            ConsoleLog.Push("Build face plate clusters");

            var clusters = GroupingCollectionQ.ExtractClusters(mesh.Triangles).Select(c => new ClusterSetQ(c)).Where(c => c.Id == 139).ToArray();
            foreach (var c in clusters)
            {
                foreach (var f in GroupingCollectionQ.ExtractFaces(c.Cluster)) { c.Faces.Add(new FaceSetQ(f)); }
            }

            var faces = clusters.SelectMany(c => c.Faces).ToArray();

            var faceState = new FaceState();
            faceState.Thickness = thickness;

            var facesIterator = new Iterator<FaceSetQ>(faces);
            facesIterator.Run<FaceState, FaceThread>(FaceAction, faceState, 1, 1);

            ConsoleLog.Pop();
            ConsoleLog.WriteLine($"Build face plate clusters: Clusters {clusters.Length} Faces {faces.Length} Elapsed time {(DateTime.Now - start).TotalSeconds} seconds.");
            Mode.ThreadedRun = false;
            return clusters;
        }

        private static void FaceAction(FaceSetQ face, FaceThread threadState, FaceState state)
        {
            DateTime start = DateTime.Now;
            var output = new ParallelSurfaceSetQ();
            output.Index = face.Id;
            var faceMesh = face.Face.Create();

            CreateBasePerimeterSegments(output, face.Face);
            CreateParallelSurface(output, faceMesh, state.Thickness);
            output.Mesh.IntermeshSingle();
            RemoveInternalFolds(output.Mesh, state.Thickness);
            BuildSurfaceLoops(output);
            BuildQuadrangles(output);
            AssignSurfacePoints(output, state.Thickness);
            AddSideTriangles(output);
            SideTriangleAdjustments(output);
            RemoveTags(output.Mesh);
            FixZeroNormals(output);

            face.FacePlate = output.Mesh;
            //face.FaceScreen = output.ScreenMesh;

            ConsoleLog.WriteLine($"Face {face.Id} Triangles {face.FacePlate.Triangles.Count} Thread {threadState.ThreadId} Elapsed time {(DateTime.Now - start).TotalSeconds} seconds.");
        }

        private class FaceThread : BaseThreadState
        {
        }

        private class FaceState : BaseState<FaceThread>
        {
            public double Thickness { get; set; }
        }

        public static IEnumerable<IWireFrameMeshQ> BuildFacePlates(this IWireFrameMeshQ mesh, double thickness)
        {
            DateTime start = DateTime.Now;
            var oldLevel = ConsoleLog.MaximumLevels;
            ConsoleLog.MaximumLevels = 2;
            ConsoleLog.Push("Build face plate");
            mesh.FoldPrimming();

            var output = BuildParallelSurfaces(mesh, thickness).ToArray();
            foreach (var facePlate in output)
            {
                facePlate.Mesh.IntermeshSingle();
                RemoveInternalFolds(facePlate.Mesh, thickness);
                BuildSurfaceLoops(facePlate);
                BuildQuadrangles(facePlate);
                AssignSurfacePoints(facePlate, thickness);
                AddSideTriangles(facePlate);
                SideTriangleAdjustments(facePlate);
                RemoveTags(facePlate.Mesh);
                FixZeroNormals(facePlate);
            }
            ConsoleLog.Pop();
            ConsoleLog.WriteLine($"Build face plates: Elapsed time {(DateTime.Now - start).TotalSeconds} seconds.");
            ConsoleLog.MaximumLevels = oldLevel;
            return output.Select(s => s.Mesh);
        }

        public static void BaseStrip(this IWireFrameMeshQ mesh)
        {
            var faces = GroupingCollectionQ.ExtractFaces(mesh.Triangles).ToArray();
            var stripping = faces.Where(f => f.Triangles.Any(t => t.Trace[0] == 'B'));

            foreach (var remove in stripping)
            {
                mesh.RemoveAllTriangles(remove.Triangles);
            }

            faces = GroupingCollectionQ.ExtractFaces(mesh.Triangles).ToArray();
            stripping = faces.Where(f => f.Triangles.Any(t => t.OpenEdges.Any()));

            foreach (var remove in stripping)
            {
                mesh.RemoveAllTriangles(remove.Triangles);
            }
        }

        public static void GiveOnlySurfaces(IWireFrameMeshQ input)
        {
            var nonSurfaces = input.Triangles.Where(t => t.Trace[0] == 'B' || t.Trace[0] == 'F');
            input.RemoveAllTriangles(nonSurfaces);
            input.Intermesh();
        }

        private static IEnumerable<ParallelSurfaceSetQ> BuildParallelSurfaces(IWireFrameMeshQ mesh, double thickness)
        {
            var faceGroups = GroupingCollectionQ.ExtractFaces(mesh.Triangles);

            foreach (var face in faceGroups.Select((s, i) => new { s, i }))
            {
                var output = new ParallelSurfaceSetQ();
                output.Index = face.i;
                var faceMesh = face.s.Create();

                CreateBasePerimeterSegments(output, face.s);
                CreateParallelSurface(output, faceMesh, thickness);
                yield return output;
            }
        }

        private static void BuildSurfaceLoops(ParallelSurfaceSetQ facePlate)
        {
            var surfaceTriangles = facePlate.Mesh.Triangles.Where(t => t.Trace[0] == 'S');
            var surfacePerimeter = GroupingCollectionQ.GetPerimeterEdges(surfaceTriangles);

            var surfaceEdgeSurfaceCollection = new SurfaceSegmentCollectionsQ<PlanarFillingGroupQ, PositionNormalQ>(CreateSurfaceSegmentSet(surfacePerimeter, Enumerable.Empty<GroupEdgeQ>()));

            var surfaceChain = BaseDividerSurfaceChainingQ<PlanarFillingGroupQ, PositionNormalQ>.Create(surfaceEdgeSurfaceCollection);

            facePlate.SurfaceLoops = surfaceChain.PerimeterLoops.Select(p => p.Select(q => q.Point).ToArray()).ToList();
        }

        private static void BuildQuadrangles(ParallelSurfaceSetQ facePlate)
        {
            var list = new List<QuadrangleQ>();
            foreach (var set in facePlate.BasePerimeterLinks)
            {
                var quad = new QuadrangleQ(set);
                list.Add(quad);
            }
            facePlate.QuadrangleSets = list;
        }

        private static void AssignSurfacePoints(ParallelSurfaceSetQ facePlate, double thickness)
        {
            var allSurfacePoints = facePlate.SurfaceLoops.SelectMany(l => l).Select(p => new PointNodeQ(p)).ToArray();
            if (!allSurfacePoints.Any()) { return; }
            var bucket = new BoxBucketQ<PointNodeQ>(allSurfacePoints);

            foreach (var quadrangle in facePlate.QuadrangleSets)
            {
                int basePointAId = IntermeshPointExtensionsQ.Fetch(quadrangle.BaseA).Id;
                int basePointBId = IntermeshPointExtensionsQ.Fetch(quadrangle.BaseB).Id;
                if (facePlate.ParallelSurfaceMatch.ContainsKey(basePointAId))
                {
                    quadrangle.SurfaceA = facePlate.ParallelSurfaceMatch[basePointAId].Point;
                }
                else
                {
                    quadrangle.SurfaceA = GetNearestPoint(quadrangle.BaseA, bucket, thickness);
                }
                if (facePlate.ParallelSurfaceMatch.ContainsKey(basePointBId))
                {
                    quadrangle.SurfaceB = facePlate.ParallelSurfaceMatch[basePointBId].Point;
                }
                else
                {
                    quadrangle.SurfaceB = GetNearestPoint(quadrangle.BaseB, bucket, thickness);
                }
            }
        }

        private static void AddSideTriangles(ParallelSurfaceSetQ facePlate)
        {
            foreach (var quadrangle in facePlate.QuadrangleSets)
            {
                if (quadrangle.SurfaceA is null || quadrangle.SurfaceB is null) { continue; }
                if (quadrangle.SurfaceA == quadrangle.SurfaceB)
                {
                    facePlate.Mesh.AddTriangle(new SurfaceTriangleQ(
                        new Ray3DQ(quadrangle.BaseA, quadrangle.NormalA),
                        new Ray3DQ(quadrangle.BaseB, quadrangle.NormalB),
                        new Ray3DQ(quadrangle.SurfaceA, (quadrangle.NormalA + quadrangle.NormalB).Direction)), $"F{facePlate.Index}", 0);
                    continue;
                }

                facePlate.Mesh.AddTriangle(new SurfaceTriangleQ(
                    new Ray3DQ(quadrangle.BaseA, quadrangle.NormalA),
                    new Ray3DQ(quadrangle.BaseB, quadrangle.NormalB),
                    new Ray3DQ(quadrangle.SurfaceB, quadrangle.NormalB)), $"F{facePlate.Index}", 0);
                facePlate.Mesh.AddTriangle(new SurfaceTriangleQ(
                    new Ray3DQ(quadrangle.SurfaceA, quadrangle.NormalA),
                    new Ray3DQ(quadrangle.SurfaceB, quadrangle.NormalB),
                    new Ray3DQ(quadrangle.BaseA, quadrangle.NormalA)), $"F{facePlate.Index}", 0);
            }
        }

        private static void SideTriangleAdjustments(ParallelSurfaceSetQ facePlate)
        {
            var edgeTriangles = facePlate.Mesh.Triangles.Where(t => t.Trace[0] == 'F').ToArray();
            var looseTriangles = edgeTriangles.Where(t => t.AdjacentAnyCount < 3).ToArray();
            if (!looseTriangles.Any()) { return; }

            var surfaceLoops = facePlate.SurfaceLoops.Select((l, i) => l.Select((p, j) => new SurfacePointNodeQ(p, i, j))).ToArray();
            var bucket = new BoxBucketQ<SurfacePointNodeQ>(surfaceLoops.SelectMany(p => p));

            foreach (var triangle in looseTriangles)
            {
                var closedPoint = PositionNormalQ.GetRay(triangle.ClosedPoints.Single());
                var openEdge = triangle.OpenEdges.Single();
                var openPointA = bucket.Fetch(new Rectangle3DQ(openEdge.A.Position, BoxBucket.MARGINS)).Single(p => p.Point == openEdge.A.Position);
                var openPointB = bucket.Fetch(new Rectangle3DQ(openEdge.B.Position, BoxBucket.MARGINS)).Single(p => p.Point == openEdge.B.Position);
                if (openPointA.Circuit != openPointB.Circuit) { throw new InvalidOperationException($"Circuits don't match A: {openPointA.Circuit} B: {openPointB.Circuit}"); }
                var circuit = surfaceLoops[openPointA.Circuit].ToArray();
                circuit = circuit.Rotate(openPointA.Index).ToArray();
                var segment = circuit.SegmentForward(e => e.Index == openPointB.Index).ToArray();
                if (segment.Length > circuit.Length / 2)
                {
                    segment = circuit.SegmentBackward(e => e.Index == openPointB.Index).ToArray();
                }

                facePlate.Mesh.RemoveTriangle(triangle);

                var rayA = PositionNormalQ.GetRay(openEdge.A);
                var rayB = PositionNormalQ.GetRay(openEdge.B);
                var distance = Point3DQ.Distance(openEdge.A.Position, openEdge.B.Position);

                for (int i = 0; i < segment.Length - 1; i++)
                {
                    var pointA = segment[i];
                    var pointB = segment[i + 1];
                    var distanceA = Point3DQ.Distance(openEdge.A.Position, pointA.Point);
                    var distanceB = Point3DQ.Distance(openEdge.A.Position, pointB.Point);
                    var vectorA = Vector3DQ.Interpolation(openEdge.A.Normal, openEdge.B.Normal, distanceA / distance);
                    var vectorB = Vector3DQ.Interpolation(openEdge.A.Normal, openEdge.B.Normal, distanceB / distance);
                    facePlate.Mesh.AddTriangle(new SurfaceTriangleQ(closedPoint,
                        new Ray3DQ(pointA.Point, vectorA),
                        new Ray3DQ(pointB.Point, vectorB)), triangle.Trace, triangle.Tag);
                }
            }

            facePlate.Mesh.RemoveAllTriangles(facePlate.Mesh.Triangles.Where(t => t.AdjacentAnyCount < 3));
        }

        private static void RemoveTags(IWireFrameMeshQ output)
        {
            var tags = output.Triangles.Where(t => t.AdjacentAnyCount < 3);
            while (tags.Any())
            {
                output.RemoveAllTriangles(tags);
                tags = output.Triangles.Where(t => t.AdjacentAnyCount < 3);
            }
        }
        private static void FixZeroNormals(ParallelSurfaceSetQ facePlate)
        {
            var edgeTriangles = facePlate.Mesh.Triangles.Where(t => t.Trace[0] == 'F').ToArray();
            var zeroEdgeTriangles = edgeTriangles.Where(t => t.A.Normal == Vector3DQ.Zero || t.B.Normal == Vector3DQ.Zero || t.C.Normal == Vector3DQ.Zero);
            if (!zeroEdgeTriangles.Any()) { return; }

            var removeTriangles = new List<PositionTriangleQ>();
            var addTriangles = new List<SurfaceTriangleQ>();

            var space = new SpaceQ(facePlate.Mesh.Triangles.ToArray());
            foreach (var triangle in zeroEdgeTriangles)
            {
                var defaultNormal = triangle.Triangle.Normal.Direction;
                var testPoint = triangle.Triangle.Center + 1e-6 * defaultNormal;
                var spaceRegion = space.RegionOfPoint(testPoint);
                if (spaceRegion == Region.Interior) { defaultNormal = -defaultNormal; }

                var replacement = new SurfaceTriangleQ(
                    new Ray3DQ(triangle.A.Position, defaultNormal),
                    new Ray3DQ(triangle.B.Position, defaultNormal),
                    new Ray3DQ(triangle.C.Position, defaultNormal));

                removeTriangles.Add(triangle);
                addTriangles.Add(replacement);
            }

            facePlate.Mesh.RemoveAllTriangles(removeTriangles);
            facePlate.Mesh.AddRangeTriangles(addTriangles, $"F{facePlate.Index}", 0);
        }

        private static Point3DQ GetNearestPoint(Point3DQ point, BoxBucketQ<PointNodeQ> bucket, double thickness)
        {
            thickness = Math.Abs(thickness);

            var multiple = 1.41;

            while (true)
            {
                var node = new Rectangle3DQ(point, multiple * thickness);

                var matches = bucket.Fetch(node);
                if (matches.Any())
                {
                    return point.GetNearestPoint(matches.Select(m => m.Point).ToArray());
                }
                multiple *= 1.41;
            }
        }

        private static void RemoveInternalFolds(IWireFrameMeshQ output, double thickness)
        {
            var faceGroups = output.Triangles.GroupBy(t => t.Trace.Substring(1));
            foreach (var faceGroup in faceGroups)
            {
                var baseGroups = faceGroup.GroupBy(t => t.Trace[0]);

                var baseTriangles = baseGroups.Single(g => g.Key == 'B').ToArray();
                var surfaceTriangleSet = baseGroups.SingleOrDefault(g => g.Key == 'S');
                if (surfaceTriangleSet is null) { continue; }
                var surfaceTriangles = surfaceTriangleSet.ToArray();

                RemoveInternalFolds(baseTriangles, surfaceTriangles, output, thickness);
            }
        }

        private static void RemoveInternalFolds(IEnumerable<PositionTriangleQ> baseTriangles, IEnumerable<PositionTriangleQ> surfaceTriangles, IWireFrameMeshQ output, double thickness)
        {
            var faces = GroupingCollectionQ.ExtractFaces(surfaceTriangles).ToArray();
            var folds = faces.SelectMany(GroupingCollectionQ.ExtractFolds).ToArray();
            if (folds.Length == 1) { return; }

            var bucket = new BoxBucketQ<PositionTriangleQ>(baseTriangles);

            foreach (var fold in folds)
            {
                var testPoint = fold.Triangles.First().Triangle.Center;

                var matches = bucket.Fetch(new Rectangle3DQ(testPoint, thickness + 1e-4));

                bool removeFold = false;
                int exteriorCount = 0;
                int count = 0;
                foreach (var match in matches)
                {
                    var projection = match.Triangle.Plane.Projection(testPoint);
                    if (!match.Triangle.PointIsOn(projection)) { continue; }
                    count++;
                    var distance = Point3DQ.Distance(testPoint, projection);
                    if (distance < thickness - GapConstantsQ.Resolver) { removeFold = true; break; }//
                    if (distance > thickness + GapConstantsQ.Resolver) { exteriorCount++; }//
                }

                if (removeFold || count == exteriorCount) { output.RemoveAllTriangles(fold.Triangles); }
            }
        }

        private static SurfaceSegmentSetsQ<PlanarFillingGroupQ, PositionNormalQ> CreateSurfaceSegmentSet(IEnumerable<GroupEdgeQ> openEdges, IEnumerable<GroupEdgeQ> dividerEdges)
        {
            return new SurfaceSegmentSetsQ<PlanarFillingGroupQ, PositionNormalQ>
            {
                IntersectionSegments = dividerEdges.Select(e => new SurfaceSegmentContainerQ<PositionNormalQ>(
                    new SurfaceRayContainerQ<PositionNormalQ>(new Ray3DQ(e.A.Position, Vector3DQ.Zero), e.A.Normal, e.A.PositionObject.Id, e.A),
                    new SurfaceRayContainerQ<PositionNormalQ>(new Ray3DQ(e.B.Position, Vector3DQ.Zero), e.B.Normal, e.B.PositionObject.Id, e.B))).ToArray(),
                PerimeterSegments = openEdges.Select(e => new SurfaceSegmentContainerQ<PositionNormalQ>(
                    new SurfaceRayContainerQ<PositionNormalQ>(new Ray3DQ(e.A.Position, Vector3DQ.Zero), e.A.Normal, e.A.PositionObject.Id, e.A),
                    new SurfaceRayContainerQ<PositionNormalQ>(new Ray3DQ(e.B.Position, Vector3DQ.Zero), e.B.Normal, e.B.PositionObject.Id, e.B))).ToArray(),
            };
        }

        private static void CreateBasePerimeterSegments(ParallelSurfaceSetQ set, GroupingCollectionQ face)
        {
            var baseEdgeSurfaceCollection =
                new SurfaceSegmentCollectionsQ<PlanarFillingGroupQ, PositionNormalQ>(CreateSurfaceSegmentSet(face.PerimeterEdges, Enumerable.Empty<GroupEdgeQ>()));
            var baseChain = BaseDividerSurfaceChainingQ<PlanarFillingGroupQ, PositionNormalQ>.Create(baseEdgeSurfaceCollection);
            var output = new List<PerimeterChainLinkQ>();

            foreach (var loop in baseChain.PerimeterLoops)
            {
                if (!loop.Any()) { continue; }

                PerimeterChainLinkQ last = null;
                for (int i = 0; i < loop.Length - 1; i++)
                {
                    var a = loop[i].Reference;
                    var b = loop[i + 1].Reference;
                    var newLink = new PerimeterChainLinkQ(a, b);
                    newLink.Last = last;
                    output.Add(newLink);
                    last = newLink;
                }

                if (loop.Length > 1)
                {
                    var a = loop[loop.Length - 1].Reference;
                    var b = loop[0].Reference;
                    var newLink = new PerimeterChainLinkQ(a, b);
                    newLink.Last = last;
                    output.Add(newLink);
                    output[0].Last = newLink;
                }

                foreach (var link in output)
                {
                    link.Last.Next = link;
                }
            }

            set.BasePerimeterLinks = output;
        }

        private static void CreateParallelSurface(ParallelSurfaceSetQ set, IWireFrameMeshQ faceMesh, double displacement)
        {
            set.Mesh = faceMesh;
            foreach (var triangle in set.Mesh.Triangles)
            {
                triangle.Trace = $"B{set.Index}";
            }

            var additions = new List<SurfaceTriangleQ>();

            foreach (var triangle in set.Mesh.Triangles)
            {
                var surfaceTriangle = CreateParallelSurface(triangle, displacement);
                additions.Add(surfaceTriangle);

                var pointA = IntermeshPointExtensionsQ.Fetch(triangle.A.Position);
                var pointB = IntermeshPointExtensionsQ.Fetch(triangle.B.Position);
                var pointC = IntermeshPointExtensionsQ.Fetch(triangle.C.Position);

                set.ParallelSurfaceMatch[pointA.Id] = IntermeshPointExtensionsQ.Fetch(surfaceTriangle.A.Point);
                set.ParallelSurfaceMatch[pointB.Id] = IntermeshPointExtensionsQ.Fetch(surfaceTriangle.B.Point);
                set.ParallelSurfaceMatch[pointC.Id] = IntermeshPointExtensionsQ.Fetch(surfaceTriangle.C.Point);
            }

            set.Mesh.AddRangeTriangles(additions, $"S{set.Index}", 0);
        }

        private static void CreateParallelSurfaceScreen(ParallelSurfaceSetQ set, IWireFrameMeshQ faceMesh, double displacement)
        {
            var additions = new List<SurfaceTriangleQ>();
            displacement *= 0.5;
            foreach (var triangle in faceMesh.Triangles)
            {
                var surfaceTriangle = CreateParallelSurface(triangle, displacement);
                additions.Add(surfaceTriangle);
            }
        }

        private static SurfaceTriangleQ CreateParallelSurface(PositionTriangleQ triangle, double displacement)
        {
            var aa = new Ray3DQ(triangle.A.Position + displacement * triangle.A.Normal.Direction, triangle.A.Normal.Direction);
            var bb = new Ray3DQ(triangle.B.Position + displacement * triangle.B.Normal.Direction, triangle.B.Normal.Direction);
            var cc = new Ray3DQ(triangle.C.Position + displacement * triangle.C.Normal.Direction, triangle.C.Normal.Direction);

            return new SurfaceTriangleQ(aa, bb, cc);
        }
    }
}
