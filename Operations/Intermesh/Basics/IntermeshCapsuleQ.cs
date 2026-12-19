using BasicObjects.GeometricObjects;
using BasicObjects.MathExtensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Operations.Intermesh.Basics
{
    public class IntermeshCapsuleQ      
    {
        private static int _id = 0;
        private static object lockObject = new object();

        public IntermeshCapsuleQ(IntermeshPointQ a, IntermeshPointQ b)
        {
            A = a;
            B = b;
            lock (lockObject)
            {
                Id = _id++;
            }
            Key = new Combination2(A.Id, B.Id);
            Segment = new LineSegment3DQ(A.Point, B.Point);
        }
        public int Id { get; }
        public Combination2 Key { get; private set; }
        public IntermeshPointQ A { get; private set; }
        public IntermeshPointQ B { get; private set; }
        public LineSegment3DQ Segment { get; private set; }

        public IEnumerable<IntermeshPointQ> Points
        {
            get { yield return A; yield return B; }
        }
        public override string ToString()
        {
            return $"Intermesh Capsule {Key}";
        }

        public bool IsInteriorNearParallel(IntermeshCapsuleQ element)
        {
            if (Key == element.Key) { return false; }
            if (!Segment.PointIsWithIn(element.A.Point)) { return false; }
            if (!Segment.PointIsWithIn(element.B.Point)) { return false; }
            return Segment.Distance(element.A.Point) < GapConstantsQ.Resolver && Segment.Distance(element.B.Point) < GapConstantsQ.Resolver;
        }
    }
}
