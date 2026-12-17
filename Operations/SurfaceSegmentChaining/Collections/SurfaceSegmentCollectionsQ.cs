using BasicObjects.MathExtensions;
using Collections.WireFrameMesh.Basics;
using Operations.SurfaceSegmentChaining.Basics;
using Operations.SurfaceSegmentChaining.Interfaces;

namespace Operations.SurfaceSegmentChaining.Collections
{
    internal class SurfaceSegmentCollectionsQ<G, T> : ISurfaceSegmentCollectionsQ<G, T> where G : class where T: IId
    {
        public SurfaceSegmentCollectionsQ(IEnumerable<SurfaceSegmentSetsQ<G, T>> segmentSets)
        {
            foreach (var segmentSet in segmentSets)
            {
                BuildCollections(segmentSet);
            }
        }

        public SurfaceSegmentCollectionsQ(SurfaceSegmentSetsQ<G, T> segmentSet)
        {
            BuildCollections(segmentSet);
        }

        private void BuildCollections(SurfaceSegmentSetsQ<G, T> segmentSet)
        {
            var table = new Dictionary<int, SurfaceRayContainerQ<T>>();
            foreach (var segment in segmentSet.PerimeterSegments)
            {
                table[segment.A.Index] = segment.A;
                table[segment.B.Index] = segment.B;
            }
            foreach (var segment in segmentSet.IntersectionSegments)
            {
                table[segment.A.Index] = segment.A;
                table[segment.B.Index] = segment.B;
            }

            _referenceArray = table.Values.ToArray();
            var backTable = new Dictionary<int, int>();
            foreach (var element in _referenceArray.Select((e, i) => new { Element = e, Index = i })) { backTable[element.Element.Index] = element.Index; }

            var keyTable = new Combination2Dictionary<bool>();
            foreach (var segment in segmentSet.PerimeterSegments)
            {
                var surfaceSegment = new LinkedIndexSegment<G>(
                    backTable[segment.A.Index], backTable[segment.B.Index], Rank.Perimeter, segmentSet.GroupKey, segmentSet.GroupObject);
                AddToLinkSegments(keyTable, surfaceSegment);
            }
            foreach (var segment in segmentSet.IntersectionSegments)
            {
                var surfaceSegment = new LinkedIndexSegment<G>(
                    backTable[segment.A.Index], backTable[segment.B.Index], Rank.Dividing, segmentSet.GroupKey, segmentSet.GroupObject);
                AddToLinkSegments(keyTable, surfaceSegment);
            }

            _protectedLinkedIndexSegments = new ProtectedLinkedIndexSegments<G, T>(_linkedIndexSegments);
        }

        private void AddToLinkSegments(Combination2Dictionary<bool> keyTable, LinkedIndexSegment<G> surfaceSegment)
        {
            if (!keyTable.ContainsKey(surfaceSegment.Key))
            {
                _linkedIndexSegments.Add(surfaceSegment);
                keyTable[surfaceSegment.Key] = true;
            }
        }

        private ProtectedLinkedIndexSegments<G, T> _protectedLinkedIndexSegments;
        private SurfaceRayContainerQ<T>[] _referenceArray;
        private List<LinkedIndexSegment<G>> _linkedIndexSegments = new List<LinkedIndexSegment<G>>();
        private List<LinkedSurfaceSegmentQ<G>> _linkedSegments = null;

        public IReadOnlyList<SurfaceRayContainerQ<T>> ReferenceArray
        {
            get { return _referenceArray; }
        }

        public IReadOnlyCollection<LinkedSurfaceSegmentQ<G>> LinkedSegments
        {
            get
            {
                if (_linkedSegments is null)
                {
                    _linkedSegments = _linkedIndexSegments.Select(s =>
                        new LinkedSurfaceSegmentQ<G>(_referenceArray[s.IndexPointA], _referenceArray[s.IndexPointB], s.Rank, s.GroupKey, s.GroupObject)).ToList();
                }
                return _linkedSegments;
            }
        }

        public ProtectedLinkedIndexSegments<G, T> ProtectedLinkedIndexSegments
        {
            get { return _protectedLinkedIndexSegments; }
        }

        public void Show()
        {
            Console.WriteLine($"Reference array {ReferenceArray.Count}");
            Console.WriteLine($"{string.Join("\n", ReferenceArray.Select((r, i) => $"[{i}]{r.Point}"))}");
            Console.WriteLine();
            Console.WriteLine($"Linked segments {_linkedIndexSegments.Count}");
            Console.WriteLine($"{string.Join(",", _linkedIndexSegments.Select(s => $"[{s.IndexPointA}, {s.IndexPointB}]"))}");
            Console.WriteLine();
        }
    }
}
