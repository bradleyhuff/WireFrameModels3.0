using BasicObjects.GeometricObjects;

namespace Operations.ParallelSurfaces.Internals
{
    internal class QuadrangleQ
    {
        private static int _id = 0;
        private static object lockObject = new object();

        public QuadrangleQ(IPerimeterChainLinkQ link)
        {
            lock (lockObject)
            {
                Id = _id++;
            }

            BaseA = link.A;
            BaseB = link.B;
            NormalA = link.BinormalA;
            NormalB = link.BinormalB;
        }
        public int Id { get; }
        public Point3DQ BaseA { get; }
        public Point3DQ BaseB { get; }
        public Point3DQ SurfaceA { get; set; }
        public Point3DQ SurfaceB { get; set; }

        public Vector3DQ NormalA { get; }
        public Vector3DQ NormalB { get; }
    }
}
