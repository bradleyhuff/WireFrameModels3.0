using BaseObjects;
using BasicObjects.GeometricObjects;
using BasicObjects.MathExtensions;
using Collections.Buckets;
using Collections.Buckets.Interfaces;
using BaseObjects.Math;

namespace Operations.Intermesh.Basics
{
    public class IntermeshSegmentQ : IBoxQ
    {
        private static int _id = 0;
        private static object lockObject = new object();

        private List<IntermeshCapsuleQ> _capsules = new List<IntermeshCapsuleQ>();
        private List<IntermeshCapsuleQ[]> _previous = new List<IntermeshCapsuleQ[]>();

        public IntermeshSegmentQ(IntermeshPointQ a, IntermeshPointQ b) : this(IntermeshCapsuleExtensionsQ.Fetch(a, b)) { }
        public IntermeshSegmentQ(IntermeshCapsuleQ capsule)
        {
            lock (lockObject)
            {
                Id = _id++;
            }
            OriginalA = capsule.A;
            OriginalB = capsule.B;
            OriginalKey = new Combination2(OriginalA.Id, OriginalB.Id);
            Segment = new LineSegment3DQ(OriginalA.Point, OriginalB.Point);
            _capsules.Add(capsule);
        }

        public int Id { get; }

        public IntermeshPointQ OriginalA { get; }
        public IntermeshPointQ OriginalB { get; }

        public IntermeshPointQ A
        {
            get
            {
                if (!_capsules.Any()) { return OriginalA; }
                return _capsules.First().A;//
            }
        }

        public IntermeshPointQ B
        {
            get
            {
                if (!_capsules.Any()) { return OriginalB; }
                return _capsules.Last().B;//
            }
        }

        public LineSegment3DQ Segment { get; private set; }

        public Quadruple SegmentAngleDifference
        {
            get
            {
                var vector1 = B.Point - A.Point;
                return Vector3DQ.Angle(vector1.Direction, Segment.Vector.Direction);
            }
        }
        public Quadruple CollinearDeviation
        {
            get
            {
                var line = new Line3DQ(A.Point, B.Point);
                var distances = _capsules.Points().Select(p => line.Distance(p.Point)).ToArray();
                return Quadruple.Max(distances);
            }
        }

        public IEnumerable<IntermeshPointQ> Points
        {
            get { yield return A; yield return B; }
        }

        public bool WasChanged
        {
            get { return _previous.Any(); }
        }

        public IReadOnlyList<IntermeshCapsuleQ> Capsules { get { return _capsules; } }

        public IntermeshSegmentQ Replacement { get; set; }

        public bool IsRemoved
        {
            get { return !_capsules.Any(); }
        }

        public void Remove()
        {
            AddPrevious(_capsules);
            _capsules.Clear();
        }

        public void ClearHistory()
        {
            _previous.Clear();
        }

        public void ReplaceStartAndEndWith(IntermeshPointQ a, IntermeshPointQ b)
        {
            if (_capsules.Count == 0)
            {
                _capsules.Add(IntermeshCapsuleExtensionsQ.Fetch(a, b));
            }
            else if (_capsules.Count == 1)
            {
                AddPrevious(Capsules);
                _capsules[0] = IntermeshCapsuleExtensionsQ.Fetch(a, b);
            }
            else
            {
                AddPrevious(Capsules);

                var firstPoint = _capsules[0].B;
                var lastPoint = _capsules[_capsules.Count - 1].A;
                var firstElement = IntermeshCapsuleExtensionsQ.Fetch(a, firstPoint);
                var lastElement = IntermeshCapsuleExtensionsQ.Fetch(lastPoint, b);

                _capsules[0] = firstElement;
                _capsules[_capsules.Count - 1] = lastElement;
            }
            Segment = new LineSegment3DQ(a.Point, b.Point);
        }

        public bool CapsuleSplit(IntermeshPointQ p)
        {
            if (_capsules.Points().Any(c => c.Id == p.Id)) { return false; }
            var split = GetCapsuleToSplit(p);
            if (split is not null)
            {
                var previousCapsules = _capsules.ToArray();
                var split1 = IntermeshCapsuleExtensionsQ.Fetch(split.A, p);
                var split2 = IntermeshCapsuleExtensionsQ.Fetch(p, split.B);

                if (_capsules.Any(c => c.Id == split1.Id)) { return false; }
                if (_capsules.Any(c => c.Id == split2.Id)) { return false; }

                if (_capsules.Replace(split, [split1, split2]))
                {
                    AddPrevious(previousCapsules);
                }
                else { return false; }


                return true;
            }

            return false;
        }

        internal bool CapsuleReplace(IntermeshCapsuleQ split, IEnumerable<IntermeshCapsuleQ> replaceWith)
        {
            var previousCapsules = _capsules.ToArray();
            if (_capsules.Replace(split, replaceWith))
            {
                AddPrevious(previousCapsules);
                return true;
            }
            return false;
        }

        private IntermeshCapsuleQ GetCapsuleToSplit(IntermeshPointQ p)
        {
            var eligibleCapsules = new List<IntermeshCapsuleQ>();

            foreach (var capsule in _capsules.Where(c => c.A.Id != p.Id && c.B.Id != p.Id))
            {
                var projection = capsule.Segment.Projection(p.Point, GapConstantsQ.Resolver);
                if (projection is null) { continue; }
                var distance = Point3DQ.Distance(projection, p.Point);
                if (distance < GapConstantsQ.Resolver)
                {
                    eligibleCapsules.Add(capsule);
                }
            }

            return eligibleCapsules.Nearest(p);
        }

        public bool ExtendWith(IntermeshPointQ p)
        {
            if (A.Id == p.Id || B.Id == p.Id) { return false; }

            var distanceA = Point3DQ.Distance(p.Point, A.Point);
            var distanceB = Point3DQ.Distance(p.Point, B.Point);

            var projection = Segment.Projection(p.Point, 0);
            if (projection is not null && distanceA > GapConstantsQ.Resolver && distanceB > GapConstantsQ.Resolver) { return false; }

            AddPrevious(Capsules);
            if (distanceA < distanceB)
            {
                _capsules.Insert(0, IntermeshCapsuleExtensionsQ.Fetch(p, _capsules.First().A));
            }
            else
            {
                _capsules.Add(IntermeshCapsuleExtensionsQ.Fetch(_capsules.Last().B, p));
            }

            return true;
        }

        public bool ReplaceWith(IntermeshPointQ old_, IntermeshPointQ new_)
        {
            if (old_.Id == new_.Id) { return false; }
            if (!_capsules.SelectMany(c => c.Points).Any(p => p.Id == old_.Id))
            {
                return false;
            }
            AddPrevious(Capsules);
            for (int i = 0; i < _capsules.Count; i++)
            {
                if (_capsules[i].A.Id == old_.Id) { _capsules[i] = IntermeshCapsuleExtensionsQ.Fetch(new_, _capsules[i].B); }
                if (_capsules[i].B.Id == old_.Id) { _capsules[i] = IntermeshCapsuleExtensionsQ.Fetch(_capsules[i].A, new_); }
            }

            return true;
        }

        private void AddPrevious(IEnumerable<IntermeshCapsuleQ> previous)
        {
            _previous.Add(previous.ToArray());
        }

        public Combination2 OriginalKey { get; }

        public Combination2 Key
        {
            get { return new Combination2(A.Id, B.Id); }
        }

        public IntermeshPointQ KeyPointA
        {
            get { return A.Id == Key.Indicies.First() ? A : B; }
        }

        public IntermeshPointQ KeyPointB
        {
            get { return B.Id == Key.Indicies.First() ? A : B; }
        }

        private Rectangle3DQ _box;
        public Rectangle3DQ Box
        {
            get
            {
                if (_box is null && OriginalA is not null && OriginalB is not null)
                {
                    _box = Rectangle3DQ.Containing(OriginalA.Point, OriginalB.Point).Margin(BoxBucket.MARGINS);
                }
                return _box;
            }
        }

        private List<IntermeshSegmentQ> _contacts = new List<IntermeshSegmentQ>();
        public IReadOnlyList<IntermeshSegmentQ> Contacts { get { return _contacts; } }

        public bool AddContacts(IntermeshSegmentQ segment)
        {
            if (Id == segment.Id) { return false; }
            if (_contacts.Any(c => c.Id == segment.Id)) { return false; }

            _contacts.Add(segment);
            return true;
        }

        public int AddRangeContacts(IEnumerable<IntermeshSegmentQ> segments)
        {
            int count = 0;
            foreach (var segment in segments)
            {
                count += AddContacts(segment) ? 1 : 0;
            }
            return count;
        }

        public void ClearContacts()
        {
            _contacts.Clear();
        }

        public override int GetHashCode()
        {
            return Id;
        }
        public override string ToString()
        {
            return $"Intermesh Segment Key: {Key} Id: {Id}";
        }
    }
}
