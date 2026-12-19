using BasicObjects.GeometricObjects;
using Collections.WireFrameMesh.Basics;
using Operations.Intermesh.Basics;

namespace Operations.ParallelSurfaces.Internals
{
    internal interface IPerimeterChainLinkQ
    {
        public int Id { get; }
        public Point3DQ A { get; }
        public Vector3DQ NormalA { get; }
        public Vector3DQ BinormalA { get; }

        public Point3DQ B { get; }
        public Vector3DQ NormalB { get; }
        public Vector3DQ BinormalB { get; }

        public PerimeterChainLinkQ Next { get; set; }
        public PerimeterChainLinkQ Last { get; set; }
    }

    internal class PerimeterChainLinkDirectSetQ : IPerimeterChainLinkQ
    {
        public PerimeterChainLinkDirectSetQ(Point3DQ a, Vector3DQ normalA, Vector3DQ binormalA, Point3DQ b, Vector3DQ normalB, Vector3DQ binormalB)
        {
            A = a;
            NormalA = normalA;
            BinormalA = binormalA;
            B = b;
            NormalB = normalB;
            BinormalB = binormalB;
            Id = PerimeterChainLink.GetId();
        }
        public int Id { get; }

        public Point3DQ A { get; }
        public Vector3DQ NormalA { get; }
        public Vector3DQ BinormalA { get; }

        public Point3DQ B { get; }
        public Vector3DQ NormalB { get; }
        public Vector3DQ BinormalB { get; }

        public PerimeterChainLinkQ Next { get; set; }
        public PerimeterChainLinkQ Last { get; set; }
    }

    internal class PerimeterChainLinkQ : IPerimeterChainLinkQ
    {
        private static int _id = 0;
        private static object lockObject = new object();

        private PositionNormalQ _a;
        private PositionNormalQ _b;

        public PerimeterChainLinkQ(PositionNormalQ a, PositionNormalQ b)
        {
            _a = a;
            _b = b;
            A = a.Position;
            NormalA = a.Normal;
            B = b.Position;
            NormalB = b.Normal;
            Id = GetId();

            PointA = IntermeshPointExtensionsQ.Fetch(A);
            PointB = IntermeshPointExtensionsQ.Fetch(B);
        }

        internal static int GetId()
        {
            lock (lockObject)
            {
                return _id++;
            }
        }

        public int Id { get; }

        public IntermeshPointQ PointA { get; }
        public IntermeshPointQ PointB { get; }

        public Point3DQ A { get; }
        public Vector3DQ NormalA { get; }
        public Vector3DQ BinormalA { 
            get
            {
                if(_BinormalA is null)
                {
                    GetBinormals();
                }
                return _BinormalA;
            }
        }
        public Point3DQ B { get; }
        public Vector3DQ NormalB { get; }
        public Vector3DQ BinormalB
        {
            get
            {
                if (_BinormalB is null)
                {
                    GetBinormals();
                }
                return _BinormalB;
            }
        }
        public PerimeterChainLinkQ Next { get; set; }
        public PerimeterChainLinkQ Last { get; set; }

        private Vector3DQ _BinormalA;
        private Vector3DQ _BinormalB;
        private void GetBinormals()
        {
            var pair = Vector3DQ.GetNearestParallelPair(GetBinormals(_a), GetBinormals(_b));
            _BinormalA = pair.VectorA;
            _BinormalB = pair.VectorB;
        }

        private IEnumerable<Vector3DQ> GetBinormals(PositionNormalQ pn)
        {
            var surfacePlane = new PlaneQ(Point3DQ.Zero, pn.Normal);
            return pn.PositionObject.PositionNormals.Where(pn2 => pn2.Id != pn.Id).Select(pn3 => pn3.Normal).Select(pn4 => surfacePlane.Projection(pn4)).ToList();
        }
    }
}
