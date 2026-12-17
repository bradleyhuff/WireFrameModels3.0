using Operations.PlanarFilling.Basics;
using Operations.PlanarFilling.Filling.Internals;
using Operations.PositionRemovals.Interfaces;
using Operations.SurfaceSegmentChaining.Basics;
using Operations.SurfaceSegmentChaining.Interfaces;
using static Operations.SurfaceSegmentChaining.Chaining.Extensions.SpurChaining;

namespace Operations.PlanarFilling.Filling
{
    internal partial class PlanarFillingQ<G, T> where G : PlanarFillingGroupQ
    {
        private IFillActionQ<T> _fillAction;
        private IReadOnlyList<SurfaceRayContainerQ<T>> _referenceArray;
        private IReadOnlyList<int[]> _perimeterIndexLoops;
        private IReadOnlyList<int[]> _indexLoops;
        private IReadOnlyList<int[]> _indexSpurredLoops;
        private IReadOnlyList<int[]> _indexSpurs;
        private List<PlanarLoopSetQ<T>> _planarLoopSets = new List<PlanarLoopSetQ<T>>();
        private ISurfaceSegmentChainingQ<G, T> _chaining;
        private List<IndexSurfaceTriangle> _indexedFillTriangles;

        public PlanarFillingQ(ISurfaceSegmentChainingQ<G, T> chaining, int triangleID) : this(chaining, null, triangleID) { }

        public PlanarFillingQ(ISurfaceSegmentChainingQ<G, T> chaining, IFillActionQ<T> fillAction, int triangleID)
        {
            _triangleID = triangleID;
            _chaining = chaining;
            _fillAction = fillAction;
            _referenceArray = chaining.ReferenceArray;
            GetProtectedLoops();
            BuildPlanarLoopSets();
            SetLoopNestings();
            GetFillings();
        }

        private int _triangleID;
        private IEnumerable<SurfaceTriangleContainerQ<T>> _fillings;

        public IEnumerable<SurfaceTriangleContainerQ<T>> GetFillTriangles()
        {
            if (_fillings is null)
            {
                _fillings = _indexedFillTriangles.Select(f =>
                    new SurfaceTriangleContainerQ<T>(_referenceArray[f.IndexPointA], _referenceArray[f.IndexPointB], _referenceArray[f.IndexPointC], f.IndexLoop.Select(p => _referenceArray[p]).ToArray(), f.FillId)).ToArray();
            }
            return _fillings;
        }

        private void GetFillings()
        {
            _indexedFillTriangles = new List<IndexSurfaceTriangle>();
            foreach (var planarLoopSet in _planarLoopSets)
            {
                _indexedFillTriangles.AddRange(planarLoopSet.GetFillTriangles());
            }
        }

        private void GetProtectedLoops()
        {
            var protectedIndexLoops = ProtectedIndexedLoops.Create<InternalProtectedIndexedLoops>(_chaining.ProtectedIndexedLoops);
            _perimeterIndexLoops = protectedIndexLoops.GetPerimeterIndexLoops();
            _indexLoops = protectedIndexLoops.GetDividingIndexLoops();
            _indexSpurredLoops = protectedIndexLoops.GetIndexSpurredLoops();
            _indexSpurs = protectedIndexLoops.GetIndexSpurs();
        }

        private void BuildPlanarLoopSets()
        {
            var table = new Dictionary<int, List<PlanarLoopSetQ<T>>>();

            for (int i = 0; i < _chaining.PerimeterLoopGroupKeys.Count; i++)
            {
                var key = _chaining.PerimeterLoopGroupKeys[i];
                var groupObject = _chaining.PerimeterLoopGroupObjects[i];
                if (!table.ContainsKey(key))
                {
                    table[key] = new List<PlanarLoopSetQ<T>>();
                }
                table[key].Add(
                        new PlanarLoopSetQ<T>(groupObject.Plane, groupObject.TestSegmentLength,
                            _referenceArray, _fillAction, _perimeterIndexLoops[i], _triangleID)
                    );
                table[key].Last().FillInteriorLoops = true;
                table[key].Last().PerimeterLoopDisabled = groupObject.Disabled;
            }

            for (int i = 0; i < _chaining.DividingLoopGroupKeys.Count; i++)
            {
                var key = _chaining.DividingLoopGroupKeys[i];
                var groupObject = _chaining.DividingLoopGroupObjects[i];
                table[key].Last().DividingIndexLoops.Add(_indexLoops[i]);
                table[key].Last().DividingLoopsDisabled.Add(groupObject.Disabled);
            }

            for (int i = 0; i < _chaining.SpurredLoopGroupKeys.Count; i++)
            {
                var key = _chaining.SpurredLoopGroupKeys[i];
                var groupObject = _chaining.SpurredLoopGroupObjects[i];
                table[key].Last().SpurredIndexLoops.Add(_indexSpurredLoops[i]);
                table[key].Last().SpurredLoopsDisabled.Add(groupObject.Disabled);
            }

            for (int i = 0; i < _chaining.SpurGroupKeys.Count; i++)
            {
                var key = _chaining.SpurGroupKeys[i];
                table[key].Last().SpursIndex.Add(_indexSpurs[i]);
            }

            CombinePerimeterLoops(table);

            _planarLoopSets = table.Values.SelectMany(k => k).ToList();
        }

        private void CombinePerimeterLoops(Dictionary<int, List<PlanarLoopSetQ<T>>> table)
        {
            var newTable = new Dictionary<int, List<PlanarLoopSetQ<T>>>();
            foreach (var multiplePerimeterLoops in table.Where(p => p.Value.Count > 1))
            {
                var loops = multiplePerimeterLoops.Value.Select(l => l.PerimeterLoop).ToArray();
                List<PlanarLoopQ<T>> outerMostLoops;
                List<PlanarLoopQ<T>> restOfLoops;
                PlanarLoopQ<T>.ExtractOuterMostLoopsFromRest(loops, out outerMostLoops, out restOfLoops);

                var first = multiplePerimeterLoops.Value.First();
                var newList = new List<PlanarLoopSetQ<T>>();
                newTable[multiplePerimeterLoops.Key] = newList;
                newList.Add(
                    new PlanarLoopSetQ<T>(first.Plane, first.TestSegmentLength,
                    _referenceArray, _fillAction, outerMostLoops[0].IndexLoop.ToArray(), _triangleID));
                newList[0].DividingIndexLoops.AddRange(restOfLoops.Select(l => l.IndexLoop.ToArray()));
                newList[0].FillInteriorLoops = false;
            }
            foreach (var pair in newTable)
            {
                table[pair.Key] = pair.Value;
            }
        }

        private void SetLoopNestings()
        {
            foreach (var planarLoopSet in _planarLoopSets)
            {
                List<PlanarLoopQ<T>> outerMostLoops;
                List<PlanarLoopQ<T>> restOfLoops;
                PlanarLoopQ<T>.ExtractOuterMostLoopsFromRest(planarLoopSet.DividingLoops, out outerMostLoops, out restOfLoops);

                planarLoopSet.PerimeterLoop.InternalLoops = outerMostLoops;
                foreach (var outerMostLoop in outerMostLoops)
                {
                    SetLoopNesting(outerMostLoop, restOfLoops);
                }
            }
        }

        private void SetLoopNesting(PlanarLoopQ<T> exteriorLoop, List<PlanarLoopQ<T>> restOfLoops)
        {
            var interiorLoops = restOfLoops.Where(r => exteriorLoop.OutLineContainsLoop(r)).ToArray();
            if (!interiorLoops.Any()) { return; }

            List<PlanarLoopQ<T>> outerMostLoops;
            List<PlanarLoopQ<T>> restOfLoops2;
            PlanarLoopQ<T>.ExtractOuterMostLoopsFromRest(interiorLoops, out outerMostLoops, out restOfLoops2);

            exteriorLoop.InternalLoops = outerMostLoops;
            foreach (var outerMostLoop in outerMostLoops)
            {
                SetLoopNesting(outerMostLoop, restOfLoops2);
            }
        }
    }
}
