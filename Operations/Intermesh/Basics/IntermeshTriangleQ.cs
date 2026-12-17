using BasicObjects.GeometricObjects;
using BasicObjects.MathExtensions;
using Collections.Buckets.Interfaces;
using Collections.WireFrameMesh.Basics;
using Operations.PlanarFilling.Basics;
using Operations.SurfaceSegmentChaining.Interfaces;
using BaseObjects.Math;

namespace Operations.Intermesh.Basics
{
    public class IntermeshTriangleQ : IBoxQ
    {
        private static int _id = 0;
        private PositionTriangleQ _triangle;
        private static object lockObject = new object();
        internal IntermeshTriangleQ(PositionTriangleQ triangle)
        {
            _triangle = triangle;
            lock (lockObject)
            {
                Id = _id++;
            }
        }

        public int Id { get; }
        public PositionTriangleQ PositionTriangle { get { return _triangle; } }
        public IReadOnlyList<IntermeshTriangleQ> ABAdjacents { get { return _abAdjacents; } }
        public IReadOnlyList<IntermeshTriangleQ> BCAdjacents { get { return _bcAdjacents; } } 
        public IReadOnlyList<IntermeshTriangleQ> CAAdjacents { get { return _caAdjacents; } }

        private List<IntermeshTriangleQ> _abAdjacents = new List<IntermeshTriangleQ>();
        private List<IntermeshTriangleQ> _bcAdjacents = new List<IntermeshTriangleQ>();
        private List<IntermeshTriangleQ> _caAdjacents = new List<IntermeshTriangleQ>();

        public bool AddABAdjacent(IntermeshTriangleQ adjacent)
        {
            if (_abAdjacents.Any(a => a.Id == adjacent.Id)) { return false; }
            _abAdjacents.Add(adjacent);
            return true;
        }
        public bool AddBCAdjacent(IntermeshTriangleQ adjacent)
        {
            if (_bcAdjacents.Any(a => a.Id == adjacent.Id)) { return false; }
            _bcAdjacents.Add(adjacent);
            return true;
        }

        public bool AddCAAdjacent(IntermeshTriangleQ adjacent)
        {
            if (_caAdjacents.Any(a => a.Id == adjacent.Id)) { return false; }
            _caAdjacents.Add(adjacent);
            return true;
        }

        public Rectangle3DQ Box
        {
            get
            {
                return _triangle.Box;
            }
        }

        public IntermeshEdgeSlotQ AB { get; set; }
        public IntermeshEdgeSlotQ BC { get; set; }
        public IntermeshEdgeSlotQ CA { get; set; }

        public Combination3 Key
        {
            get
            {
                var points = PerimeterSlots.SelectMany(p => p.EndPoints).DistinctBy(p => p.Id).ToArray();
                return new Combination3(points[0].Id, points[1].Id, points[2].Id);
            }
        }

        public IEnumerable<IntermeshSegmentQ> PerimeterSegments
        {
            get
            {
                if (AB is not null) { foreach (var segment in AB.Segments) { yield return segment; } }
                if (BC is not null) { foreach (var segment in BC.Segments) { yield return segment; } }
                if (CA is not null) { foreach (var segment in CA.Segments) { yield return segment; } }
            }
        }

        public Quadruple CoplanarDeviation
        {
            get
            {
                var plane = Triangle.Plane;
                var points = Segments.Points().Select(p => p.Point).ToArray();

                var distances = points.Select(p => plane.Distance(p)).ToArray();
                return Quadruple.Max(distances);
            }
        }

        public IEnumerable<IntermeshEdgeSlotQ> PerimeterSlots
        {
            get
            {
                if (AB is not null) { yield return AB; }
                if (BC is not null) { yield return BC; }
                if (CA is not null) { yield return CA; }
            }
        }

        private List<IntermeshTriangleQ> _coplanarOverlaps = new List<IntermeshTriangleQ>();

        internal bool AddCoplanarOverlap(IntermeshTriangleQ overlap)
        {
            if (_coplanarOverlaps.Any(t => t.Id == overlap.Id)) { return false; }
            _coplanarOverlaps.Add(overlap);
            return true;
        }

        public IReadOnlyList<IntermeshTriangleQ> CoplanarOverlaps
        {
            get { return _coplanarOverlaps; }
        }

        private List<IntermeshEdgeSlotQ> _intersectionSlots = new List<IntermeshEdgeSlotQ>();

        public void RemoveIntersectionSlot(IntermeshEdgeSlotQ intersection)
        {
            _intersectionSlots.Remove(intersection);
        }

        public void RemoveIntersectionSlots(IEnumerable<IntermeshEdgeSlotQ> intersections)
        {
            foreach (var intersection in intersections)
            {
                RemoveIntersectionSlot(intersection);
            }
        }

        public bool AddIntersectionSlot(IntermeshEdgeSlotQ intersection)
        {
            if (_intersectionSlots.Any(t => t.Id == intersection.Id)) { return false; }
            _intersectionSlots.Add(intersection);
            return true;
        }

        public IEnumerable<IntermeshEdgeSlotQ> IntersectionSlots
        {
            get
            {
                return _intersectionSlots;
            }
        }

        public IEnumerable<IntermeshEdgeSlotQ> EdgeSlots
        {
            get
            {
                foreach (var slot in PerimeterSlots)
                {
                    yield return slot;
                }
                foreach (var slot in IntersectionSlots)
                {
                    yield return slot;
                }
            }
        }

        public IEnumerable<IntermeshSegmentQ> IntersectionSegments
        {
            get
            {
                return _intersectionSlots.SelectMany(i => i.Segments);
            }
        }

        public IEnumerable<IntermeshSegmentQ> Segments
        {
            get
            {
                foreach (var segment in PerimeterSegments)
                {
                    yield return segment;
                }
                foreach (var intersection in IntersectionSegments)
                {
                    yield return intersection;
                }
            }
        }

        public Triangle3DQ Triangle
        {
            get { return _triangle.Triangle; }
        }

        public List<IntermeshTriangleQ> Gathering { get; } = new List<IntermeshTriangleQ>();
        public List<IntermeshTriangleQ> IntersectingTriangles { get; } = new List<IntermeshTriangleQ>();
        public Dictionary<int, IntermeshIntersectionQ> GatheringSets { get; } = new Dictionary<int, IntermeshIntersectionQ>();

        public bool HasGatheringIntersections()
        {
            return GatheringSets.Values.SelectMany(s => s.Intersections).Any();
        }

        public List<ISurfaceSegmentChainingQ<PlanarFillingGroupQ, IntermeshPointQ>> FillChains { get; set; } = new List<ISurfaceSegmentChainingQ<PlanarFillingGroupQ, IntermeshPointQ>>();
        public List<ISurfaceSegmentChainingQ<PlanarFillingGroupQ, IntermeshPointQ>> ModifiedFillChains { get; set; } = new List<ISurfaceSegmentChainingQ<PlanarFillingGroupQ, IntermeshPointQ>>();
        public List<FillTriangleQ> Fillings { get; set; } = new List<FillTriangleQ>();
        public Vector3DQ NormalFromProjectedPoint(Point3DQ point)
        {
            var projection = Triangle.Plane.Projection(point);

            var c = Triangle.GetBarycentricCoordinate(projection);

            return (c.λ1 * PositionTriangle.A.Normal.Direction + c.λ2 * PositionTriangle.B.Normal.Direction + c.λ3 * PositionTriangle.C.Normal.Direction).Direction;
        }

        public Ray3DQ RayFromProjectedPoint(Point3DQ point)
        {
            var projection = Triangle.Plane.Projection(point);
            if (projection.IsNaN) { projection = point; }

            var c = Triangle.GetBarycentricCoordinate(projection);
            var normal = (c.λ1 * PositionTriangle.A.Normal.Direction + c.λ2 * PositionTriangle.B.Normal.Direction + c.λ3 * PositionTriangle.C.Normal.Direction).Direction;

            return new Ray3DQ(point, normal);
        }

        public override string ToString()
        {
            return $"Intermesh Triangle Id: {Id}";
        }
    }
}
