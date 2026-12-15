using BasicObjects.GeometricObjects;

namespace Operations.Intermesh.Basics
{
    public class IntermeshIntersectionQ
    {
        private static int _id = 0;
        private static object lockObject = new object();
        public IntermeshIntersectionQ()
        {
            lock (lockObject)
            {
                Id = _id++;
            }
        }
        public int Id { get; }
        public bool IsSet { get; set; }
        public LineSegment3DQ[] Intersections { get; set; }
        public Triangle3DQ IntersectedTriangle { get; set; }
        public Triangle3DQ GatheringTriangle { get; set; }
    }
}
