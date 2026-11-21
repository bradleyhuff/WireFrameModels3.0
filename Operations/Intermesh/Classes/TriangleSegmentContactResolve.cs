using BaseObjects;
using BasicObjects.GeometricObjects;
using BasicObjects.Math;
using BasicObjects.MathExtensions;
using Collections.Buckets;
using Operations.Basics;
using Operations.Diagnostics;
using Operations.Intermesh.Basics;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Operations.Intermesh.Classes
{
    internal class TriangleSegmentContactResolve
    {
        internal static void Action(IEnumerable<IntermeshTriangle> intermeshTriangles)
        {
            DateTime start = DateTime.Now;

            int count = 0;
            var usedSegments = new Combination2Dictionary<bool>();
            //SetAdjacents(intermeshTriangles);
            while (true)
            {
                Assign(intermeshTriangles);
                var wasChanged = Resolve(intermeshTriangles, count, usedSegments);

                count++;

                //BaseObjects.Console.WriteLine($"{count} Was changed {wasChanged}",
                //    count > 19 ? ConsoleColor.White : ConsoleColor.Gray,
                //    count > 19 ? ConsoleColor.Red : ConsoleColor.Black);
                if (!wasChanged || count > 19) { break; }
            }

            EdgeSlotResolve(intermeshTriangles);
            ShortSegmentReplacements(intermeshTriangles);
            if (!Mode.ThreadedRun) ConsoleLog.WriteLine($"Triangle segment contact resolve. Elapsed time {(DateTime.Now - start).TotalSeconds} seconds.");
        }

        private static void SetAdjacents(IEnumerable<IntermeshTriangle> intermeshTriangles)
        {
            var table = intermeshTriangles.ToDictionary(t => t.PositionTriangle.Id, t => t);

            foreach (var triangle in intermeshTriangles) {
                var abAdjacents = triangle.PositionTriangle.ABadjacents;
                var bcAdjacents = triangle.PositionTriangle.BCadjacents;
                var caAdjacents = triangle.PositionTriangle.CAadjacents;
                foreach (var adjacent in triangle.PositionTriangle.ABadjacents) {
                    triangle.AddABAdjacent(table[adjacent.Id]);
                }
                foreach (var adjacent in triangle.PositionTriangle.BCadjacents)
                {
                    triangle.AddBCAdjacent(table[adjacent.Id]);
                }
                foreach (var adjacent in triangle.PositionTriangle.CAadjacents)
                {
                    triangle.AddCAAdjacent(table[adjacent.Id]);
                }

            }
        }
        private static void Assign(IEnumerable<IntermeshTriangle> intermeshTriangles)
        {
            var allSegments = intermeshTriangles.SelectMany(t => t.Segments).DistinctBy(i => i.Id).Where(s => !s.IsRemoved).ToArray();
            foreach (var segment in allSegments) { segment.ClearContacts(); }

            var segmentBucket = new BoxBucket<IntermeshSegment>(allSegments);
            foreach (var segment in allSegments)
            {
                var matches = segmentBucket.Fetch(segment, 1e-5).Where(m => m.Id != segment.Id).ToArray();
                segment.AddRangeContacts(matches.Where(m => LineSegment3D.Distance(m.Segment, segment.Segment) < GapConstants.Resolver).ToArray());
            }

            //var contacts = intermeshTriangles.SelectMany(t => t.Segments.Where(s => !s.IsRemoved).SelectMany(s => s.Contacts.Where(s => !s.IsRemoved)).DistinctBy(c => c.Id));
            //BaseObjects.Console.WriteLine($"Contacts {contacts.Count()}");
        }


        private static Combination2Dictionary<(IntermeshSegment, IntermeshSegment)> BuildPairsTable(IntermeshSegment[] segments)
        {
            var pairs = new Combination2Dictionary<(IntermeshSegment, IntermeshSegment)>();

            foreach (var segment in segments.Where(s => !s.IsRemoved))
            {
                foreach (var contact in segment.Contacts.Where(c => !c.IsRemoved))
                {
                    var key = new Combination2(segment.Id, contact.Id);
                    if (!pairs.ContainsKey(key)) { pairs[key] = (segment, contact); }
                }
            }

            return pairs;
        }

        private static bool Resolve(IEnumerable<IntermeshTriangle> intermeshTriangles, int count, Combination2Dictionary<bool> usedSegments)
        {
            var intersections = intermeshTriangles.SelectMany(t => t.IntersectionSegments).DistinctBy(s => s.Id).ToArray();
            if (!intersections.Any()) return false;
            var wasChanged = ResolveCycle(intermeshTriangles, count, usedSegments);
            if (!wasChanged) return false;
            while (ResolveCycle(intermeshTriangles, count, usedSegments)) ;
            EdgeSlotResolve(intermeshTriangles);
            InlineMultiSlotSegmentResolve(intermeshTriangles);
            JunctionSlotResolve(intermeshTriangles);
            CoplanarResolve(intermeshTriangles);
            return true;
        }

        private static bool ResolveCycle(IEnumerable<IntermeshTriangle> intermeshTriangles, int count, Combination2Dictionary<bool> usedSegments)
        {
            var segments = intermeshTriangles.SelectMany(t => t.Segments).DistinctBy(s => s.Id).ToArray();
            var pairs = BuildPairsTable(segments);

            ShortSegmentReplacements(intermeshTriangles, segments, ref pairs);
            NearParallelReplacements(intermeshTriangles, segments, ref pairs);

            var unresolvedPairs = pairs.Where(p => !IntermeshSegmentExtensions.IsResolved(p.Value)).ToArray();

            //BaseObjects.Console.WriteLine($"Unresolved pairs {unresolvedPairs.Length}");

            foreach (var unresolvedPair in unresolvedPairs)
            {
                var segment1 = unresolvedPair.Value.Item1.Segment;
                var segment2 = unresolvedPair.Value.Item2.Segment;
                var inLine = IntermeshSegmentExtensions.IsNearInLineParallel(unresolvedPair.Value);
                var isCross = IntermeshSegmentExtensions.IsCross(unresolvedPair.Value);

                if (inLine) InLineResolve(unresolvedPair.Value); else if (isCross) CrossResolve(unresolvedPair.Value); else GapResolve(unresolvedPair.Value);
            }

            var changedSegments = segments.Where(s => s.WasChanged && !usedSegments.ContainsKey(s.Key)).ToArray();
            if (count > 3) { foreach (var changedSegment in changedSegments) { usedSegments[changedSegment.Key] = true; } }
            var wasChanged = changedSegments.Any();

            //BaseObjects.Console.WriteLine($"{count}    Was changed: {string.Join(", ", changedSegments.Take(5).Select(c => $"{c.Key} {c.Segment.Length.ToString("E3")} {c.Id}"))}");

            if (wasChanged) SegmentReplacements(intermeshTriangles);

            return wasChanged;
        }

        private static void ShortSegmentReplacements(IEnumerable<IntermeshTriangle> intermeshTriangles)
        {
            var segments = intermeshTriangles.SelectMany(t => t.Segments).DistinctBy(s => s.Id).ToArray();
            var pairs = BuildPairsTable(segments);
            ShortSegmentReplacements(intermeshTriangles, segments, ref pairs);
        }

        private static void SegmentReplacements(IEnumerable<IntermeshTriangle> intermeshTriangles)
        {
            var slots = intermeshTriangles.SelectMany(t => t.EdgeSlots).DistinctBy(s => s.Id).ToArray();
            ReplaceEmptySegments(slots);
            RemoveEmptySlots(intermeshTriangles);

            var replacements = slots.Where(s => s.Segments.Any(ss => ss.Capsules.Count() != 1)).ToArray();
            var replacementTable = BuildReplacementTable(replacements);
            ApplyReplacements(replacements, replacementTable);
            RemoveDuplicateIntersectionSlots(intermeshTriangles);
            ClearSegmentHistories(intermeshTriangles);
        }

        private static void ReplaceEmptySegments(IEnumerable<IntermeshEdgeSlot> slots)
        {
            var emptySegmentSlots = slots.Where(s => s.Segments.Any(ss => ss.IsRemoved && ss.Replacement is not null)).ToArray();
            foreach (var emptySegmentSlot in emptySegmentSlots)
            {
                var toBeReplaced = emptySegmentSlot.Segments.Where(s => s.IsRemoved && s.Replacement is not null).ToArray();
                emptySegmentSlot.Segments.RemoveAll(s => s.IsRemoved && s.Replacement is not null);
                emptySegmentSlot.Segments.AddRange(toBeReplaced.Select(GetReplacement));
            }
        }

        private static IntermeshSegment GetReplacement(IntermeshSegment input)
        {
            var replacement = input.Replacement;
            while (replacement.Replacement is not null && !replacement.Replacement.IsRemoved)
            {
                replacement = replacement.Replacement;
            }
            return replacement;
        }

        private static void RemoveEmptySlots(IEnumerable<IntermeshTriangle> intermeshTriangles)
        {
            foreach (var triangle in intermeshTriangles)
            {
                foreach (var slot in triangle.IntersectionSlots.Where(ss => !ss.Segments.Any(s => !s.IsRemoved)).ToArray())
                {
                    triangle.RemoveIntersectionSlot(slot);
                }
            }
        }

        private static void ClearSegmentHistories(IEnumerable<IntermeshTriangle> intermeshTriangles)
        {
            foreach (var segment in intermeshTriangles.SelectMany(t => t.Segments))
            {
                segment.ClearHistory();
            }
        }

        private static void RemoveDuplicateIntersectionSlots(IEnumerable<IntermeshTriangle> intermeshTriangles)
        {
            foreach (var triangle in intermeshTriangles)
            {
                triangle.RemoveIntersectionSlots(triangle.IntersectionSlots.Where(i => triangle.PerimeterSegments.Any(p => p.Key == i.Key)).ToArray());
            }
        }

        private static void ApplyReplacements(IEnumerable<IntermeshEdgeSlot> replacements, Dictionary<int, (IntermeshSegment Segment, List<IntermeshSegment> Replacement)> replacementTable)
        {
            foreach (var replacement in replacements)
            {
                var segments = new List<IntermeshSegment>();
                foreach (var element in replacement.Segments.Where(ss => ss.Capsules.Any()))
                {
                    if (replacementTable.ContainsKey(element.Id))
                    {
                        segments.AddRange(replacementTable[element.Id].Replacement);
                    }
                    else
                    {
                        segments.Add(element);
                    }
                }
                replacement.Segments = segments.DistinctBy(s => s.Key, Combination2Comparer.Comparer).ToList();
            }
        }

        private static Dictionary<int, (IntermeshSegment Segment, List<IntermeshSegment> Replacement)> BuildReplacementTable(IEnumerable<IntermeshEdgeSlot> replacements)
        {
            var segmentTable = new Combination2Dictionary<IntermeshSegment>();
            var replacementTable = new Dictionary<int, (IntermeshSegment, List<IntermeshSegment>)>();
            foreach (var replacement in replacements)
            {
                var segments = replacement.Segments.Where(ss => ss.Capsules.Any()).ToArray();
                foreach (var element in segments.Where(ss => ss.Capsules.Count() > 1))
                {
                    replacementTable[element.Id] = (element, ApplyCapsules(element, segmentTable));
                }
            }
            return replacementTable;
        }

        private static List<IntermeshSegment> ApplyCapsules(IntermeshSegment segment, Combination2Dictionary<IntermeshSegment> segmentTable)
        {
            var output = new List<IntermeshSegment>();
            foreach (var capsule in segment.Capsules.ToArray())
            {
                output.Add(FetchSegment(capsule, segmentTable));
            }

            return output;
        }

        private static IntermeshSegment FetchSegment(IntermeshCapsule capsule, Combination2Dictionary<IntermeshSegment> segments)
        {
            var key = new Combination2(capsule.A.Id, capsule.B.Id);
            if (!segments.ContainsKey(key)) { segments[key] = new IntermeshSegment(capsule.A, capsule.B); }
            return segments[key];
        }

        private static void ShortSegmentReplacements(IEnumerable<IntermeshTriangle> intermeshTriangles, IntermeshSegment[] segments, ref Combination2Dictionary<(IntermeshSegment, IntermeshSegment)> pairs)
        {
            var bucket = new BoxBucket<IntermeshSegment>(segments);
            IntermeshSegment[] shortSegments;
            bool shortSegmentsRemoved = false;

            while (true)
            {
                shortSegments = segments.Where(s => s.Segment.Length < GapConstants.Resolver && !s.IsRemoved).ToArray();
                if (!shortSegments.Any()) { break; }

                foreach (var shortSegment in shortSegments.NonAdjoining())
                {
                    var linksA = bucket.LinkingSegments(shortSegment.A).Count();
                    var linksB = bucket.LinkingSegments(shortSegment.B).Count();
                    var from = (linksA > linksB) || (linksA == linksB && shortSegment.A.Id > shortSegment.B.Id) ? shortSegment.A : shortSegment.B;
                    var to = (linksA < linksB) || (linksA == linksB && shortSegment.A.Id < shortSegment.B.Id) ? shortSegment.A : shortSegment.B;

                    bucket.PointTransferFromTo(from, to, shortSegment);

                    shortSegment.Remove();
                    shortSegmentsRemoved = true;
                }
            }
            if (shortSegmentsRemoved)
            {
                pairs = BuildPairsTable(segments);
            }
        }

        private static void NearParallelReplacements(IEnumerable<IntermeshTriangle> intermeshTriangles, IntermeshSegment[] segments, ref Combination2Dictionary<(IntermeshSegment, IntermeshSegment)> pairs)
        {
            bool nearParallelRemoved = false;
            var nearParallelPairs = pairs.Where(p => IntermeshSegmentExtensions.IsNearParallel(p.Value)).ToArray();

            foreach (var pair in nearParallelPairs.Select(p => p.Value))
            {
                var toRemove = pair.Item1;
                var toAddTo = pair.Item2;
                if (pair.Item1.Contacts.Count > pair.Item2.Contacts.Count) { toRemove = pair.Item2; toAddTo = pair.Item1; }
                if (pair.Item1.Contacts.Count == pair.Item2.Contacts.Count && pair.Item1.Id > pair.Item2.Id) { toRemove = pair.Item2; toAddTo = pair.Item1; }

                toAddTo.AddRangeContacts(toRemove.Contacts.Where(c => !c.IsRemoved));
                nearParallelRemoved = true;
                toRemove.Remove();
                toRemove.Replacement = toAddTo;
            }

            if (nearParallelRemoved)
            {
                pairs = BuildPairsTable(segments);
            }
        }

        private static void InLineResolve((IntermeshSegment, IntermeshSegment) unresolvedPair)
        {
            var pointsA = unresolvedPair.Item1.Capsules.Points().ToArray();
            var pointsB = unresolvedPair.Item2.Capsules.Points().ToArray();
            foreach (var point in pointsA)
            {
                unresolvedPair.Item2.CapsuleSplit(point);
            }
            foreach (var point in pointsB)
            {
                unresolvedPair.Item1.CapsuleSplit(point);
            }
        }

        private static void CrossResolve((IntermeshSegment, IntermeshSegment) unresolvedPair)
        {
            var unresolvedSet = IntermeshSegmentExtensions.PointIntersection(unresolvedPair);
            CrossWithIntersectionResolve(unresolvedSet);
        }

        private static void CrossWithIntersectionResolve((Point3D, IntermeshCapsule, IntermeshCapsule, IntermeshSegment, IntermeshSegment) unresolvedSet)
        {
            var intersection = unresolvedSet.Item1;
            if (intersection is null) { return; }
            var capsule1 = unresolvedSet.Item2;
            var capsule2 = unresolvedSet.Item3;
            var segment1 = unresolvedSet.Item4;
            var segment2 = unresolvedSet.Item5;

            var point = IntermeshPointExtensions.Fetch(intersection);
            segment1.CapsuleSplit(point);
            segment2.CapsuleSplit(point);
        }

        private static void GapResolve((IntermeshSegment, IntermeshSegment) unresolvedPair)
        {
            var linkSegment = IntermeshSegmentExtensions.ShortestLink((unresolvedPair.Item1, unresolvedPair.Item2));

            unresolvedPair.Item1.ExtendWith(linkSegment.A);
            unresolvedPair.Item1.ExtendWith(linkSegment.B);
        }

        private static void JunctionSlotResolve(IEnumerable<IntermeshTriangle> intermeshTriangles)
        {
            var junctionSlots = intermeshTriangles.SelectMany(s => s.EdgeSlots).Where(s => s.JunctionPoints.Any()).DistinctBy(j => j.Id).ToArray();
            foreach (var junctionSlot in junctionSlots)
            {
                var junctionPoints = junctionSlot.JunctionPoints.ToArray();
                foreach (var junctionPoint in junctionPoints)
                {
                    var overlaps = junctionPoint.Segments.Where(s => junctionPoints.Any(j => j.Junction.Id == s.A.Id && j.Junction.Id == s.B.Id));
                    foreach (var overlap in overlaps)
                    {
                        overlap.Remove();
                    }
                }

                junctionPoints = junctionSlot.JunctionPoints.ToArray();
                foreach (var junctionPoint in junctionPoints)
                {
                    foreach (var wayward in junctionPoint.Waywards)
                    {
                        var segments = junctionPoint.Segments.Where(s => s.Id != wayward.Id);
                        var waywardPoint = wayward.Points.Single(w => !segments.SelectMany(s => s.Points).Any(s => s.Id == w.Id));
                        segments.CapsuleSplit(waywardPoint);
                    }
                }
            }

            var replacements = junctionSlots.Where(s => s.Segments.Any(ss => ss.Capsules.Count() != 1)).ToArray();
            var replacementTable = BuildReplacementTable(replacements);
            ApplyReplacements(replacements, replacementTable);

            //BaseObjects.Console.WriteLine($"InLineSingleSlotSegmentRemovals Slots: {slots.Count()} Slots with junctions: {count} Mismatched slots {count2}   Elapsed Time {(DateTime.Now - start).TotalSeconds} seconds", ConsoleColor.Yellow);
        }

        private static void InlineMultiSlotSegmentResolve(IEnumerable<IntermeshTriangle> intermeshTriangles)
        {
            var start = DateTime.Now;
            var slots = intermeshTriangles.SelectMany(t => t.EdgeSlots).DistinctBy(s => s.Id).ToArray();
            var segments = slots.SelectMany(s => s.Segments.Where(ss => !ss.IsRemoved)).DistinctBy(s => s.Id).ToArray();
            var points = segments.Points().ToArray();

            var pointSlotsMap = new GroupingDictionary<int, List<IntermeshEdgeSlot>>(() => new List<IntermeshEdgeSlot>());
            foreach (var slot in slots)
            {
                foreach (var point in slot.Segments.Where(ss => !ss.IsRemoved).Points())
                {
                    if (!pointSlotsMap[point.Id].Any(s => s.Id == slot.Id))
                    {
                        pointSlotsMap[point.Id].Add(slot);
                    }
                }
            }

            var inLineReplacements = new List<(IEnumerable<IntermeshEdgeSlot> ReplaceIn, IntermeshSegment ToBeReplaced, IEnumerable<IntermeshSegment> ReplaceWith)>();

            foreach (var segment in segments)
            {
                var slotsA = pointSlotsMap[segment.A.Id];
                var slotsB = pointSlotsMap[segment.B.Id];

                var commonSlots = slotsA.Concat(slotsB).GroupBy(g => g.Id).Where(g => g.Count() == 2).Select(g => g.First()).ToArray();
                if (commonSlots.Count() > 1)
                {
                    var slotsWithSegment = commonSlots.Where(s => s.Segments.Where(ss => !ss.IsRemoved).Any(ss => ss.Key == segment.Key));
                    var replacements = commonSlots.Where(s => !s.Segments.Where(ss => !ss.IsRemoved).Any(ss => ss.Key == segment.Key));
                    foreach (var replacement in replacements.Take(1))
                    {
                        var replaceWith = replacement.Segments.Where(ss => !ss.IsRemoved).Between(segment);
                        inLineReplacements.Add((slotsWithSegment, segment, replaceWith));
                    }
                }
            }

            foreach (var inlineReplacement in inLineReplacements)
            {
                foreach (var slot in inlineReplacement.ReplaceIn)
                {
                    var list = slot.Segments;
                    int index = list.IndexOf(inlineReplacement.ToBeReplaced);
                    if (index == -1) { continue; }
                    list.RemoveAt(index);
                    list.InsertRange(index, inlineReplacement.ReplaceWith);
                }
            }
            //BaseObjects.Console.WriteLine($"InLineMultiSlotSegmentReplacements Slots: {slots.Count()} Segments: {segments.Count()} Points: {points.Count()}   Elapsed Time {(DateTime.Now - start).TotalSeconds} seconds", ConsoleColor.Cyan);
        }
        private static void CoplanarResolve(IEnumerable<IntermeshTriangle> intermeshTriangles)
        {
            var kinkTriangles = intermeshTriangles.Where(t => t.CoplanarDeviation > GapConstants.Resolver);
            foreach (var kinkTriangle in kinkTriangles)
            {
                var kinkPoints = kinkTriangle.Segments.Points().Where(p => kinkTriangle.Triangle.Plane.Distance(p.Point) > GapConstants.Resolver).ToArray();
                var kinkPoints2 = kinkPoints.Select(k => k.Id).ToArray();
                //BaseObjects.Console.WriteLine($"Kink triangle {kinkTriangle.Id}  {kinkTriangle.CoplanarDeviation.ToString("E3")} Kink points {string.Join(", ", kinkPoints.Select(k => k.Id))}", ConsoleColor.Black, ConsoleColor.Yellow);
                var segmentsToMoveTable = new Dictionary<int, List<(IntermeshTriangle Triangle, IntermeshSegment Segment)>>();

                foreach (var kinkPoint in kinkPoints)
                {
                    var containingSegments = kinkTriangle.Segments.Where(s => s.Key.Indicies.Any(i => i == kinkPoint.Id)).DistinctBy(s => s.Key, Combination2Comparer.Comparer).Select(s => (Triangle: kinkTriangle, Segment: s));
                    segmentsToMoveTable[kinkPoint.Id] = [.. containingSegments];
                    //BaseObjects.Console.WriteLine($"    Kink point {kinkPoint.Id}\n{string.Join("\n", containingSegments.Select(s => $"        {s.Segment.Key} {s.Segment.Segment.Length.ToString("E3")} " +
                    //    $"[{kinkTriangle.Triangle.Plane.Distance(s.Segment.KeyPointA.Point).ToString("E3")}, {kinkTriangle.Triangle.Plane.Distance(s.Segment.KeyPointB.Point).ToString("E3")}] " +
                    //    $"Angle {kinkTriangle.Triangle.Plane.AngleFromSurface(s.Segment.Segment).ConvertToDegrees().ToString("##0")}"))}");
                }
                foreach (var kinkPoint in kinkPoints)
                {
                    var segments = segmentsToMoveTable[kinkPoint.Id].Where(s => s.Triangle.Id == kinkTriangle.Id).Select(k => k.Segment);
                    var angles = segments.Select(s => kinkTriangle.Triangle.Plane.AngleFromSurface(s.Segment)).ToArray();
                    if (BasicObjects.Math.Math.Max(angles) < 0.5) { continue; }
                    var endPoints = segments.Points().Where(p => p.Id != kinkPoint.Id).ToArray();
                    if (endPoints.Length != 2) { continue; }
                    var slots = kinkTriangle.EdgeSlots.Where(s => s.Segments.Points().Any(p => p.Id == kinkPoint.Id)).ToArray();
                    foreach (var slot in slots)
                    {
                        foreach (var removal in segments)
                        {
                            slot.Segments.Remove(removal);
                        }
                        slot.Segments.Add(new IntermeshSegment(endPoints[0], endPoints[1]));
                        //BaseObjects.Console.WriteLine($"Kink point {kinkPoint.Id} removed from slot {slot.Id} in triangle {kinkTriangle.Id}", ConsoleColor.Yellow);
                    }
                }
            }
        }

        private static void EdgeSlotResolve(IEnumerable<IntermeshTriangle> intermeshTriangles)
        {
            //return;
            int count = 0;
            int overLapCount = 0;
            foreach (var slot in intermeshTriangles.SelectMany(t => t.EdgeSlots).DistinctBy(s => s.Id).Where(s => s.Segments.Count(s => !s.IsRemoved) > 1))
            {
                slot.Segments = slot.Segments.DivisionByCapsules().DistinctBy(s => s.Key, Combination2Comparer.Comparer).ToList();

                count++;

                var pointGroups = slot.Segments.DistinctBy(s => s.Key, Combination2Comparer.Comparer).Where(s => !s.IsRemoved).SelectMany(s => s.Points).GroupBy(g => g.Id).ToArray();
                //BaseObjects.Console.WriteLine($"Slot: {slot.Id}  {string.Join(", ", pointGroups.Select(g => $"{g.Key}: {g.Count()}"))}");
                var points = pointGroups.Select(g => g.First()).ToArray();
                //
                //var endPoints = pointGroups.Where(g => g.Count() == 1).Select(g => g.First());
                //var junctionPoints = pointGroups.Where(g => g.Count() > 2).Select(g => g.First());
                //if (junctionPoints.Any() || endPoints.Count() != 2)
                {
                    overLapCount++;
                    var slotLine = GetSlotLine(points);
                    var start = points.First();
                    var vectorDifferences = points.Skip(1).Select(p => (Point: p, Vector: slotLine.Projection(p.Point) - slotLine.Projection(start.Point))).ToArray();
                    var referenceVector = vectorDifferences.First().Vector.Direction;
                    var pointDistances = vectorDifferences.Select(p => (Point: p.Point, Distance: Vector3D.Dot(referenceVector, p.Vector.Direction) * p.Vector.Magnitude)).ToList();
                    pointDistances.Add((Point: start, Distance: 0));
                    var orderedPoints = pointDistances.OrderBy(p => p.Distance).ToArray();

                    //BaseObjects.Console.WriteLine($"Slot: {slot.Id}  {string.Join(", ", pointGroups.Select(g => $"{g.Key}: {g.Count()}"))} Ordered Points: {string.Join(", ", orderedPoints.Select(op => $"{op.Point.Id}: {op.Distance}"))}");

                    slot.Segments = new List<IntermeshSegment>();
                    for (int i = 0; i < orderedPoints.Length - 1; i++)
                    {
                        var replace = new IntermeshSegment(orderedPoints[i].Point, orderedPoints[i + 1].Point);
                        //if (replace.Segment.Length < GapConstants.Resolver)
                        //{
                        //    BaseObjects.Console.WriteLine($"Edge slot resolve short replacement {replace.Key} {replace.Segment.Length}", ConsoleColor.Yellow);
                        //}
                        slot.Segments.Add(replace);
                    }
                }
            }
            //BaseObjects.Console.WriteLine($"Edge slot resolve: Slots: {count} Overlap Slots: {overLapCount}");
        }

        private static Line3D GetSlotLine(IntermeshPoint[] points)
        {
            var start = points.First();
            var vectorDifferences = points.Skip(1).Select(p => (Point: p, Vector: p.Point - start.Point)).ToArray();
            var referenceVector = vectorDifferences.First().Vector.Direction;
            var pointDistances = vectorDifferences.Select(p => (Point: p.Point, Distance: Vector3D.Dot(referenceVector, p.Vector.Direction) * p.Vector.Magnitude)).ToList();
            pointDistances.Add((Point: start, Distance: 0));
            var orderedPoints = pointDistances.OrderBy(p => p.Distance).ToArray();
            return new Line3D(orderedPoints.First().Point.Point, orderedPoints.Last().Point.Point);
        }
    }
}
