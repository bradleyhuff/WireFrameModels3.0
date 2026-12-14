
using BaseObjects.Transformations.Interfaces;

namespace BasicObjects.GeometricObjects
{
    public class Ray3DQ : IShape3DQ<Ray3DQ>
    {
        public Ray3DQ(Point3DQ point, Vector3DQ normal)
        {
            Point = point;
            Normal = normal;
        }

        public Point3DQ Point { get; }
        public Vector3DQ Normal { get; private set; }

        private PlaneQ _plane;
        public PlaneQ Plane
        {
            get
            {
                if (_plane is null)
                {
                    _plane = new PlaneQ(this);
                }
                return _plane;
            }
        }

        private Line3DQ _line;

        public Line3DQ Line
        {
            get
            {
                if(_line is null)
                {
                    _line = new Line3DQ(Point, Normal);
                }
                return _line;
            }
        }

        public Point3DQ[] CardinalPoints { get { return [Point]; } }
        public Vector3DQ[] CardinalVectors { get { return [Normal]; } }
        public Ray3DQ Constructor(Point3DQ[] cardinalPoints, Vector3DQ[] cardinalVectors)
        {
            return new Ray3DQ(cardinalPoints[0], cardinalVectors[0]);
        }

        public static Ray3DQ Average(IEnumerable<Ray3DQ> source)
        {
            return new Ray3DQ(Point3DQ.Average(source.Select(s => s.Point)), Vector3DQ.Average(source.Select(s => s.Normal)));
        }

        public static Ray3DQ Interpolation(Ray3DQ a, Ray3DQ b, double alpha)
        {
            return new Ray3DQ(Point3DQ.Interpolation(a.Point, b.Point, alpha), Vector3DQ.Interpolation(a.Normal, b.Normal, alpha));
        }

        private bool _wasInverted = false;

        public void InvertNormal()
        {
            if (_wasInverted || Normal is null) { return; }
            Normal = -Normal;
            _wasInverted = true;
        }


        public override bool Equals(object? obj)
        {
            if (obj == null || obj is not Ray3DQ) { return false; }
            Ray3DQ compare = (Ray3DQ)obj;
            return compare.Point.Equals(Point) && Vector3DQ.AreParallel(compare.Normal, Normal);
        }

        public override int GetHashCode()
        {
            return 0;
        }

        public override string ToString()
        {
            return $"{Point}{Normal.Direction}";
        }

        public static bool operator ==(Ray3DQ a, Ray3DQ b)
        {
            return a.Equals(b);
        }
        public static bool operator !=(Ray3DQ a, Ray3DQ b)
        {
            return !a.Equals(b);
        }
    }
}
