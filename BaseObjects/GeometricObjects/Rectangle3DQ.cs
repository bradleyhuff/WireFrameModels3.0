using BaseObjects.Transformations;
using BaseObjects.Transformations.Interfaces;
using E = BasicObjects.Math;
using BaseObjects.Math;

namespace BasicObjects.GeometricObjects
{
    public class Rectangle3DQ : IShape3DQ<Rectangle3DQ>
    {
        public Rectangle3DQ(Point3DQ point, Quadruple margin) : this(
         point.X - margin, point.X + margin,
         point.Y - margin, point.Y + margin,
         point.Z - margin, point.Z + margin)
        { }

        public Rectangle3DQ(Point3DQ point, Quadruple marginX, Quadruple marginY, Quadruple marginZ) : this(
            point.X - marginX, point.X + marginX,
            point.Y - marginY, point.Y + marginY,
            point.Z - marginZ, point.Z + marginZ)
        { }

        public Rectangle3DQ(Point3DQ minPoint, Point3DQ maxPoint) : this(
            minPoint.X, maxPoint.X, minPoint.Y, maxPoint.Y, minPoint.Z, maxPoint.Z
            )
        { }

        public Rectangle3DQ(LineSegment3DQ segment, Quadruple margin) : this(segment.Margins(margin))
        { }

        public Rectangle3DQ(LineSegment3DQ segment) : this(segment.Start, segment.End)
        { }

        public Rectangle3DQ(Quadruple minX, Quadruple maxX, Quadruple minY, Quadruple maxY, Quadruple minZ, Quadruple maxZ)
        {
            MinPoint = new Point3DQ(minX, minY, minZ);
            MaxPoint = new Point3DQ(maxX, maxY, maxZ);
        }

        public Point3DQ[] CardinalPoints
        {
            get { return [MinPoint, MaxPoint]; }
        }
        public Vector3DQ[] CardinalVectors { get { return []; } }
        public Rectangle3DQ Constructor(Point3DQ[] cardinalPoints, Vector3DQ[] cardinalVectors)
        {
            return new Rectangle3DQ(cardinalPoints[0], cardinalPoints[1]);
        }

        public Rectangle3DQ Margin(Quadruple margin)
        {
            return new Rectangle3DQ(MinPoint + new Vector3DQ(-margin, -margin, -margin), MaxPoint + new Vector3DQ(margin, margin, margin));
        }

        public Point3DQ GetVertex(bool maxX, bool maxY, bool maxZ)
        {
            int x = maxX ? 1 : 0;
            int y = maxY ? 1 : 0;
            int z = maxZ ? 1 : 0;
            return GetVertex((x << 2) | (y << 1) | z);
        }

        public Point3DQ GetVertex(int number)
        {
            switch (number)
            {
                case 0: return MinPoint;
                case 1: return new Point3DQ(MinPoint.X, MinPoint.Y, MaxPoint.Z);
                case 2: return new Point3DQ(MinPoint.X, MaxPoint.Y, MinPoint.Z);
                case 3: return new Point3DQ(MinPoint.X, MaxPoint.Y, MaxPoint.Z);
                case 4: return new Point3DQ(MaxPoint.X, MinPoint.Y, MinPoint.Z);
                case 5: return new Point3DQ(MaxPoint.X, MinPoint.Y, MaxPoint.Z);
                case 6: return new Point3DQ(MaxPoint.X, MaxPoint.Y, MinPoint.Z);
                case 7: return MaxPoint;
            }
            return null;
        }

        public IEnumerable<LineSegment3DQ> LineSegments
        {
            get
            {
                yield return new LineSegment3DQ(MinPoint, new Point3DQ(MinPoint.X, MinPoint.Y, MaxPoint.Z));
                yield return new LineSegment3DQ(MinPoint, new Point3DQ(MinPoint.X, MaxPoint.Y, MinPoint.Z));
                yield return new LineSegment3DQ(MinPoint, new Point3DQ(MaxPoint.X, MinPoint.Y, MinPoint.Z));

                yield return new LineSegment3DQ(MaxPoint, new Point3DQ(MaxPoint.X, MaxPoint.Y, MinPoint.Z));
                yield return new LineSegment3DQ(MaxPoint, new Point3DQ(MaxPoint.X, MinPoint.Y, MaxPoint.Z));
                yield return new LineSegment3DQ(MaxPoint, new Point3DQ(MinPoint.X, MaxPoint.Y, MaxPoint.Z));

                yield return new LineSegment3DQ(new Point3DQ(MaxPoint.X, MinPoint.Y, MinPoint.Z), new Point3DQ(MaxPoint.X, MinPoint.Y, MaxPoint.Z));
                yield return new LineSegment3DQ(new Point3DQ(MaxPoint.X, MinPoint.Y, MinPoint.Z), new Point3DQ(MaxPoint.X, MaxPoint.Y, MinPoint.Z));

                yield return new LineSegment3DQ(new Point3DQ(MinPoint.X, MaxPoint.Y, MinPoint.Z), new Point3DQ(MinPoint.X, MaxPoint.Y, MaxPoint.Z));
                yield return new LineSegment3DQ(new Point3DQ(MinPoint.X, MaxPoint.Y, MinPoint.Z), new Point3DQ(MaxPoint.X, MaxPoint.Y, MinPoint.Z));

                yield return new LineSegment3DQ(new Point3DQ(MinPoint.X, MinPoint.Y, MaxPoint.Z), new Point3DQ(MinPoint.X, MaxPoint.Y, MaxPoint.Z));
                yield return new LineSegment3DQ(new Point3DQ(MinPoint.X, MinPoint.Y, MaxPoint.Z), new Point3DQ(MaxPoint.X, MinPoint.Y, MaxPoint.Z));
            }
        }


        public Point3DQ MinPoint { get; private set; }
        private Point3DQ _centerPoint = null;
        public Point3DQ CenterPoint
        {
            get
            {
                if (_centerPoint is null)
                {
                    _centerPoint = new Point3DQ((MinPoint.X + MaxPoint.X) * 0.5, (MinPoint.Y + MaxPoint.Y) * 0.5, (MinPoint.Z + MaxPoint.Z) * 0.5);
                }
                return _centerPoint;
            }
        }
        public Point3DQ MaxPoint { get; private set; }

        private Quadruple _lengthX = 0;
        private bool _hasLengthX = false;
        public Quadruple LengthX
        {
            get
            {
                if (!_hasLengthX)
                {
                    _lengthX = MaxPoint.X - MinPoint.X;
                    _hasLengthX = true;
                }
                return _lengthX;
            }
        }
        private Quadruple _lengthY = 0;
        private bool _hasLengthY = false;
        public Quadruple LengthY
        {
            get
            {
                if (!_hasLengthY)
                {
                    _lengthY = MaxPoint.Y - MinPoint.Y;
                    _hasLengthY = true;
                }
                return _lengthY;
            }
        }
        private Quadruple _lengthZ = 0;
        private bool _hasLengthZ = false;
        public Quadruple LengthZ
        {
            get
            {
                if (!_hasLengthZ)
                {
                    _lengthZ = MaxPoint.Z - MinPoint.Z;
                    _hasLengthZ = true;
                }
                return _lengthZ;
            }
        }

        private Quadruple _diagonal = 0;
        private bool _hasDiagonal = false;
        public Quadruple Diagonal
        {
            get
            {
                if (!_hasDiagonal)
                {
                    _diagonal = (MaxPoint - MinPoint).Magnitude;
                    _hasDiagonal = true;
                }
                return _diagonal;
            }
        }

        private PlaneQ _planeXYTop = null;

        public PlaneQ PlaneXYTop
        {
            get
            {
                if (_planeXYTop is null)
                {
                    _planeXYTop = new PlaneQ(new Point3DQ(CenterPoint.X, CenterPoint.Y, MaxPoint.Z), Vector3DQ.BasisZ);
                }
                return _planeXYTop;
            }
        }

        private PlaneQ _planeXYBottom = null;

        public PlaneQ PlaneXYBottom
        {
            get
            {
                if (_planeXYBottom is null)
                {
                    _planeXYBottom = new PlaneQ(new Point3DQ(CenterPoint.X, CenterPoint.Y, MinPoint.Z), -Vector3DQ.BasisZ);
                }
                return _planeXYBottom;
            }
        }

        private PlaneQ _planeYZRight = null;

        public PlaneQ PlaneYZRight
        {
            get
            {
                if (_planeYZRight is null)
                {
                    _planeYZRight = new PlaneQ(new Point3DQ(MaxPoint.X, CenterPoint.Y, CenterPoint.Z), Vector3DQ.BasisX);
                }
                return _planeYZRight;
            }
        }

        private PlaneQ _planeYZLeft = null;

        public PlaneQ PlaneYZLeft
        {
            get
            {
                if (_planeYZLeft is null)
                {
                    _planeYZLeft = new PlaneQ(new Point3DQ(MinPoint.X, CenterPoint.Y, CenterPoint.Z), -Vector3DQ.BasisX);
                }
                return _planeYZLeft;
            }
        }

        private PlaneQ _planeXZFront = null;

        public PlaneQ PlaneXZFront
        {
            get
            {
                if (_planeXZFront is null)
                {
                    _planeXZFront = new PlaneQ(new Point3DQ(CenterPoint.X, MinPoint.Y, CenterPoint.Z), -Vector3DQ.BasisY);
                }
                return _planeXZFront;
            }
        }

        private PlaneQ _planeXZBack = null;

        public PlaneQ PlaneXZBack
        {
            get
            {
                if (_planeXZBack is null)
                {
                    _planeXZBack = new PlaneQ(new Point3DQ(CenterPoint.X, MaxPoint.Y, CenterPoint.Z), Vector3DQ.BasisY);
                }
                return _planeXZBack;
            }
        }

        public bool Contains(Point3DQ point)
        {
            return MinPoint.X < point.X && point.X < MaxPoint.X &&
                MinPoint.Y < point.Y && point.Y < MaxPoint.Y &&
                MinPoint.Z < point.Z && point.Z < MaxPoint.Z;
        }


        public bool Contains(Rectangle3DQ box)
        {
            return MinPoint.X < box.MinPoint.X && box.MaxPoint.X < MaxPoint.X &&
                MinPoint.Y < box.MinPoint.Y && box.MaxPoint.Y < MaxPoint.Y &&
                MinPoint.Z < box.MinPoint.Z && box.MaxPoint.Z < MaxPoint.Z;
        }

        public IEnumerable<LineSegment3DQ> Clip(IEnumerable<LineSegment3DQ> input)
        {
            foreach (LineSegment3DQ segment in input)
            {
                var clipped = Clip(segment);
                if (clipped is null) { continue; }
                yield return clipped;
            }
        }

        public IEnumerable<LineSegment3DQ> Clip(IEnumerable<Triangle3DQ> triangles)
        {
            return Clip(triangles.SelectMany(t => t.Edges));
        }

        public IEnumerable<LineSegment3DQ> Clip(Triangle3DQ triangle)
        {
            return Clip(triangle.Edges);
        }

        public LineSegment3DQ Clip(LineSegment3DQ segment)
        {
            var clipped = ClipXYTop(segment);
            if (clipped is null) { return null; }
            clipped = ClipXYBottom(clipped);
            if (clipped is null) { return null; }

            clipped = ClipYZRight(clipped);
            if (clipped is null) { return null; }
            clipped = ClipYZLeft(clipped);
            if (clipped is null) { return null; }

            clipped = ClipXZBack(clipped);
            if (clipped is null) { return null; }
            clipped = ClipXZFront(clipped);
            return clipped;
        }

        private LineSegment3DQ ClipXYTop(LineSegment3DQ segment)
        {
            if (segment.Start.Z < MaxPoint.Z && segment.End.Z < MaxPoint.Z) { return segment; }
            if (segment.Start.Z >= MaxPoint.Z && segment.End.Z < MaxPoint.Z) { return new LineSegment3DQ(PlaneXYTop.Intersection(segment), segment.End); }
            if (segment.Start.Z < MaxPoint.Z && segment.End.Z >= MaxPoint.Z) { return new LineSegment3DQ(segment.Start, PlaneXYTop.Intersection(segment)); }
            return null;
        }

        private LineSegment3DQ ClipXYBottom(LineSegment3DQ segment)
        {
            if (segment.Start.Z > MinPoint.Z && segment.End.Z > MinPoint.Z) { return segment; }
            if (segment.Start.Z <= MinPoint.Z && segment.End.Z > MinPoint.Z) { return new LineSegment3DQ(PlaneXYBottom.Intersection(segment), segment.End); }
            if (segment.Start.Z > MinPoint.Z && segment.End.Z <= MinPoint.Z) { return new LineSegment3DQ(segment.Start, PlaneXYBottom.Intersection(segment)); }
            return null;
        }

        private LineSegment3DQ ClipYZLeft(LineSegment3DQ segment)
        {
            if (segment.Start.X > MinPoint.X && segment.End.X > MinPoint.X) { return segment; }
            if (segment.Start.X <= MinPoint.X && segment.End.X > MinPoint.X) { return new LineSegment3DQ(PlaneYZLeft.Intersection(segment), segment.End); }
            if (segment.Start.X > MinPoint.X && segment.End.X <= MinPoint.X) { return new LineSegment3DQ(segment.Start, PlaneYZLeft.Intersection(segment)); }
            return null;
        }

        private LineSegment3DQ ClipYZRight(LineSegment3DQ segment)
        {
            if (segment.Start.X < MaxPoint.X && segment.End.X < MaxPoint.X) { return segment; }
            if (segment.Start.X >= MaxPoint.X && segment.End.X < MaxPoint.X) { return new LineSegment3DQ(PlaneYZRight.Intersection(segment), segment.End); }
            if (segment.Start.X < MaxPoint.X && segment.End.X >= MaxPoint.X) { return new LineSegment3DQ(segment.Start, PlaneYZRight.Intersection(segment)); }
            return null;
        }

        private LineSegment3DQ ClipXZBack(LineSegment3DQ segment)
        {
            if (segment.Start.Y < MaxPoint.Y && segment.End.Y < MaxPoint.Y) { return segment; }
            if (segment.Start.Y >= MaxPoint.Y && segment.End.Y < MaxPoint.Y) { return new LineSegment3DQ(PlaneXZBack.Intersection(segment), segment.End); }
            if (segment.Start.Y < MaxPoint.Y && segment.End.Y >= MaxPoint.Y) { return new LineSegment3DQ(segment.Start, PlaneXZBack.Intersection(segment)); }
            return null;
        }

        private LineSegment3DQ ClipXZFront(LineSegment3DQ segment)
        {
            if (segment.Start.Y > MinPoint.Y && segment.End.Y > MinPoint.Y) { return segment; }
            if (segment.Start.Y <= MinPoint.Y && segment.End.Y > MinPoint.Y) {return new LineSegment3DQ(PlaneXZFront.Intersection(segment), segment.End); }
            if (segment.Start.Y > MinPoint.Y && segment.End.Y <= MinPoint.Y) { return new LineSegment3DQ    (segment.Start, PlaneXZFront.Intersection(segment)); }
            return null;
        }

        public static bool IsDisjoint(Rectangle3DQ a, Rectangle3DQ b)   
        {
            return (b.MinPoint.X > a.MaxPoint.X || a.MinPoint.X > b.MaxPoint.X) ||
                (b.MinPoint.Y > a.MaxPoint.Y || a.MinPoint.Y > b.MaxPoint.Y) ||
                (b.MinPoint.Z > a.MaxPoint.Z || a.MinPoint.Z > b.MaxPoint.Z);
        }

        public static bool IsDisjoint(Rectangle3DQ a, Quadruple minBX, Quadruple minBY, Quadruple minBZ, Quadruple maxBX, Quadruple maxBY, Quadruple maxBZ)
        {
            return (minBX > a.MaxPoint.X || a.MinPoint.X > maxBX) ||
                (minBY > a.MaxPoint.Y || a.MinPoint.Y > maxBY) ||
                (minBZ > a.MaxPoint.Z || a.MinPoint.Z > maxBZ);
        }

        public static bool IsDisjoint(Triangle3DQ a, LineSegment3DQ b)
        {
            var box = a.Box;
            return (Quadruple.Min(b.Start.X, b.End.X) > box.MaxPoint.X || box.MinPoint.X > Quadruple.Max(b.Start.X, b.End.X)) ||
                (Quadruple.Min(b.Start.Y, b.End.Y) > box.MaxPoint.Y || box.MinPoint.Y > Quadruple.Max(b.Start.Y, b.End.Y)) ||
                (Quadruple.Min(b.Start.Z, b.End.Z) > box.MaxPoint.Z || box.MinPoint.Z > Quadruple.Max(b.Start.Z, b.End.Z));
        }

        public static bool Overlaps(Rectangle3DQ a, Rectangle3DQ b)
        {
            return !IsDisjoint(a, b);
        }

        public IEnumerable<Rectangle3DQ> Overlapping(params Rectangle3DQ[] boxes)
        {
            foreach (var box in boxes)
            {
                if (Overlaps(this, box)) { yield return box; }
            }
        }

        public override bool Equals(object? obj)
        {
            if (obj is null || obj is not Rectangle3DQ) { return false; }
            Rectangle3DQ compare = (Rectangle3DQ)obj;
            return compare.MinPoint.Equals(MinPoint) && compare.MaxPoint.Equals(MaxPoint);
        }

        public static bool operator ==(Rectangle3DQ a, Rectangle3DQ b)
        {
            return a.MinPoint.Equals(b.MinPoint) && a.MaxPoint.Equals(b.MaxPoint);
        }
        public static bool operator !=(Rectangle3DQ a, Rectangle3DQ b)
        {
            return !(a.MinPoint.Equals(b.MinPoint) && a.MaxPoint.Equals(b.MaxPoint));
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        public override string ToString()
        {
            return $"Rectangle Min: {MinPoint} Max: {MaxPoint}";
        }

        public static Rectangle3DQ Containing(Rectangle3DQ a, Rectangle3DQ b)
        {
            return new Rectangle3DQ(
                Quadruple.Min(a.MinPoint.X, b.MinPoint.X),
                Quadruple.Max(a.MaxPoint.X, b.MaxPoint.X),
                Quadruple.Min(a.MinPoint.Y, b.MinPoint.Y),
                Quadruple.Max(a.MaxPoint.Y, b.MaxPoint.Y),
                Quadruple.Min(a.MinPoint.Z, b.MinPoint.Z),
                Quadruple.Max(a.MaxPoint.Z, b.MaxPoint.Z));
        }

        public static Rectangle3DQ Containing(Rectangle3DQ a, Point3DQ b)
        {
            return new Rectangle3DQ(
                Quadruple.Min(a.MinPoint.X, b.X),
                Quadruple.Max(a.MaxPoint.X, b.X),
                Quadruple.Min(a.MinPoint.Y, b.Y),
                Quadruple.Max(a.MaxPoint.Y, b.Y),
                Quadruple.Min(a.MinPoint.Z, b.Z),
                Quadruple.Max(a.MaxPoint.Z, b.Z));
        }

        public static Rectangle3DQ Containing(LineSegment3DQ b)
        {
            return new Rectangle3DQ(
                Quadruple.Min(b.Start.X, b.End.X),
                Quadruple.Max(b.Start.X, b.End.X),
                Quadruple.Min(b.Start.Y, b.End.Y),
                Quadruple.Max(b.Start.Y, b.End.Y),
                Quadruple.Min(b.Start.Z, b.End.Z),
                Quadruple.Max(b.Start.Z, b.End.Z));
        }

        public static Rectangle3DQ Containing(params Rectangle3DQ[] boxes)
        {
            if (boxes == null || boxes.Length == 0) { return null; }
            Quadruple minX = boxes.Min(p => p.MinPoint.X);
            Quadruple maxX = boxes.Max(p => p.MaxPoint.X);
            Quadruple minY = boxes.Min(p => p.MinPoint.Y);
            Quadruple maxY = boxes.Max(p => p.MaxPoint.Y);
            Quadruple minZ = boxes.Min(p => p.MinPoint.Z);
            Quadruple maxZ = boxes.Max(p => p.MaxPoint.Z);

            return new Rectangle3DQ(minX, maxX, minY, maxY, minZ, maxZ);
        }

        public static Rectangle3DQ Containing(params Point3DQ[] points)
        {
            if (points == null || points.Length == 0) { return null; }
            Quadruple minX = points.Min(p => p.X);
            Quadruple maxX = points.Max(p => p.X);
            Quadruple minY = points.Min(p => p.Y);
            Quadruple maxY = points.Max(p => p.Y);
            Quadruple minZ = points.Min(p => p.Z);
            Quadruple maxZ = points.Max(p => p.Z);

            return new Rectangle3DQ(minX, maxX, minY, maxY, minZ, maxZ);
        }

        public static Rectangle3DQ Containing(params LineSegment3DQ[] segments)
        {
            if (segments == null || segments.Length == 0) { return null; }
            var points = segments.SelectMany(s => s.Points).ToArray();
            Quadruple minX = points.Min(p => p.X);
            Quadruple maxX = points.Max(p => p.X);
            Quadruple minY = points.Min(p => p.Y);
            Quadruple maxY = points.Max(p => p.Y);
            Quadruple minZ = points.Min(p => p.Z);
            Quadruple maxZ = points.Max(p => p.Z);

            return new Rectangle3DQ(minX, maxX, minY, maxY, minZ, maxZ);
        }

        public static Rectangle3DQ Containing(params Triangle3DQ[] triangles)
        {
            if (triangles == null || triangles.Length == 0) { return null; }
            var verticies = triangles.SelectMany(s => s.Vertices).ToArray();
            Quadruple minX = verticies.Min(p => p.X);
            Quadruple maxX = verticies.Max(p => p.X);
            Quadruple minY = verticies.Min(p => p.Y);
            Quadruple maxY = verticies.Max(p => p.Y);
            Quadruple minZ = verticies.Min(p => p.Z);
            Quadruple maxZ = verticies.Max(p => p.Z);

            return new Rectangle3DQ(minX, maxX, minY, maxY, minZ, maxZ);
        }

        public static Rectangle3DQ CubeContaining(Rectangle3DQ box, double factor = 1.0)
        {
            var center = box.CenterPoint;
            var radius = Quadruple.Max(box.LengthX, box.LengthY, box.LengthZ) * 0.5 * factor;

            return new Rectangle3DQ(center, radius);
        }
    }
}
