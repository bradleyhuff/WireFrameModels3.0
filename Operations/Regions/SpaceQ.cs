using BasicObjects.GeometricObjects;
using Collections.Buckets.Interfaces;
using Collections.Buckets;
using Collections.WireFrameMesh.Basics;
using System;

namespace Operations.Regions
{
    internal class SpaceQ
    {
        private class Triangle3DNodeX : IBoxQ
        {
            public Triangle3DNodeX(ITriangleQ triangle)
            {
                Triangle = triangle;
                Box = new Rectangle3DQ(0, 0,
                    triangle.Triangle.Box.MinPoint.Y, triangle.Triangle.Box.MaxPoint.Y,
                    triangle.Triangle.Box.MinPoint.Z, triangle.Triangle.Box.MaxPoint.Z).Margin(BoxBucket.MARGINS);
            }

            public ITriangleQ Triangle { get; }
            public Rectangle3DQ Box { get; }
        }

        private class Triangle3DNodeY : IBoxQ
        {
            public Triangle3DNodeY(ITriangleQ triangle)
            {
                Triangle = triangle;
                Box = new Rectangle3DQ(triangle.Triangle.Box.MinPoint.X, triangle.Triangle.Box.MaxPoint.X,
                    0, 0,
                    triangle.Triangle.Box.MinPoint.Z, triangle.Triangle.Box.MaxPoint.Z).Margin(BoxBucket.MARGINS);
            }

            public ITriangleQ Triangle { get; }
            public Rectangle3DQ Box { get; }
        }

        private class Triangle3DNodeZ : IBoxQ
        {
            public Triangle3DNodeZ(ITriangleQ triangle)
            {
                Triangle = triangle;
                Box = new Rectangle3DQ(triangle.Triangle.Box.MinPoint.X, triangle.Triangle.Box.MaxPoint.X,
                    triangle.Triangle.Box.MinPoint.Y, triangle.Triangle.Box.MaxPoint.Y,
                    0, 0).Margin(BoxBucket.MARGINS);
            }

            public ITriangleQ Triangle { get; }
            public Rectangle3DQ Box { get; }
        }

        private class Point3DNodeX : IBoxQ  
        {
            public Point3DNodeX(Point3DQ point)
            {
                _box = new Rectangle3DQ(0, 0, point.Y, point.Y, point.Z, point.Z);
            }

            private Rectangle3DQ _box;
            public Rectangle3DQ Box { get { return _box; } }
        }

        private class Point3DNodeY : IBoxQ
        {
            public Point3DNodeY(Point3DQ point)
            {
                _box = new Rectangle3DQ(point.X, point.X, 0, 0, point.Z, point.Z);
            }

            private Rectangle3DQ _box;
            public Rectangle3DQ Box { get { return _box; } }
        }

        private class Point3DNodeZ : IBoxQ
        {
            public Point3DNodeZ(Point3DQ point)
            {
                _box = new Rectangle3DQ(point.X, point.X, point.Y, point.Y, 0, 0);
            }

            private Rectangle3DQ _box;
            public Rectangle3DQ Box { get { return _box; } }
        }

        private class TriangleNode : ITriangleQ
        {
            public TriangleNode(Triangle3DQ triangle, int tag) { Triangle = triangle; Tag = tag; }
            public Triangle3DQ Triangle { get; }
            public int Tag { get; }
        }

        private class Triangle3DNodeBucketX : BoxBucketQ<Triangle3DNodeX>
        {
            public Triangle3DNodeBucketX(IEnumerable<ITriangleQ> triangles) : base(triangles.Select(t => new Triangle3DNodeX(t)).ToArray()) { }
            public IEnumerable<ITriangleQ> Fetch(Point3DNodeX node) { return Fetch(node.Box).Select(t => t.Triangle); }
        }

        private class Triangle3DNodeBucketY : BoxBucketQ<Triangle3DNodeY>
        {
            public Triangle3DNodeBucketY(IEnumerable<ITriangleQ> triangles) : base(triangles.Select(t => new Triangle3DNodeY(t)).ToArray()) { }
            public IEnumerable<ITriangleQ> Fetch(Point3DNodeY node) { return Fetch(node.Box).Select(t => t.Triangle); }
        }

        private class Triangle3DNodeBucketZ : BoxBucketQ<Triangle3DNodeZ>
        {
            public Triangle3DNodeBucketZ(IEnumerable<ITriangleQ> triangles) : base(triangles.Select(t => new Triangle3DNodeZ(t)).ToArray()) { }
            public IEnumerable<ITriangleQ> Fetch(Point3DNodeZ node) { return Fetch(node.Box).Select(t => t.Triangle); }
        }

        private Triangle3DNodeBucketX _bucketX;
        private Triangle3DNodeBucketY _bucketY;
        private Triangle3DNodeBucketZ _bucketZ;
        private static int _id = 0;

        public SpaceQ(IEnumerable<Triangle3DQ> triangles) : this(triangles.Select(t => new TriangleNode(t, 0))) { }

        public SpaceQ(IEnumerable<ITriangleQ> triangles)
        {
            _bucketX = new Triangle3DNodeBucketX(triangles);
            _bucketY = new Triangle3DNodeBucketY(triangles);
            _bucketZ = new Triangle3DNodeBucketZ(triangles);
            Id = _id++;
        }

        public int Id { get; }

        public Region RegionOfPoint(Point3DQ point)
        {
            return RegionOfPoint(point, t => t);
        }

        public Region RegionOfPoint(Point3DQ point, int tag)
        {
            return RegionOfPoint(point, t => t.Where(t => t.Tag == tag));
        }

        public bool PointIsExteriorAt(Point3DQ point, int tag)
        {
            int voteForInterior = 0;

            {
                var matches = _bucketX.Fetch(new Point3DNodeX(point));               
                var lineX = new Line3DQ(point, Vector3DQ.BasisX);
                var tagGroups = matches.GroupBy(m => m.Tag);
                foreach (var tagGroup in tagGroups.Where(g => g.Key != tag))
                {
                    var intersections = GetIntersections(lineX, tagGroup.Select(m => m.Triangle)).ToArray();
                    var region = ManifoldQ.GetRegion(point, intersections);
                    if (region == Region.Interior) { voteForInterior++; break; }
                }
            }

            {
                var matches = _bucketY.Fetch(new Point3DNodeY(point));               
                var lineY = new Line3DQ(point, Vector3DQ.BasisY);
                var tagGroups = matches.GroupBy(m => m.Tag);
                foreach (var tagGroup in tagGroups.Where(g => g.Key != tag))
                {
                    var intersections = GetIntersections(lineY, tagGroup.Select(m => m.Triangle)).ToArray();
                    var region = ManifoldQ.GetRegion(point, intersections);
                    if (region == Region.Interior) { voteForInterior++; break; }
                }
            }

            if (voteForInterior > 1) { return false; }

            {
                var matches = _bucketZ.Fetch(new Point3DNodeZ(point));
                var lineZ = new Line3DQ(point, Vector3DQ.BasisZ);
                var tagGroups = matches.GroupBy(m => m.Tag);
                foreach (var tagGroup in tagGroups.Where(g => g.Key != tag))
                {
                    var intersections = GetIntersections(lineZ, tagGroup.Select(m => m.Triangle)).ToArray();
                    var region = ManifoldQ.GetRegion(point, intersections);
                    if (region == Region.Interior) { voteForInterior++; break; }
                }
            }

            return voteForInterior < 2;
        }

        public Region RegionOfPoint(Point3DQ point, Func<IEnumerable<ITriangleQ>, IEnumerable<ITriangleQ>> filter)
        {
            int voteForInterior = 0;
            int voteForExterior = 0;

            {
                var lineX = new Line3DQ(point, Vector3DQ.BasisX);
                var matches = filter(_bucketX.Fetch(new Point3DNodeX(point)));

                var intersections = GetIntersections(lineX, matches.Select(m => m.Triangle)).Where(i => i is not null).ToArray();
                var region = ManifoldQ.GetRegion(point, intersections);
                if (region == Region.Interior) { voteForInterior++; }
                if (region == Region.Exterior) { voteForExterior++; }
                if (region == Region.OnBoundary) { return Region.OnBoundary; }
            }
            {
                var lineY = new Line3DQ(point, Vector3DQ.BasisY);
                var matches = filter(_bucketY.Fetch(new Point3DNodeY(point)));

                var intersections = GetIntersections(lineY, matches.Select(m => m.Triangle)).Where(i => i is not null).ToArray();
                var region = ManifoldQ.GetRegion(point, intersections);
                if (region == Region.Interior) { voteForInterior++; }
                if (region == Region.Exterior) { voteForExterior++; }
                if (region == Region.OnBoundary) { return Region.OnBoundary; }
            }
            //if (voteForInterior >= 2) { return Region.Interior; }
            //if (voteForExterior >= 2) { return Region.Exterior; }
            {
                var lineZ = new Line3DQ(point, Vector3DQ.BasisZ);
                var matches = filter(_bucketZ.Fetch(new Point3DNodeZ(point)));

                var intersections = GetIntersections(lineZ, matches.Select(m => m.Triangle)).Where(i => i is not null).ToArray();
                var region = ManifoldQ.GetRegion(point, intersections);
                if (region == Region.Interior) { voteForInterior++; }
                if (region == Region.Exterior) { voteForExterior++; }
                if (region == Region.OnBoundary) { return Region.OnBoundary; }
            }

            if (voteForInterior >= 2) { return Region.Interior; }
            if (voteForExterior >= 2) { return Region.Exterior; }

            return Region.Indeterminant;
        }

        private IEnumerable<Point3DQ?> GetIntersections(Line3DQ line, IEnumerable<Triangle3DQ> matches)
        {
            return matches.Select(m => new { intersection = m.Plane.Intersection(line), lineIsOnPlane = m.Plane.LineIsOnPlane(line), triangle = m }).
                Where(p => p.lineIsOnPlane || p.triangle.PointIsOn(p.intersection)).Select(p => p.lineIsOnPlane ? null : p.intersection).DistinctBy(x => x);
        }
    }
}
