
using BasicObjects.GeometricObjects;
using Operations.Intermesh.Basics;
using Operations.SurfaceSegmentChaining.Basics.Abstractions;
using BaseObjects.Math;

namespace Operations.PlanarFilling.Basics
{
    public class PlanarFillingGroupQ : LoopGroupObjects
    {
        public PlanarFillingGroupQ(PlaneQ plane, Quadruple testSegmentLength) : base()
        {
            Plane = plane;
            TestSegmentLength = testSegmentLength;
        }

        public PlanarFillingGroupQ(int triangleId, PlaneQ plane, Quadruple testSegmentLength) : base()
        {
            Plane = plane;
            TestSegmentLength = testSegmentLength;
            TriangleId = triangleId;
        }
        public PlaneQ Plane { get; protected set; }
        public Quadruple TestSegmentLength { get; protected set; }

        public int TriangleId { get; }

        public override PlanarFillingGroupQ Clone()
        {
            return new PlanarFillingGroupQ(TriangleId, Plane, TestSegmentLength);
        }


    }
}
