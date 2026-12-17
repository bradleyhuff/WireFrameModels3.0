using BasicObjects.GeometricObjects;

namespace Operations.PlanarFilling.Filling.Internals
{
    internal class CollinearGroupQ<T>
    {
        private List<PlanarSegmentQ<T>> _collinears = new List<PlanarSegmentQ<T>>();
        private List<Point3DQ> _links = new List<Point3DQ>();
        private Point3DQ _start;
        private Point3DQ _end;
        private PlaneQ _plane;

        public CollinearGroupQ(PlaneQ plane)
        {
            _plane = plane;
        }

        public bool HasElements
        {
            get { return _collinears.Any(); }
        }

        public LineSegment3DQ Segment
        {
            get
            {
                if (_collinears.Any())
                {
                    return new LineSegment3DQ(_start, _end);
                }
                return null;
            }
        }

        public bool AddCollinear(PlanarSegmentQ<T> collinear)
        {
            if (!_collinears.Any()) { _collinears.Add(collinear); _start = collinear.Segment.Start; _end = collinear.Segment.End; return true; }

            if (_start == collinear.Segment.Start)
            {
                _collinears.Add(collinear);
                _start = collinear.Segment.End;
                return true;
            }

            if (_start == collinear.Segment.End)
            {
                _collinears.Add(collinear);
                _start = collinear.Segment.Start;
                return true;
            }

            if (_end == collinear.Segment.Start)
            {
                _collinears.Add(collinear);
                _end = collinear.Segment.End;
                return true;
            }

            if (_end == collinear.Segment.End)
            {
                _collinears.Add(collinear);
                _end = collinear.Segment.Start;
                return true;
            }

            return false;
        }

        public bool AddLink(PlanarSegmentQ<T> link)
        {
            if (_start == link.Segment.Start) { _links.Add(link.Segment.End); return true; }
            if (_start == link.Segment.End) { _links.Add(link.Segment.Start); return true; }
            if (_end == link.Segment.Start) { _links.Add(link.Segment.End); return true; }
            if (_end == link.Segment.End) { _links.Add(link.Segment.Start); return true; }
            return false;
        }

        public bool IsApplicable()
        {
            if (!_collinears.Any()) { return false; }
            var collinear = _collinears.First();
            var ray = new Ray3DQ(collinear.Segment.Start, collinear.Segment.Vector);
            var projectionLine = _plane.GetPerpendicular(ray);
            if (projectionLine is null) { return false; }

            var linkDirection1 = (projectionLine.Projection(_links[0]) - collinear.Segment.Start).Direction;
            var linkDirection2 = (projectionLine.Projection(_links[1]) - collinear.Segment.Start).Direction;
            return Vector3DQ.Dot(linkDirection1, linkDirection2) < 0;
        }

        public Point3DQ GetApplicablePoint()
        {
            return IsApplicable() ? _collinears.First().Segment.Start : null;
        }
    }
}
