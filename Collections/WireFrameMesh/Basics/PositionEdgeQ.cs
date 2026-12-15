using BasicObjects.GeometricObjects;
using BasicObjects.MathExtensions;
using Collections.Buckets;
using Collections.Buckets.Interfaces;

namespace Collections.WireFrameMesh.Basics
{
    public class PositionEdgeQ : IBoxQ
    {
        private static int _id = 0;
        private static object lockObject = new object();
        public enum EdgeType { AB, BC, CA, NN}

        public PositionEdgeQ(PositionNormalQ a, PositionNormalQ b, PositionTriangleQ triangle, EdgeType edgeType)
        {
            A = a;
            B = b;
            Triangle = triangle;
            Key = new Combination2(a.PositionObject.Id, b.PositionObject.Id);
            SurfaceKey = new Combination2(a.Id, b.Id);
            Edge = edgeType;
            lock (lockObject)
            {
                Id = _id++;
            }
        }

        public int Id { get; }
        public EdgeType Edge { get; }

        public PositionNormalQ A { get; }
        public PositionNormalQ B { get; }
        public PositionTriangleQ Triangle { get; }

        public IEnumerable<PositionNormalQ> Positions
        {
            get
            {
                yield return A;
                yield return B;
            }
        }

        private LineSegment3DQ _segment = null;

        public LineSegment3DQ Segment
        {
            get
            {
                if (_segment is null) { _segment = new LineSegment3DQ(A.Position, B.Position); }
                return _segment;
            }
        }

        public Triangle3DQ Plot
        {
            get
            {
                return new Triangle3DQ(Segment.Start, Segment.Center, Segment.End);
            }
        }

        public Combination2 Key { get; }
        public Combination2 SurfaceKey { get; }
        public Combination2 Cardinality
        {
            get { return new Combination2(A.PositionObject?.Cardinality ?? 0, B.PositionObject?.Cardinality ?? 0); }
        }

        public IReadOnlyList<PositionTriangleQ> Triangles
        {
            get
            {
                return A.PositionObject.PositionNormals.SelectMany(p => p.Triangles).
                    Intersect(B.PositionObject.PositionNormals.SelectMany(p => p.Triangles)).ToList();
            }
        }

        private Rectangle3DQ _box;
        public Rectangle3DQ Box
        {
            get
            {
                if (_box is null)
                {
                    _box = Rectangle3DQ.Containing(Segment.Start.Margin(BoxBucket.MARGINS), Segment.End.Margin(BoxBucket.MARGINS));
                }
                return _box;
            }
        }

        public bool ContainsPosition(PositionQ position)
        {
            return A.PositionObject?.Id == position.Id || B.PositionObject?.Id == position.Id;
        }
    }
}
