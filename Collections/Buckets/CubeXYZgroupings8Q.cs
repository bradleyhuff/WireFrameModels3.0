using Collections.Buckets.Interfaces;
using BasicObjects.GeometricObjects;
using System.Linq.Expressions;

namespace Collections.Buckets
{
    internal class CubeXYZgroupings8Q<T> where T : IBoxQ
    {
        internal CubeXYZgroupings8Q(IBoxBucketInternalQ<T> bucket)
        {
            Bucket = bucket;
        }

        internal IBoxBucketInternalQ<T> Bucket { get; private set; }

        internal List<T> Fetch(Rectangle3DQ box)
        {
            if (Bucket is null || !Bucket.Box.Contains(box)) { return null; }

            int caseNumber = GetCase(box);

            switch (caseNumber)
            {
                case 1: return ReturnX4(box);
                case 2: return ReturnY4(box);
                case 3: return ReturnXY2(box);
                case 4: return ReturnZ4(box);
                case 5: return ReturnXZ2(box);
                case 6: return ReturnYZ2(box);
                case 7: return ReturnXYZ1(box);
            }

            return null;
        }

        private int GetCase(Rectangle3DQ box)
        {
            var boxMaxPoint = box.MaxPoint;
            var boxMinPoint = box.MinPoint;
            var bucketCenterBoxMinPoint = Bucket.CenterBox.MinPoint;
            var bucketCenterBoxMaxPoint = Bucket.CenterBox.MaxPoint;

            bool centerX = bucketCenterBoxMinPoint.X < boxMinPoint.X && boxMaxPoint.X < bucketCenterBoxMaxPoint.X;
            bool centerY = bucketCenterBoxMinPoint.Y < boxMinPoint.Y && boxMaxPoint.Y < bucketCenterBoxMaxPoint.Y;
            bool centerZ = bucketCenterBoxMinPoint.Z < boxMinPoint.Z && boxMaxPoint.Z < bucketCenterBoxMaxPoint.Z;

            int digitX = centerX ? 1 : 0;
            int digitY = centerY ? 1 : 0;
            int digitZ = centerZ ? 1 : 0;

            return digitZ << 2 | digitY << 1 | digitX;
        }

        private IBoxBucketInternalQ<T>[] _partsX4 = null;
        private IBoxBucketInternalQ<T>[] _partsY4 = null;
        private IBoxBucketInternalQ<T>[] _partsZ4 = null;
        private IBoxBucketInternalQ<T>[] _partsXY2 = null;
        private IBoxBucketInternalQ<T>[] _partsXZ2 = null;
        private IBoxBucketInternalQ<T>[] _partsYZ2 = null;
        private IBoxBucketInternalQ<T> _partsXYZ1 = null;

        internal IEnumerable<IBoxBucketInternalQ<T>> GetSubBoxBuckets()
        {
            if (_partsX4 is not null) { foreach (var element in _partsX4){ yield return element; } }
            if (_partsY4 is not null) { foreach (var element in _partsY4) { yield return element; } }
            if (_partsZ4 is not null) { foreach (var element in _partsZ4) { yield return element; } }

            if (_partsXY2 is not null) { foreach (var element in _partsXY2) { yield return element; } }
            if (_partsXZ2 is not null) { foreach (var element in _partsXZ2) { yield return element; } }
            if (_partsYZ2 is not null) { foreach (var element in _partsYZ2) { yield return element; } }

            if(_partsXYZ1 is not null) { yield return _partsXYZ1; }
        }

        private List<T> ReturnX4(Rectangle3DQ box)
        {
            bool ok = SharedQ.GetYZindicies4(Bucket.Box, box, out int index4);
            if (!ok) { return null; }
            BuildPartsX4();
            return _partsX4[index4].Fetch(box);
        }

        private List<T> ReturnY4(Rectangle3DQ box)
        {
            bool ok = SharedQ.GetXZindicies4(Bucket.Box, box, out int index4);
            if (!ok) { return null; }
            BuildPartsY4();
            return _partsY4[index4].Fetch(box);
        }

        private List<T> ReturnZ4(Rectangle3DQ box)
        {
            bool ok = SharedQ.GetXYindicies4(Bucket.Box, box, out int index4);
            if (!ok) { return null; }
            BuildPartsZ4();
            return _partsZ4[index4].Fetch(box);
        }

        private List<T> ReturnXY2(Rectangle3DQ box)
        {
            bool ok = SharedQ.GetZindicies2(Bucket.Box, box, out int index2);
            if (!ok) { return null; }
            BuildPartsXY2();
            return _partsXY2[index2].Fetch(box);
        }

        private List<T> ReturnXZ2(Rectangle3DQ box)
        {
            bool ok = SharedQ.GetYindicies2(Bucket.Box, box, out int index2);
            if (!ok) { return null; }
            BuildPartsXZ2();
            return _partsXZ2[index2].Fetch(box);
        }

        private List<T> ReturnYZ2(Rectangle3DQ box)
        {
            bool ok = SharedQ.GetXindicies2(Bucket.Box, box, out int index2);
            if (!ok) { return null; }
            BuildPartsYZ2();
            return _partsYZ2[index2].Fetch(box);
        }

        private List<T> ReturnXYZ1(Rectangle3DQ box)
        {
            BuildPartsXYZ1();
            return _partsXYZ1.Fetch(box);
        }

        private void BuildPartsX4()
        {
            if (_partsX4 is not null) { return; }
            _partsX4 = SharedQ.CenterYZsplit4(Bucket);
        }

        private void BuildPartsY4()
        {
            if (_partsY4 is not null) { return; }
            _partsY4 = SharedQ.CenterXZsplit4(Bucket);
        }

        private void BuildPartsZ4()
        {
            if (_partsZ4 is not null) { return; }
            _partsZ4 = SharedQ.CenterXYsplit4(Bucket);

        }

        private void BuildPartsXY2()
        {
            if (_partsXY2 is not null) { return; }
            _partsXY2 = SharedQ.CenterZsplit2(Bucket);
        }

        private void BuildPartsXZ2()
        {
            if (_partsXZ2 is not null) { return; }
            _partsXZ2 = SharedQ.CenterYsplit2(Bucket);
        }

        private void BuildPartsYZ2()
        {
            if (_partsYZ2 is not null) { return; }
            _partsYZ2 = SharedQ.CenterXsplit2(Bucket);
        }

        private void BuildPartsXYZ1()
        {
            if (_partsXYZ1 is not null) { return; }
            _partsXYZ1 = SharedQ.CenterFilter(Bucket);
        }
    }
}
