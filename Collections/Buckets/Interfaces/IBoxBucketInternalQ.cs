using BasicObjects.GeometricObjects;

namespace Collections.Buckets.Interfaces
{
    internal interface IBoxBucketInternalQ<T> where T: IBoxQ
    {
        List<T> BoxNodes { get; }
        Rectangle3DQ Box { get; }
        Rectangle3DQ CenterBox { get; }
        IBoxBucketInternalQ<T> CreateInstance(Rectangle3DQ box, IEnumerable<T> boxNodes);
        List<T> Fetch(Rectangle3DQ box);
        void Add(T box);
        void AddRange(IEnumerable<T> boxes);
    }
}
