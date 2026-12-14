using BaseObjects.Math;
using BaseObjects.Transformations.Interfaces;
using BasicObjects.GeometricObjects;


namespace BaseObjects.Transformations
{
    public static class TransformExtensionsQ
    {
        public static T Translate<T>(this IShape3DQ<T> shape, Vector3DQ vector)
        {
            return Translate(shape, vector.X, vector.Y, vector.Z);
        }
        public static T Translate<T>(this IShape3DQ<T> shape, Quadruple x, Quadruple y, Quadruple z)
        {
            if (shape is null) { return default; }
            var t = TransformQ.Translation(x, y, z);
            return shape.Constructor(shape.CardinalPoints.Select(t.Apply).ToArray(), shape.CardinalVectors.Select(t.Apply).ToArray());
        }

        public static T Rotate<T>(this IShape3DQ<T> shape, Vector3DQ vector, Quadruple angle)
        {
            return Rotate(shape, vector.X, vector.Y, vector.Z, angle);
        }
        public static T Rotate<T>(this IShape3DQ<T> shape, Quadruple x, Quadruple y, Quadruple z, Quadruple angle)
        {
            if (shape is null) { return default; }
            var t = Transformations.TransformQ.Rotation(x, y, z, angle);
            return shape.Constructor(shape.CardinalPoints.Select(t.Apply).ToArray(), shape.CardinalVectors.Select(t.Apply).ToArray());
        }

        public static T Scale<T>(this IShape3DQ<T> shape, Quadruple s)
        {
            return Scale(shape, s, s, s);
        }

        public static T Scale<T>(this IShape3DQ<T> shape, Quadruple x, Quadruple y, Quadruple z)
        {
            if (shape is null) { return default; }
            var t = Transformations.TransformQ.Scale(x, y, z);
            return shape.Constructor(shape.CardinalPoints.Select(t.Apply).ToArray(), shape.CardinalVectors.Select(t.Apply).ToArray());
        }

        public static T Reflect<T>(this IShape3DQ<T> shape, Vector3DQ planeNormal)
        {
            return Reflect(shape, planeNormal.X, planeNormal.Y, planeNormal.Z);
        }
        public static T Reflect<T>(this IShape3DQ<T> shape, Quadruple x, Quadruple y, Quadruple z)
        {
            if (shape is null) { return default; }
            var t = Transformations.TransformQ.Reflection(x, y, z);
            return shape.Constructor(shape.CardinalPoints.Select(t.Apply).ToArray(), shape.CardinalVectors.Select(t.Apply).ToArray());
        }
        public static T ShearXY<T>(this IShape3DQ<T> shape, Quadruple x, Quadruple y)
        {
            if (shape is null) { return default; }
            var t = Transformations.TransformQ.ShearXY(x, y);
            return shape.Constructor(shape.CardinalPoints.Select(t.Apply).ToArray(), shape.CardinalVectors.Select(t.Apply).ToArray());
        }
        public static T ShearYZ<T>(this IShape3DQ<T> shape, Quadruple y, Quadruple z)
        {
            if (shape is null) { return default; }
            var t = Transformations.TransformQ.ShearYZ(y, z);
            return shape.Constructor(shape.CardinalPoints.Select(t.Apply).ToArray(), shape.CardinalVectors.Select(t.Apply).ToArray());
        }
        public static T ShearXZ<T>(this IShape3DQ<T> shape, Quadruple x, Quadruple z)
        {
            if (shape is null) { return default; }
            var t = Transformations.TransformQ.ShearXZ(x, z);
            return shape.Constructor(shape.CardinalPoints.Select(t.Apply).ToArray(), shape.CardinalVectors.Select(t.Apply).ToArray());
        }
        public static T Transform<T>(this IShape3DQ<T> shape, ITransformQ transformation)
        {
            if (shape is null) { return default; }
            return shape.Constructor(shape.CardinalPoints.Select(transformation.Apply).ToArray(), shape.CardinalVectors.Select(transformation.Apply).ToArray());
        }

        public static T TranslateToPointAndScale<T>(this IShape3DQ<T> shape, Point3DQ point, Quadruple scale)
        {
            if (shape is null) { return default; }
            var t = Transformations.TransformQ.TranslateToPointAndScale(point, scale);
            return shape.Constructor(shape.CardinalPoints.Select(t.Apply).ToArray(), shape.CardinalVectors.Select(t.Apply).ToArray());
        }

        public static IEnumerable<T> TranslateToPointAndScale<T>(this IEnumerable<IShape3DQ<T>> shapes, Point3DQ point, Quadruple scale)
        {
            foreach (var element in shapes)
            {
                yield return element.TranslateToPointAndScale(point, scale);
            }
        }

        public static T DirectionalScaling<T>(this IShape3DQ<T> shape, Point3DQ center, Vector3DQ scaleDirection, Quadruple scale)
        {
            if (shape is null) { return default; }
            var t = Transformations.TransformQ.DirectionalScaling(center, scaleDirection, scale);
            return shape.Constructor(shape.CardinalPoints.Select(t.Apply).ToArray(), shape.CardinalVectors.Select(t.Apply).ToArray());
        }

        public static IEnumerable<T> DirectionalScaling<T>(this IEnumerable<IShape3DQ<T>> shapes, Point3DQ center, Vector3DQ scaleDirection, Quadruple scale)
        {
            foreach (var element in shapes)
            {
                yield return element.DirectionalScaling(center, scaleDirection, scale);
            }
        }
    }
}
