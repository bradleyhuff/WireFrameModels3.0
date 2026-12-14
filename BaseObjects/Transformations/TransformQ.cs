using BaseObjects.Math;
using BaseObjects.Transformations.Interfaces;
using BasicObjects.GeometricObjects;

namespace BaseObjects.Transformations
{
    public class TransformQ : ITransformQ
    {
        private Quadruple p00;
        private Quadruple p01;
        private Quadruple p02;
        private Quadruple p03;

        private Quadruple p10;
        private Quadruple p11;
        private Quadruple p12;
        private Quadruple p13;

        private Quadruple p20;
        private Quadruple p21;
        private Quadruple p22;
        private Quadruple p23;

        private Quadruple p30;
        private Quadruple p31;
        private Quadruple p32;
        private Quadruple p33;


        private Quadruple n00;
        private Quadruple n01;
        private Quadruple n02;

        private Quadruple n10;
        private Quadruple n11;
        private Quadruple n12;

        private Quadruple n20;
        private Quadruple n21;
        private Quadruple n22;

        public Point3DQ Apply(Point3DQ point)
        {
            Quadruple x = p00 * point.X + p01 * point.Y + p02 * point.Z + p03;
            Quadruple y = p10 * point.X + p11 * point.Y + p12 * point.Z + p13;
            Quadruple z = p20 * point.X + p21 * point.Y + p22 * point.Z + p23;

            return new Point3DQ(x, y, z);
        }

        public Vector3DQ Apply(Vector3DQ normal)
        {
            Quadruple x = n00 * normal.X + n01 * normal.Y + n02 * normal.Z;
            Quadruple y = n10 * normal.X + n11 * normal.Y + n12 * normal.Z;
            Quadruple z = n20 * normal.X + n21 * normal.Y + n22 * normal.Z;

            return new Vector3DQ(x, y, z).Direction;
        }

        public Triangle3DQ Apply(Triangle3DQ triangle)
        {
            return new Triangle3DQ(Apply(triangle.A), Apply(triangle.B), Apply(triangle.C));
        }

        public TransformQ Rotate(Vector3DQ axis, Quadruple angle)
        {
            return Rotation(axis, angle);
        }
        public TransformQ Reflect(Vector3DQ n)
        {
            return Reflection(n) * this;
        }
        public TransformQ ShearAtXY(Quadruple x, Quadruple y)
        {
            return ShearXY(x, y) * this;
        }
        public TransformQ ShearAtYZ(Quadruple y, Quadruple z)
        {
            return ShearYZ(y, z) * this;
        }
        public TransformQ ShearAtXZ(Quadruple x, Quadruple z)
        {
            return ShearXZ(x, z) * this;
        }
        public TransformQ Translate(Vector3DQ vector)
        {
            return Translation(vector) * this;
        }
        public TransformQ AtScale(Quadruple size)
        {
            return Scale(size) * this;
        }
        public TransformQ AtScale(Quadruple x, Quadruple y, Quadruple z)
        {
            return Scale(x, y, z) * this;
        }

        public TransformQ AtVector(Vector3DQ vector)
        {
            return Translation(vector) * this * Translation(-1 * vector);
        }
        public TransformQ AtAxis(Vector3DQ axis, Quadruple angle)
        {
            return Rotation(axis, angle) * this * Rotation(axis, -angle);
        }

        public static TransformQ operator *(TransformQ a, TransformQ b)
        {
            TransformQ c = new TransformQ();

            c.p00 = a.p00 * b.p00 + a.p01 * b.p10 + a.p02 * b.p20 + a.p03 * b.p30;
            c.p01 = a.p00 * b.p01 + a.p01 * b.p11 + a.p02 * b.p21 + a.p03 * b.p31;
            c.p02 = a.p00 * b.p02 + a.p01 * b.p12 + a.p02 * b.p22 + a.p03 * b.p32;
            c.p03 = a.p00 * b.p03 + a.p01 * b.p13 + a.p02 * b.p23 + a.p03 * b.p33;

            c.p10 = a.p10 * b.p00 + a.p11 * b.p10 + a.p12 * b.p20 + a.p13 * b.p30;
            c.p11 = a.p10 * b.p01 + a.p11 * b.p11 + a.p12 * b.p21 + a.p13 * b.p31;
            c.p12 = a.p10 * b.p02 + a.p11 * b.p12 + a.p12 * b.p22 + a.p13 * b.p32;
            c.p13 = a.p10 * b.p03 + a.p11 * b.p13 + a.p12 * b.p23 + a.p13 * b.p33;

            c.p20 = a.p20 * b.p00 + a.p21 * b.p10 + a.p22 * b.p20 + a.p23 * b.p30;
            c.p21 = a.p20 * b.p01 + a.p21 * b.p11 + a.p22 * b.p21 + a.p23 * b.p31;
            c.p22 = a.p20 * b.p02 + a.p21 * b.p12 + a.p22 * b.p22 + a.p23 * b.p32;
            c.p23 = a.p20 * b.p03 + a.p21 * b.p13 + a.p22 * b.p23 + a.p23 * b.p33;

            c.p30 = a.p30 * b.p00 + a.p31 * b.p10 + a.p32 * b.p20 + a.p33 * b.p30;
            c.p31 = a.p30 * b.p01 + a.p31 * b.p11 + a.p32 * b.p21 + a.p33 * b.p31;
            c.p32 = a.p30 * b.p02 + a.p31 * b.p12 + a.p32 * b.p22 + a.p33 * b.p32;
            c.p33 = a.p30 * b.p03 + a.p31 * b.p13 + a.p32 * b.p23 + a.p33 * b.p33;


            c.n00 = a.n00 * b.n00 + a.n01 * b.n10 + a.n02 * b.n20;
            c.n01 = a.n00 * b.n01 + a.n01 * b.n11 + a.n02 * b.n21;
            c.n02 = a.n00 * b.n02 + a.n01 * b.n12 + a.n02 * b.n22;

            c.n10 = a.n10 * b.n00 + a.n11 * b.n10 + a.n12 * b.n20;
            c.n11 = a.n10 * b.n01 + a.n11 * b.n11 + a.n12 * b.n21;
            c.n12 = a.n10 * b.n02 + a.n11 * b.n12 + a.n12 * b.n22;

            c.n20 = a.n20 * b.n00 + a.n21 * b.n10 + a.n22 * b.n20;
            c.n21 = a.n20 * b.n01 + a.n21 * b.n11 + a.n22 * b.n21;
            c.n22 = a.n20 * b.n02 + a.n21 * b.n12 + a.n22 * b.n22;

            return c;
        }

        public static TransformQ Reflection(Vector3DQ n)
        {
            return Reflection(n.X, n.Y, n.Z);
        }

        public static TransformQ Reflection(Quadruple x, Quadruple y, Quadruple z)
        {
            var n = new Vector3DQ(x, y, z).Direction;

            TransformQ t = new TransformQ();
            t.p00 = 1 - 2 * n.X * n.X;
            t.p01 = -2 * n.X * n.Y;
            t.p02 = -2 * n.X * n.Z;
            t.p03 = 0;

            t.p10 = -2 * n.X * n.Y;
            t.p11 = 1 - 2 * n.Y * n.Y;
            t.p12 = -2 * n.Y * n.Z;
            t.p13 = 0;

            t.p20 = -2 * n.X * n.Z;
            t.p21 = -2 * n.Y * n.Z;
            t.p22 = 1 - 2 * n.Z * n.Z;
            t.p23 = 0;

            t.p30 = 0;
            t.p31 = 0;
            t.p32 = 0;
            t.p33 = 1;

            t.n00 = t.p00;
            t.n01 = t.p01;
            t.n02 = t.p02;

            t.n10 = t.p10;
            t.n11 = t.p11;
            t.n12 = t.p12;

            t.n20 = t.p20;
            t.n21 = t.p21;
            t.n22 = t.p22;

            return t;

        }

        public static TransformQ Rotation(Vector3DQ axis, Quadruple angle)
        {
            return Rotation(axis.X, axis.Y, axis.Z, angle);
        }

        public static TransformQ Rotation(Quadruple x, Quadruple y, Quadruple z, Quadruple angle)
        {
            var axis = new Vector3DQ(x, y, z).Direction;
            var cc = 1 - Quadruple.Cos(angle);
            var s = Quadruple.Sin(angle);
            var c = Quadruple.Cos(angle);

            TransformQ t = new TransformQ();
            t.p00 = axis.X * axis.X * cc + c;
            t.p01 = axis.Y * axis.X * cc - axis.Z * s;
            t.p02 = axis.Z * axis.X * cc + axis.Y * s;
            t.p03 = 0;

            t.p10 = axis.X * axis.Y * cc + axis.Z * s;
            t.p11 = axis.Y * axis.Y * cc + c;
            t.p12 = axis.Z * axis.Y * cc - axis.X * s;
            t.p13 = 0;

            t.p20 = axis.X * axis.Z * cc - axis.Y * s;
            t.p21 = axis.Y * axis.Z * cc + axis.X * s;
            t.p22 = axis.Z * axis.Z * cc + c;
            t.p23 = 0;

            t.p30 = 0;
            t.p31 = 0;
            t.p32 = 0;
            t.p33 = 1;

            t.n00 = t.p00;
            t.n01 = t.p01;
            t.n02 = t.p02;

            t.n10 = t.p10;
            t.n11 = t.p11;
            t.n12 = t.p12;

            t.n20 = t.p20;
            t.n21 = t.p21;
            t.n22 = t.p22;

            return t;
        }

        public static TransformQ Identity()
        {
            TransformQ t = new TransformQ();
            t.p00 = 1;
            t.p01 = 0;
            t.p02 = 0;
            t.p03 = 0;

            t.p10 = 0;
            t.p11 = 1;
            t.p12 = 0;
            t.p13 = 0;

            t.p20 = 0;
            t.p21 = 0;
            t.p22 = 1;
            t.p23 = 0;

            t.p30 = 0;
            t.p31 = 0;
            t.p32 = 0;
            t.p33 = 1;

            t.n00 = 1;
            t.n01 = 0;
            t.n02 = 0;

            t.n10 = 0;
            t.n11 = 1;
            t.n12 = 0;

            t.n20 = 0;
            t.n21 = 0;
            t.n22 = 1;

            return t;
        }

        public static TransformQ Scale(Quadruple size)
        {
            return Scale(size, size, size);
        }

        public static TransformQ Scale(Quadruple x, Quadruple y, Quadruple z)
        {
            TransformQ t = new TransformQ();
            t.p00 = x;
            t.p01 = 0;
            t.p02 = 0;
            t.p03 = 0;

            t.p10 = 0;
            t.p11 = y;
            t.p12 = 0;
            t.p13 = 0;

            t.p20 = 0;
            t.p21 = 0;
            t.p22 = z;
            t.p23 = 0;

            t.p30 = 0;
            t.p31 = 0;
            t.p32 = 0;
            t.p33 = 1;

            t.n00 = 1 / t.p00;
            t.n01 = t.p01;
            t.n02 = t.p02;

            t.n10 = t.p10;
            t.n11 = 1 / t.p11;
            t.n12 = t.p12;

            t.n20 = t.p20;
            t.n21 = t.p21;
            t.n22 = 1 / t.p22;

            return t;
        }

        public static TransformQ ShearXY(Quadruple x, Quadruple y)
        {
            TransformQ t = new TransformQ();
            t.p00 = 1;
            t.p01 = 0;
            t.p02 = x;
            t.p03 = 0;

            t.p10 = 0;
            t.p11 = 1;
            t.p12 = y;
            t.p13 = 0;

            t.p20 = 0;
            t.p21 = 0;
            t.p22 = 1;
            t.p23 = 0;

            t.p30 = 0;
            t.p31 = 0;
            t.p32 = 0;
            t.p33 = 1;

            t.n00 = 1;
            t.n01 = 0;
            t.n02 = 0;

            t.n10 = 0;
            t.n11 = 1;
            t.n12 = 0;

            t.n20 = -x;
            t.n21 = -y;
            t.n22 = 1;

            return t;
        }

        public static TransformQ ShearXZ(Quadruple x, Quadruple z)
        {
            TransformQ t = new TransformQ();
            t.p00 = 1;
            t.p01 = x;
            t.p02 = 0;
            t.p03 = 0;

            t.p10 = 0;
            t.p11 = 1;
            t.p12 = 0;
            t.p13 = 0;

            t.p20 = 0;
            t.p21 = z;
            t.p22 = 1;
            t.p23 = 0;

            t.p30 = 0;
            t.p31 = 0;
            t.p32 = 0;
            t.p33 = 1;

            t.n00 = 1;
            t.n01 = 0;
            t.n02 = 0;

            t.n10 = -x;
            t.n11 = 1;
            t.n12 = -z;

            t.n20 = 0;
            t.n21 = 0;
            t.n22 = 1;

            return t;
        }

        public static TransformQ ShearYZ(Quadruple y, Quadruple z)
        {
            TransformQ t = new TransformQ();
            t.p00 = 1;
            t.p01 = 0;
            t.p02 = 0;
            t.p03 = 0;

            t.p10 = y;
            t.p11 = 1;
            t.p12 = 0;
            t.p13 = 0;

            t.p20 = z;
            t.p21 = 0;
            t.p22 = 1;
            t.p23 = 0;

            t.p30 = 0;
            t.p31 = 0;
            t.p32 = 0;
            t.p33 = 1;

            t.n00 = 1;
            t.n01 = -y;
            t.n02 = -z;

            t.n10 = 0;
            t.n11 = 1;
            t.n12 = 0;

            t.n20 = 0;
            t.n21 = 0;
            t.n22 = 1;

            return t;
        }

        public static TransformQ Translation(Vector3DQ vector)
        {
            return Translation(vector.X, vector.Y, vector.Z);
        }

        public static TransformQ TranslateToPoint(Point3DQ point)
        {
            return Translation(Point3DQ.Zero - point);
        }

        public static TransformQ TranslateToPointAndScale(Point3DQ point, Quadruple scale)
        {
            return Scale(scale) * TranslateToPoint(point);
        }

        public static TransformQ DirectionalScaling(Point3DQ center, Vector3DQ scaleDirection, Quadruple scale)
        {
            scaleDirection = scaleDirection.Direction;
            var basisAxis = GetBasisAxis(scaleDirection);
            var rotationalAxis = Vector3DQ.Cross(basisAxis, scaleDirection);
            var rotationAngle = Vector3DQ.SignedAngle(rotationalAxis, basisAxis, scaleDirection);
            var basisX = basisAxis == Vector3DQ.BasisX;
            var basisY = basisAxis == Vector3DQ.BasisY;
            var basisZ = basisAxis == Vector3DQ.BasisZ;

            return TranslateToPoint(-1 * center) * 
                Rotation(rotationalAxis, -rotationAngle) * 
                Scale(basisX ? scale : 1, basisY ? scale : 1, basisZ ? scale : 1) * 
                Rotation(rotationalAxis, rotationAngle) * 
                TranslateToPoint(center);
        }

        private static Vector3DQ GetBasisAxis(Vector3DQ scaleDirection)
        {
            var dotX = Quadruple.Abs(Vector3DQ.Dot(scaleDirection, Vector3DQ.BasisX));
            var dotY = Quadruple.Abs(Vector3DQ.Dot(scaleDirection, Vector3DQ.BasisY));
            var dotZ = Quadruple.Abs(Vector3DQ.Dot(scaleDirection, Vector3DQ.BasisZ));

            if (dotX < dotY && dotX < dotZ) { return Vector3DQ.BasisX; }
            if (dotY < dotZ && dotY < dotX) { return Vector3DQ.BasisY; }
            return Vector3DQ.BasisZ;
        }

        public static TransformQ Translation(Quadruple x, Quadruple y, Quadruple z)
        {
            TransformQ t = new TransformQ();
            t.p00 = 1;
            t.p01 = 0;
            t.p02 = 0;
            t.p03 = x;

            t.p10 = 0;
            t.p11 = 1;
            t.p12 = 0;
            t.p13 = y;

            t.p20 = 0;
            t.p21 = 0;
            t.p22 = 1;
            t.p23 = z;

            t.p30 = 0;
            t.p31 = 0;
            t.p32 = 0;
            t.p33 = 1;

            t.n00 = 1;
            t.n01 = 0;
            t.n02 = 0;

            t.n10 = 0;
            t.n11 = 1;
            t.n12 = 0;

            t.n20 = 0;
            t.n21 = 0;
            t.n22 = 1;

            t.n20 = t.p20;
            t.n21 = t.p21;
            t.n22 = t.p22;

            return t;
        }
    }
}
