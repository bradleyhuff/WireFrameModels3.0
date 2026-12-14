using BaseObjects.Transformations.Interfaces;
using System.Collections.Generic;
using E = BasicObjects.Math;
using BaseObjects.Math;

namespace BasicObjects.GeometricObjects
{
    public class Vector3DQ : IShape3DQ<Vector3DQ>
    {
        public Vector3DQ(Quadruple x, Quadruple y, Quadruple z) { X = x; Y = y; Z = z; }

        public Quadruple X { get; }
        public Quadruple Y { get; }
        public Quadruple Z { get; }

        public Point3DQ[] CardinalPoints { get { return []; } }
        public Vector3DQ[] CardinalVectors { get { return [this]; } }
        public Vector3DQ Constructor(Point3DQ[] cardinalPoints, Vector3DQ[] cardinalVectors)
        {
            return cardinalVectors[0];
        }

        public static Vector3DQ operator -(Vector3DQ vector)
        {
            return new Vector3DQ(-vector.X, -vector.Y, -vector.Z);
        }

        public static Vector3DQ operator -(Vector3DQ a, Vector3DQ b)
        {
            return new Vector3DQ(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        }

        public static Vector3DQ operator +(Vector3DQ a, Vector3DQ b)
        {
            return new Vector3DQ(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        }

        public static Vector3DQ operator *(Quadruple a, Vector3DQ b)
        {
            return new Vector3DQ(a * b.X, a * b.Y, a * b.Z);
        }
        public static Vector3DQ operator /(Vector3DQ a, Quadruple b)
        {
            var divide = 1 / b;
            return new Vector3DQ(a.X * divide, a.Y * divide, a.Z * divide);
        }

        public static Quadruple Dot(Vector3DQ a, Vector3DQ b)
        {
            return a.X * b.X + a.Y * b.Y + a.Z * b.Z;
        }
        public static Vector3DQ Cross(Vector3DQ a, Vector3DQ b)
        {
            return Cross(a.X, a.Y, a.Z, b.X, b.Y, b.Z);
        }
        public static Vector3DQ Cross(Quadruple aX, Quadruple aY, Quadruple aZ, Quadruple bX, Quadruple bY, Quadruple bZ)
        {
            return new Vector3DQ(
                aY * bZ - aZ * bY,
                aZ * bX - aX * bZ,
                aX * bY - aY * bX
                );
        }

        public static Vector3DQ Average(IEnumerable<Vector3DQ> source)
        {
            List<Vector3DQ> list = source.ToList();

            Vector3DQ sum = list[0].Direction;

            for (int i = 1; i < list.Count; i++)
            {
                sum += list[i].Direction;
            }

            return sum.Direction;
        }

        public static Vector3DQ Sum(IEnumerable<Vector3DQ> source)
        {
            List<Vector3DQ> list = source.ToList();

            Vector3DQ sum = list[0];
            for (int i = 1; i < list.Count; i++)
            {
                sum += list[i];
            }
            return sum;
        }

        public static Vector3DQ MinMagnitude(params Vector3DQ[] source)
        {
            Quadruple minValue = Quadruple.MaxValue;
            Vector3DQ minVector = null;
            foreach (Vector3DQ element in source)
            {
                if(element.Magnitude < minValue)
                {
                    minValue = element.Magnitude;
                    minVector = element;
                }
            }
            return minVector;
        }

        public static Vector3DQ MaxMagnitude(params Vector3DQ[] source)
        {
            Quadruple maxValue = 0;
            Vector3DQ maxVector = null;
            foreach (Vector3DQ element in source)
            {
                if (element.Magnitude > maxValue)
                {
                    maxValue = element.Magnitude;
                    maxVector = element;
                }
            }
            return maxVector;
        }

        public static Vector3DQ Interpolation(Vector3DQ a, Vector3DQ b, double alpha)
        {
            return (1 - alpha) * a + alpha * b;
        }

        private Quadruple _magnitude = 0;
        private bool _magnitudeFound = false;

        public Quadruple Magnitude
        {
            get
            {
                if (!_magnitudeFound)
                {
                    _magnitude = Quadruple.Sqrt(X * X + Y * Y + Z * Z);
                    _magnitudeFound = true;
                }
                return _magnitude;
            }
        }

        private Vector3DQ _direction = null;
        public Vector3DQ Direction
        {
            get
            {
                if (_direction is null)
                {
                    if (Quadruple.IsEqual(Magnitude, 0)) { return Vector3DQ.Zero; }
                    _direction = this / Magnitude;
                }
                return _direction;
            }
        }

        public static bool AreParallel(Vector3DQ a, Vector3DQ b, double ε = Quadruple.RadianDifferenceError)
        {
            var cross = Cross(a.Direction, b.Direction);
            return cross.Magnitude < ε && Quadruple.IsEqual(Quadruple.Sign(Dot(a.Direction, b.Direction)), 1);
        }

        public static bool ArePolar(Vector3DQ a, Vector3DQ b, double ε = Quadruple.RadianDifferenceError)
        {
            var cross = Cross(a.Direction, b.Direction);
            return cross.Magnitude < ε && Quadruple.Sign(Dot(a.Direction, b.Direction)) == -1;
        }

        public static bool AreOpposite(Vector3DQ a, Vector3DQ b, double ε = Quadruple.RadianDifferenceError)
        {
            return Quadruple.Sign(Dot(a.Direction, b.Direction)) == -1;
        }

        public static bool ArePerpendicular(Vector3DQ a, Vector3DQ b, double ε = Quadruple.RadianDifferenceError)
        {
            var dot = Quadruple.Abs(Dot(a.Direction, b.Direction));
            return dot < ε;
        }

        public override string ToString()
        {
            return $"[ X: {X.ToString("##0.000000")} Y: {Y.ToString("##0.000000")} Z: {Z.ToString("##0.000000")} ]";
        }

        public static Vector3DQ Zero { get; } = new Vector3DQ(0, 0, 0);
        public static Vector3DQ BasisX { get; } = new Vector3DQ(1, 0, 0);
        public static Vector3DQ BasisY { get; } = new Vector3DQ(0, 1, 0);
        public static Vector3DQ BasisZ { get; } = new Vector3DQ(0, 0, 1);

        public static Quadruple Angle(Vector3DQ a, Vector3DQ b)
        {
            var minus = (a.Direction - b.Direction).Magnitude;
            var plus = (a.Direction + b.Direction).Magnitude;
            Quadruple theta = 2 * Quadruple.Atan2(minus, plus);

            if (Quadruple.IsEqual(theta, 0, Quadruple.RadianDifferenceError)) { return 0; }
            if (Quadruple.IsEqual(theta, Quadruple.π, Quadruple.RadianDifferenceError)) { return Quadruple.π; }
            return theta;
        }

        public static Quadruple SignedAngle(Vector3DQ n, Vector3DQ a, Vector3DQ b)
        {
            var angle = Angle(a, b);
            var cross = Cross(b, a);
            var dot = Dot(cross, n);
            var sign = Quadruple.Sign(dot);
            if (sign == 0)
            {
                if (Quadruple.Sign(Dot(a, b)) == 1) { return 0; }
                return Quadruple.π;
            }
            return sign * angle;
        }

        public static (Vector3DQ VectorA, Vector3DQ VectorB) GetNearestParallelPair(IEnumerable<Vector3DQ> setA, IEnumerable<Vector3DQ> setB)
        {
            Quadruple maxDotProduct = -1;
            Vector3DQ pairA = Vector3DQ.Zero;
            Vector3DQ pairB = Vector3DQ.Zero;
            foreach (var normalA in setA)
            {
                foreach (var normalB in setB)
                {
                    var dotProduct = Dot(normalA, normalB);
                    if (dotProduct > maxDotProduct)
                    {
                        maxDotProduct = dotProduct;
                        pairA = normalA;
                        pairB = normalB;
                    }
                }
            }
            return ( pairA, pairB );
        }
    }
}
