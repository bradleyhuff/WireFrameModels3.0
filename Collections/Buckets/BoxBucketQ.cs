using BasicObjects.GeometricObjects;
using Collections.Buckets.Interfaces;

namespace Collections.Buckets
{
    public class BoxBucketQ
    {
        public const double MARGINS = 5e-6;
    }
    public class BoxBucketQ<T> : IBoxBucketQ<T> where T : IBoxQ
    {
        private BoxBucketInternalQ<T>? _boxBuckets = null;
        private List<T>? _boxNodes = null;

        public BoxBucketQ():this(Enumerable.Empty<T>()) { }
        public BoxBucketQ(IEnumerable<T> boxes)
        {
            if (boxes.Count() < BoxBucketInternalQ<T>.MAX_GROUP)
            {
                _boxNodes = boxes.ToList();
                return;
            }
            _boxBuckets = new BoxBucketInternalQ<T>(boxes);
        }

        private IEnumerable<T> FetchInternal(Rectangle3DQ box)
        {
            if (_boxBuckets is null) { return _boxNodes; }
            return _boxBuckets.Fetch(box);
        }

        public T[] Fetch(T input)
        {
            return FetchInternal(input.Box).Where(n => Rectangle3DQ.Overlaps(input.Box, n.Box)).ToArray();
        }

        public T[] Fetch(T input, double margin)
        {
            var box = input.Box.Margin(margin);
            return FetchInternal(box).Where(n => Rectangle3DQ.Overlaps(box, n.Box)).ToArray();
        }

        public T[] Fetch<G>(G input) where G : IBoxQ
        {
            return FetchInternal(input.Box).Where(n => Rectangle3DQ.Overlaps(input.Box, n.Box)).ToArray();
        }

        public T[] Fetch<G>(G input, double margin) where G : IBoxQ
        {
            var box = input.Box.Margin(margin);
            return FetchInternal(box).Where(n => Rectangle3DQ.Overlaps(box, n.Box)).ToArray();
        }

        public T[] Fetch(Rectangle3DQ box)
        {
            return FetchInternal(box).Where(n => Rectangle3DQ.Overlaps(box, n.Box)).ToArray();
        }

        public T[] Fetch(Rectangle3DQ box, double margin)
        {
            var boxM = box.Margin(margin);
            return FetchInternal(boxM).Where(n => Rectangle3DQ.Overlaps(boxM, n.Box)).ToArray();
        }

        public void Add(T box)
        {
            _boxNodes?.Add(box);
            SetBoxBuckets();
            if (_boxBuckets is null) { return; }
            if (!_boxBuckets.Box.Contains(box.Box))
            {
                var boxNodes = _boxBuckets.BoxNodes;
                boxNodes.Add(box);
                _boxBuckets = new BoxBucketInternalQ<T>(boxNodes);
                _boxNodes = null;
                return;
            }

            if (_boxNodes is null) { _boxBuckets.Add(box); }
            _boxNodes = null;
        }
        public void AddRange(IEnumerable<T> boxes)
        {
            _boxNodes?.AddRange(boxes);
            SetBoxBuckets();
            if (_boxBuckets is null) { return; }

            if (boxes.Any(b => !_boxBuckets.Box.Contains(b.Box)))
            {
                var boxNodes = _boxBuckets.BoxNodes;
                boxNodes.AddRange(boxes);
                _boxBuckets = new BoxBucketInternalQ<T>(boxNodes);
                return;
            }

            _boxBuckets.AddRange(boxes);
        }

        private void SetBoxBuckets()
        {
            if (_boxBuckets is null && _boxNodes.Count <= BoxBucketInternalQ<T>.MAX_GROUP) { return; }

            if (_boxBuckets is null)
            {
                _boxBuckets = new BoxBucketInternalQ<T>(_boxNodes);
            }
        }
    }
}
