using BaseObjects.Math;
using BasicObjects.GeometricObjects;
using BasicObjects.MathExtensions;
using Collections.Buckets;
using Collections.Buckets.Interfaces;
using Collections.WireFrameMesh.Basics;
using Operations.PositionRemovals.Interfaces;
using Operations.Regions;
using Operations.SurfaceSegmentChaining.Basics;

namespace Operations.PlanarFilling.Filling.Internals
{
    internal class PlanarLoopQ<T> : IBoxQ
    {
        private static int _id = 0;
        private static object lockObject = new object();
        public PlanarLoopQ(PlaneQ plane, Quadruple testSegmentLength, bool disabled, IReadOnlyList<SurfaceRayContainerQ<T>> referenceArray, IFillActionQ<T> fillAction, int[] indexLoop, int triangleID)
        {
            lock (lockObject)
            {
                Id = _id++;
            }
            _triangleID = triangleID;
            Plane = plane;
            IndexLoop = indexLoop.ToList();
            _disabled = disabled;
            ReferenceArray = referenceArray;
            _testSegmentLength = testSegmentLength;
            _fillAction = fillAction;
        }

        IFillActionQ<T> _fillAction;
        Quadruple _testSegmentLength;
        bool _disabled;
        PlanarRegionsQ<T> _shellOutLine;
        PlanarRegionsQ<T> _shell;
        IReadOnlyList<Point3DQ> _projectedPoints;
        PlanarSegmentQ<T>[] _loopSegments;
        List<PlanarLoopQ<T>> _internalLoops = new List<PlanarLoopQ<T>>();
        IndexTracker _tracker;
        Dictionary<int, bool> _passOver = new Dictionary<int, bool>();
        int _startCount = 0;
        int _passOverCount = 0;
        List<PlanarLoopQ<T>> _unmergedInternalLoops = new List<PlanarLoopQ<T>>();
        List<PlanarLoopQ<T>> _mergedInternalLoops = new List<PlanarLoopQ<T>>();
        Rectangle3DQ _box;
        List<IndexSurfaceTriangle> _indexedFillTriangles;
        int _triangleID;

        public int Id { get; }

        public Rectangle3DQ Box
        {
            get
            {
                _box = Rectangle3DQ.Containing(ProjectedLoopPoints.ToArray());
                return _box;
            }
        }
        public PlaneQ Plane { get; }
        public List<int> IndexLoop { get; private set; }
        public IReadOnlyList<Point3DQ> ProjectedLoopPoints
        {
            get
            {
                if (_projectedPoints is null)
                {
                    _projectedPoints = IndexLoop.Select(i => Plane.Projection(ReferenceArray[i].Point)).ToArray();
                }
                return _projectedPoints;
            }
        }

        public IReadOnlyCollection<PlanarSegmentQ<T>> LoopSegments
        {
            get
            {
                if (_loopSegments is null)
                {
                    _loopSegments = PlanarSegmentQ<T>.GetLoop(this, ProjectedLoopPoints.ToArray()).ToArray();
                }
                return _loopSegments;
            }
        }

        private PlanarRegionsQ<T> ShellOutLines
        {
            get
            {
                if (_shellOutLine is null)
                {
                    _shellOutLine = new PlanarRegionsQ<T>(Plane, _testSegmentLength);
                    _shellOutLine.Load(LoopSegments);
                }
                return _shellOutLine;
            }
        }

        private PlanarRegionsQ<T> Shell
        {
            get
            {
                if (_shell is null)
                {
                    _shell = new PlanarRegionsQ<T>(Plane, _testSegmentLength);
                    _shell.Load(LoopSegments.Concat(InternalLoops.SelectMany(l => l.LoopSegments)));
                }
                return _shell;
            }
        }

        public Region OutLineRegionOfPoint(Point3DQ point)
        {
            return ShellOutLines.RegionOfProjectedPoint(point);
        }

        public Region RegionOfPoint(Point3DQ point)
        {
            return Shell.RegionOfProjectedPoint(point);
        }

        public List<PlanarLoopQ<T>> InternalLoops
        {
            get { return _internalLoops; }
            set
            {
                _internalLoops = value ?? new List<PlanarLoopQ<T>>();
                _shell = null;
                _unmergedInternalLoops = _internalLoops.ToList();
            }
        }

        public bool OutLineContainsLoop(PlanarLoopQ<T> input)
        {
            var difference = input.IndexLoop.Difference(IndexLoop);
            if (!difference.Any()) { return false; }
            var testPoint = ReferenceArray[difference.First()].Point;

            return OutLineRegionOfPoint(testPoint) == Region.Interior;
        }

        public IReadOnlyList<IndexSurfaceTriangle> GetFillTriangles()
        {
            if (_indexedFillTriangles is null)
            {
                if (_fillAction is null)
                {
                    return BasicFill();
                }

                _fillAction?.Run(this);
            }
            return _indexedFillTriangles;
        }

        public IReadOnlyList<SurfaceRayContainerQ<T>> ReferenceArray { get; }

        internal List<IndexSurfaceTriangle> IndexedFillTriangles
        {
            get { return _indexedFillTriangles; }
        }

        private static int _basicFillId = 0;
        private List<IndexSurfaceTriangle> BasicFill()
        {
            _basicFillId++;
            if (LoopForFillings(0, false, false))
                return _indexedFillTriangles;

            for (int i = 1; i <= IndexLoop.Count / 2; i++)
            {
                if (LoopForFillings(i, false, false)) return _indexedFillTriangles;
                if (LoopForFillings(-i, false, false)) return _indexedFillTriangles;
            }
            if (LoopForFillings(0, false, true)) return _indexedFillTriangles;

            for (int i = 1; i <= IndexLoop.Count / 2; i++)
            {
                if (LoopForFillings(i, false, true)) return _indexedFillTriangles;
                if (LoopForFillings(-i, false, true)) return _indexedFillTriangles;
            }
            LoopForFillings(0, true, true); return _indexedFillTriangles;
        }

        internal bool LoopForFillings(int displacement, bool showError, bool allowBoundaryFill)
        {
            _tracker = new IndexTracker(IndexLoop.Select((p, i) => i));
            _passOver = _tracker.Tracking.Select(i => new KeyValuePair<int, bool>(i, false)).ToDictionary(p => p.Key, p => p.Value);
            _tracker.AdvanceStep(displacement);

            _startCount = _tracker.Count;
            _passOverCount = 0;
            _indexedFillTriangles = new List<IndexSurfaceTriangle>();
            if (InternalLoops.Any(l => l.IndexLoop.Intersect(IndexLoop).Any())) { return true; } // All internal loops must not touch the loop.

            if (allowBoundaryFill)
            {
                if (PerformLooping(false, false)) { return true; }
                _passOverCount = 0;
                _passOver = _tracker.Tracking.Select(i => new KeyValuePair<int, bool>(i, false)).ToDictionary(p => p.Key, p => p.Value);
                return PerformLooping(showError, true);
            }

            return PerformLooping(showError, false);
        }

        private bool PerformLooping(bool showError, bool allowBoundaryFill)
        {
            while (true)
            {
                if (_tracker.Count < 3) return true;//Fully filled

                int leftIndex = _tracker.LookAheadStep(-1);
                int index = _tracker.LookAheadStep(0);
                int rightIndex = _tracker.LookAheadStep(1);

                if (_tracker.Count == 3)
                {
                    if (EnclosesInternalLoops(leftIndex, index, rightIndex))
                    {
                        if (!MergeWithAnEnclosedInternalLoopAndAdvance(leftIndex, index, rightIndex))
                        {
                            AdvanceAndPassOver(index);
                            if (TrackingError(leftIndex, index, rightIndex, showError))
                            {
                                return false;
                            }
                        }
                        continue;
                    }
                    if (!FillIsAllowed(leftIndex, index, rightIndex))
                    {
                        return false;
                    }
                    AdvanceAndFill(leftIndex, index, rightIndex);
                    return true; //Fully filled
                }

                if (_passOver[index])
                {
                    AdvanceAndPassOver(index);
                    if (TrackingError(leftIndex, index, rightIndex, showError))
                    {
                        return false;
                    }
                    continue;
                }

                if (HasIntersections(leftIndex, rightIndex))
                {
                    if (!MergeWithIntersectingInternalLoop(leftIndex, index, rightIndex))
                    {
                        AdvanceAndPassOver(index);
                        if (TrackingError(leftIndex, index, rightIndex, showError))
                        {
                            return false;
                        }
                    }
                    continue;
                }

                if (EnclosesInternalLoops(leftIndex, index, rightIndex))
                {
                    if (!MergeWithAnEnclosedInternalLoopAndAdvance(leftIndex, index, rightIndex))
                    {
                        AdvanceAndPassOver(index);
                        if (TrackingError(leftIndex, index, rightIndex, showError))
                        {
                            return false;
                        }
                    }
                    continue;
                }

                if (FillIsAllowed(leftIndex, index, rightIndex) && CrossingCheck(leftIndex, rightIndex, allowBoundaryFill))
                {
                    AdvanceAndFill(leftIndex, index, rightIndex);
                }

                AdvanceAndPassOver(index);
                if (TrackingError(leftIndex, index, rightIndex, showError)) { return false; }
            }
        }

        private bool CrossingCheck(int leftIndex, int rightIndex, bool allowBoundaryFill)
        {
            return allowBoundaryFill ? CrossesInteriorOrAtBoundary(leftIndex, rightIndex) : CrossesInterior(leftIndex, rightIndex);
        }

        private void AdvanceAndPassOver(int index)
        {
            _passOver[index] = true;
            _tracker.AdvanceStep(1);
            _passOverCount++;
        }

        private void AdvanceAndFill(int leftIndex, int index, int rightIndex)
        {
            _passOver[leftIndex] = false;
            _passOver[index] = false;
            _passOver[rightIndex] = false;
            _passOverCount = 0;
            _tracker.RemoveIndex(index);
            _tracker.AdvanceStep(2);
            if (_disabled) {
                return; }
            _indexedFillTriangles.Add(new IndexSurfaceTriangle(IndexLoop[leftIndex], IndexLoop[index], IndexLoop[rightIndex], IndexLoop.ToArray(), _basicFillId));
        }

        private void Advance(int leftIndex, int index, int rightIndex)
        {
            _passOver[leftIndex] = false;
            _passOver[index] = false;
            _passOver[rightIndex] = false;
            _tracker.AdvanceStep(1);
            _passOverCount = 0;
        }

        internal bool TrackingError(int leftIndex, int index, int rightIndex, bool showMessage, bool fillOverride = true)
        {
            if (_passOverCount > _startCount)
            {
                if (showMessage)
                {
                    if (fillOverride)
                    {
                        //BaseObjects.Console.WriteLine($"Triangle node {_triangleID} Loop {Id} could not be filled {_passOverCount} > {_startCount}  Fill override applied.", ConsoleColor.Yellow);
                        AdvanceAndFill(leftIndex, index, rightIndex);
                        return false;
                    }

                    throw new Exception($"Triangle node {_triangleID} Loop {Id} could not be filled {_passOverCount} > {_startCount}: [[{_tracker.Count}]]\n {String.Join(", ", _tracker.Tracking.Select((t, i) => $"{t}:{ProjectedLoopPoints[t]}"))}");
                }

                return true;
            }
            return false;
        }

        internal void ThrowError()
        {
            InternalLoop.FillLoopError++;
            throw new Exception($"Triangle node {_triangleID} Loop {Id} could not be filled, error thrown {_passOverCount} > {_startCount}: [[{_tracker.Count}]]\n {String.Join(", ", _tracker.Tracking.Select((t, i) => $"{t}:{ProjectedLoopPoints[t]}"))}");
        }

        private bool MergeWithAnEnclosedInternalLoopAndAdvance(int leftIndex, int index, int rightIndex)
        {
            bool wasMerged = MergeWithAnEnclosedInternalLoop(leftIndex, index, rightIndex);
            if (!wasMerged) return false;
            Advance(leftIndex, index, rightIndex);
            return true;
        }

        private bool MergeWithIntersectingInternalLoop(int leftIndex, int index, int rightIndex)
        {
            var testSegment = new PlanarSegmentQ<T>(ProjectedLoopPoints[leftIndex], ProjectedLoopPoints[rightIndex]);
            PlanarSegmentQ<T> nearestIntersection = Shell.GetNearestIntersectingSegment(testSegment);
            PlanarLoopQ<T> intersectingLoop = nearestIntersection.ParentLoop;
            if (intersectingLoop is null || !_unmergedInternalLoops.Contains(intersectingLoop)) return false;

            var triangle = new Triangle3DQ(ProjectedLoopPoints[leftIndex], ProjectedLoopPoints[index], ProjectedLoopPoints[rightIndex]);
            var unmergedEnclosedInternalLoops = _unmergedInternalLoops.Where(p => p.EnclosedByTriangle(triangle));
            var checkingLoops = unmergedEnclosedInternalLoops.Concat(new[] { intersectingLoop });

            foreach (var internalLoop in checkingLoops)
            {
                if (MergeInternalLoop(leftIndex, index, rightIndex, internalLoop)) { return true; }
            }
            return false;
        }

        private bool EnclosesInternalLoops(int leftIndex, int index, int rightIndex)
        {
            var triangle = new Triangle3DQ(ProjectedLoopPoints[leftIndex], ProjectedLoopPoints[index], ProjectedLoopPoints[rightIndex]);
            return InternalLoops.Any(p => p.EnclosedByTriangle(triangle));
        }

        private bool MergeWithAnEnclosedInternalLoop(int leftIndex, int index, int rightIndex)
        {
            var triangle = new Triangle3DQ(ProjectedLoopPoints[leftIndex], ProjectedLoopPoints[index], ProjectedLoopPoints[rightIndex]);
            var unmergedEnclosedInternalLoops = _unmergedInternalLoops.Where(p => p.EnclosedByTriangle(triangle));
            foreach (var internalLoops in unmergedEnclosedInternalLoops)
            {
                if (MergeInternalLoop(leftIndex, index, rightIndex, internalLoops)) { return true; }
            }
            return false;
        }

        private bool MergeInternalLoop(int leftIndex, int index, int rightIndex, PlanarLoopQ<T> internalLoop)
        {
            int startIndex = GetNearestInternalLoopPoint(ProjectedLoopPoints[index], internalLoop);

            var testSegment = new PlanarSegmentQ<T>(internalLoop.ProjectedLoopPoints[startIndex], ProjectedLoopPoints[index]);
            if (Shell.HasIntersection(testSegment)) { return false; }

            Point3DQ currentPoint = ProjectedLoopPoints[index];
            Point3DQ startingPoint = ReferenceArray[internalLoop.IndexLoop[startIndex]].Point;
            if (currentPoint == startingPoint) { return false; }

            int[] internalLoopIndicies = UnwrapLoopPoints(
                ProjectedLoopPoints[leftIndex], currentPoint,
                startIndex, internalLoop.IndexLoop.ToArray());

            int[] mergingIndicies = internalLoopIndicies.Concat(new[] { IndexLoop[index] }).ToArray();

            var insertionIndicies = mergingIndicies.Select((p, i) => i + ProjectedLoopPoints.Count).ToList();
            _tracker.InsertAt(_tracker.Tracking.IndexOf(rightIndex), insertionIndicies);
            _startCount += mergingIndicies.Length;
            foreach (var i in insertionIndicies)
            {
                _passOver.Add(i, false);
            }
            IndexLoop.AddRange(mergingIndicies);
            _projectedPoints = null;
            _unmergedInternalLoops.Remove(internalLoop);
            _mergedInternalLoops.Add(internalLoop);
            return true;
        }

        private bool EnclosedByTriangle(Triangle3DQ triangle)
        {
            if (!ProjectedLoopPoints.Any() || triangle.IsCollinear) { return false; }
            return triangle.PointIsIn(ProjectedLoopPoints.First());
        }

        private bool HasIntersections(int leftIndex, int rightIndex)
        {
            var testSegment = new PlanarSegmentQ<T>(ProjectedLoopPoints[leftIndex], ProjectedLoopPoints[rightIndex]);
            return Shell.HasIntersection(testSegment);
        }

        private int[] UnwrapLoopPoints(Point3DQ leftPoint, Point3DQ currentPoint, int startIndex, int[] loopIndicies)
        {
            int leftIndex = (startIndex - 1 + loopIndicies.Length) % loopIndicies.Length;
            int rightIndex = (startIndex + 1 + loopIndicies.Length) % loopIndicies.Length;

            Point3DQ startingPoint = ReferenceArray[loopIndicies[startIndex]].Point;
            if (startingPoint == currentPoint) { Console.WriteLine("Starting point and current points are equal."); }

            Point3DQ nextPoint = GetNextPoint(leftPoint, currentPoint,
                startingPoint, ReferenceArray[loopIndicies[leftIndex]].Point, ReferenceArray[loopIndicies[rightIndex]].Point);
            int[] unwrapped = loopIndicies.Unwrap(startIndex).ToArray();
            if (nextPoint != ReferenceArray[unwrapped[1]].Point) { unwrapped = unwrapped.Reverse().ToArray(); }
            return unwrapped;
        }

        private Point3DQ GetNextPoint(Point3DQ leftPoint, Point3DQ currentPoint, Point3DQ startLoopPoint, Point3DQ leftLoopPoint, Point3DQ rightLoopPoint)
        {
            var direction = Plane.Normal.Direction;

            var angle = Vector3DQ.SignedAngle(direction, (leftPoint - currentPoint).Direction, (startLoopPoint - currentPoint).Direction);
            var rightOptionAngle = Vector3DQ.SignedAngle(direction, (currentPoint - startLoopPoint).Direction, (rightLoopPoint - startLoopPoint).Direction);

            if (Quadruple.Sign(angle) == Quadruple.Sign(rightOptionAngle)) { return rightLoopPoint; }
            return leftLoopPoint;
        }

        private int GetNearestInternalLoopPoint(Point3DQ basePoint, PlanarLoopQ<T> interiorLoop)
        {
            var distances = interiorLoop.ProjectedLoopPoints.Select((p, i) => new { Index = i, Distance = Point3DQ.Distance(basePoint, p) });
            var minDistance = distances.Min(d => d.Distance);
            return distances.First(d => d.Distance == minDistance).Index;
        }

        private bool FillIsAllowed(int leftIndex, int index, int rightIndex)
        {
            if (ReferenceArray[0].Reference is PositionNormalQ)
            {
                return _fillAction?.FillConditions?.AllowFill(
                    ReferenceArray[IndexLoop[leftIndex]].Reference as PositionNormalQ,
                    ReferenceArray[IndexLoop[index]].Reference as PositionNormalQ,
                    ReferenceArray[IndexLoop[rightIndex]].Reference as PositionNormalQ) ?? true;
            }
            if (ReferenceArray[0].Reference is PositionQ)
            {
                return _fillAction?.FillConditions?.AllowFill(
                    ReferenceArray[IndexLoop[leftIndex]].Reference as PositionQ,
                    ReferenceArray[IndexLoop[index]].Reference as PositionQ,
                    ReferenceArray[IndexLoop[rightIndex]].Reference as PositionQ) ?? true;
            }
            return true;
        }

        private bool CrossesInterior(int leftIndex, int rightIndex)
        {
            var testSegment = new PlanarSegmentQ<T>(ProjectedLoopPoints[leftIndex], ProjectedLoopPoints[rightIndex]);
            return Shell.CrossesInterior(testSegment);
        }

        private bool CrossesInteriorOrAtBoundary(int leftIndex, int rightIndex)
        {
            var testSegment = new PlanarSegmentQ<T>(ProjectedLoopPoints[leftIndex], ProjectedLoopPoints[rightIndex]);
            return Shell.CrossesInteriorOrAtBoundary(testSegment);
        }

        public static void ExtractOuterMostLoopsFromRest(IEnumerable<PlanarLoopQ<T>> loops,
            out List<PlanarLoopQ<T>> outerMostLoops, out List<PlanarLoopQ<T>> restOfLoops)
        {
            var table = loops.Select(i => new KeyValuePair<PlanarLoopQ<T>, bool>(i, true)).ToDictionary(p => p.Key, p => p.Value);
            var bucket = new BoxBucketQ<PlanarLoopQ<T>>(loops.ToArray());

            foreach (var loop in loops)
            {
                foreach (var compare in bucket.Fetch(loop))
                {
                    if (loop == compare) { continue; }
                    if (loop.OutLineContainsLoop(compare)) { table[compare] = false; }
                }
            }

            outerMostLoops = table.Where(p => p.Value).Select(p => p.Key).ToList();
            restOfLoops = table.Where(p => !p.Value).Select(p => p.Key).ToList();
        }

        public static class InternalLoop
        {
            public static int FillLoopError = 0;
        }
    }
}
