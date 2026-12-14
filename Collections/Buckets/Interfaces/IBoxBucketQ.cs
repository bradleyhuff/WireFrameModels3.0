using BasicObjects.GeometricObjects;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collections.Buckets.Interfaces
{
    public interface IBoxBucketQ<T> where T : IBoxQ
    {
        T[] Fetch(T input);
        T[] Fetch<G>(G input) where G : IBoxQ;
        T[] Fetch(Rectangle3DQ box);

        void Add(T box);
        void AddRange(IEnumerable<T> boxes);
    }
}
