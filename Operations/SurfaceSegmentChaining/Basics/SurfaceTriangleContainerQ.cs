using BasicObjects.GeometricObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Operations.SurfaceSegmentChaining.Basics
{
    internal class SurfaceTriangleContainerQ<T>
    {
        private static int _id = 0;
        private static object lockObject = new object();
        public SurfaceTriangleContainerQ(SurfaceRayContainerQ<T> a, SurfaceRayContainerQ<T> b, SurfaceRayContainerQ<T> c, SurfaceRayContainerQ<T>[] loop, int fillId)
        {
            A = a;
            B = b;
            C = c;
            Loop = loop;
            Triangle = new SurfaceTriangleQ(a, b, c);
            lock (lockObject)
            {
                Id = _id++;
            }
            FillId = fillId;
        }

        public int Id { get; }
        public int FillId { get; }
        public SurfaceTriangleQ Triangle { get; }

        public SurfaceRayContainerQ<T> A { get; }
        public SurfaceRayContainerQ<T> B { get; }
        public SurfaceRayContainerQ<T> C { get; }
        public SurfaceRayContainerQ<T>[] Loop { get; }
    }
}
