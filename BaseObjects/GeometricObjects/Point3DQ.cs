using BaseObjects.GeometricObjects.Interfaces;
using BaseObjects.Transformations.Interfaces;
using Double = BasicObjects.Math.Double;
using BaseObjects.Math;
//using Quadruple = BasicObjects.Math.

namespace BasicObjects.GeometricObjects
{
    public class Point3DQ : IShape3DQ<Point3DQ>
    {
        public Point3DQ(Quadruple x, Quadruple y, Quadruple z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public Quadruple X { get; }
        public Quadruple Y { get; }
        public Quadruple Z { get; }

        public Point3DQ[] CardinalPoints { get { return [this]; } }
        public Vector3DQ[] CardinalVectors { get { return []; } }
        public Point3DQ Constructor(Point3DQ[] cardinalPoints, Vector3DQ[] cardinalVectors)
        {
            return cardinalPoints[0];
        }

        public override bool Equals(object? obj)
        {
            if (obj == null || obj is not Point3DQ) { return false; }
            Point3DQ compare = (Point3DQ)obj;
            return AreEqual(this, compare);
        }

        public static bool AreEqual(Point3DQ a, Point3DQ b, double error = Quadruple.DifferenceError)
        {
            var distanceX = Quadruple.Abs(a.X - b.X);
            if (distanceX > error) { return false; }
            var distanceY = Quadruple.Abs(a.Y - b.Y);
            if (distanceY > error) { return false; }
            var distanceZ = Quadruple.Abs(a.Z - b.Z);
            if (distanceZ > error) { return false; }
            return Quadruple.Sqrt(distanceX * distanceX + distanceY * distanceY + distanceZ * distanceZ) < error;
        }

        public override int GetHashCode()
        {
            return 0;
        }

        public Point3DQ? GetNearestPoint(params Point3DQ[] points)
        {
            Point3DQ? nearestPoint = null;
            var nearestDistance = Quadruple.MaxValue;

            foreach (var point in points)
            {
                var distance = Distance(point, this);
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearestPoint = point;
                }
            }

            return nearestPoint;
        }

        public static R GetNearestResult<R>(IEnumerable<R> results) where R: IResult
        {
            R nearestResult = default;
            double nearestDistance = double.MaxValue;

            foreach (var result in results)
            {
                if (result.Distance < nearestDistance)
                {
                    nearestDistance = result.Distance;
                    nearestResult = result;
                }
            }

            return nearestResult;
        }

        public Rectangle3DQ Margin(Quadruple margin)
        {
            return new Rectangle3DQ(this + new Vector3DQ(-margin, -margin, -margin), this + new Vector3DQ(margin, margin, margin));
        }

        public bool IsNaN
        {
            get { return Quadruple.IsNaN(X) || Quadruple.IsNaN(Y) || Quadruple.IsNaN(Z); }
        }

        public static bool AreCollinear(params Point3DQ[] points)
        {
            if (points.Length < 3) { throw new InvalidOperationException($"At least 3 points are required to check collinearity."); }
            var line = new Line3DQ(points.First(), points.Last());

            return points.Skip(1).SkipLast(1).All(p => line.PointIsOnLine(p));
        }

        public static bool AreCoplanar(params Point3DQ[] points)
        {
            if (points.Length < 4) { throw new InvalidOperationException($"At least 4 points are required to check coplanarity."); }
            var plane = new PlaneQ(points.First(), points.Skip(points.Length >> 1).First(), points.Last());

            return points.Skip(1).SkipLast(1).All(p => plane.PointIsOnPlane(p));
        }

        public static Vector3DQ operator -(Point3DQ a, Point3DQ b)
        {
            return new Vector3DQ(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        }
        public static Point3DQ operator +(Point3DQ a, Point3DQ b)
        {
            return new Point3DQ(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        }
        public static Point3DQ operator +(Point3DQ a, Vector3DQ b)
        {
            return new Point3DQ(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        }
        public static Point3DQ operator *(Quadruple a, Point3DQ b)
        {
            return new Point3DQ(a * b.X, a * b.Y, a * b.Z);
        }
        public static Point3DQ operator /(Point3DQ b, Quadruple a)
        {
            var divide = 1 / a;
            return new Point3DQ(b.X * divide, b.Y * divide, b.Z * divide);
        }
        public static bool operator ==(Point3DQ a, Point3DQ b)
        {
            return AreEqual(a, b);
        }
        public static bool operator !=(Point3DQ a, Point3DQ b)
        {
            return !AreEqual(a, b);
        }
        public static Point3DQ MidPoint(Point3DQ a, Point3DQ b)
        {
            return new Point3DQ((a.X + b.X) * 0.5, (a.Y + b.Y) * 0.5, (a.Z + b.Z) * 0.5);
        }
        public static Quadruple Distance(Point3DQ a, Point3DQ b)
        {
            if (a is null || b is null) { return Quadruple.NaN; }
            return Quadruple.Sqrt(Quadruple.Square(a.X - b.X) + Quadruple.Square(a.Y - b.Y) + Quadruple.Square(a.Z - b.Z));
        }

        public static Quadruple Distance(Quadruple ax, Quadruple ay, Quadruple az, Quadruple bx, Quadruple by, Quadruple bz)
        {
            return Quadruple.Sqrt(Quadruple.Square(ax - bx) + Quadruple.Square(ay - by) + Quadruple.Square(az - bz));
        }

        public static Point3DQ Average(IEnumerable<Point3DQ> source)
        {
            List<Point3DQ> list = source.ToList();

            Quadruple xSum = list[0].X;
            Quadruple ySum = list[0].Y;
            Quadruple zSum = list[0].Z;

            for (int i = 1; i < list.Count; i++)
            {
                xSum += list[i].X;
                ySum += list[i].Y;
                zSum += list[i].Z;
            }

            return new Point3DQ(xSum / list.Count, ySum / list.Count, zSum / list.Count);
        }

        public static Point3DQ Zero
        {
            get
            {
                return new Point3DQ(0, 0, 0);
            }
        }

        public static Point3DQ Interpolation(Point3DQ a, Point3DQ b, Quadruple alpha) //alpha = 0 returns a, alpha = 1 return b
        {
            return (1 - alpha) * a + alpha * b;
        }

        public override string ToString()
        {
            return $"[ X: {X.ToString("#,##0.000000000000000")} Y: {Y.ToString("#,##0.000000000000000")} Z: {Z.ToString("#,##0.000000000000000")} ]";
        }
    }

    public class PointComparerQ : IEqualityComparer<Point3DQ>
    {
        public bool Equals(Point3DQ x, Point3DQ y)
        {
            return Point3DQ.AreEqual(x, y);
        }
        public int GetHashCode(Point3DQ point)
        {
            return 0;
        }
    }
}
