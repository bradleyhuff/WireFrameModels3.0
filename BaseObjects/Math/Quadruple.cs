using BasicObjects.GeometricObjects;
using DoubleDouble;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace BaseObjects.Math
{
    public struct Quadruple : IEquatable<Quadruple>, IComparable<Quadruple>
    {
        public const double ProximityError = 1.0e-24;
        public const double DifferenceError = 1.0e-27;
        public const double RadianDifferenceError = 1.0e-27;

        private ddouble _value;
        public Quadruple(string input)
        {
            _value = input;
        }

        public Quadruple(int input)
        {
            _value = input;
        }

        public Quadruple(long input)
        {
            _value = input;
        }

        public Quadruple(float input)
        {
            _value = input;
        }

        public Quadruple(double input)
        {
            _value = input;
        }

        public Quadruple(decimal input)
        {
            _value = input;
        }
        public Quadruple(ddouble input)
        {
            _value = input;
        }

        public float ToFloat()
        {
            return (float)_value;
        }

        public double ToDouble()
        {
            return (double)_value;
        }

        public decimal ToDecimal()
        {
            return (decimal)_value;
        }

        public override bool Equals([NotNullWhen(true)] object? obj)
        {
            return _value.Equals(obj);
        }

        public override int GetHashCode()
        {
            return _value.GetHashCode();
        }

        public override string ToString()
        {
            return _value.ToString();
        }

        public string ToString(string format)
        {
            return _value.ToString(format);
        }

        public bool Equals(Quadruple other)
        {
            return this == other;
        }

        public int CompareTo(Quadruple other)
        {
            if (this < other) return -1;
            if (this > other) return 1;
            return 0;
        }

        public static implicit operator Quadruple(string input)
        {
            return new Quadruple(input);
        }

        public static implicit operator Quadruple(int input)
        {
            return new Quadruple(input);
        }

        public static implicit operator Quadruple(float input)
        {
            return new Quadruple(input);
        }

        public static implicit operator Quadruple(long input)
        {
            return new Quadruple(input);
        }

        public static implicit operator Quadruple(double input)
        {
            return new Quadruple(input);
        }

        public static implicit operator Quadruple(decimal input)
        {
            return new Quadruple(input);
        }

        public static Quadruple Parse(string input)
        {
            return new Quadruple(ddouble.Parse(input));
        }

        public static Quadruple Min(params Quadruple[] list)
        {
            Quadruple minValue = Quadruple.MaxValue;
            foreach (Quadruple element in list)
            {
                minValue = Min(minValue, element);
            }
            return list.All(e => IsNaN(e)) ? NaN : minValue;
        }

        public static Quadruple Max(params Quadruple[] list)
        {
            Quadruple maxValue = Quadruple.MinValue;
            foreach (Quadruple element in list)
            {
                maxValue = Max(maxValue, element);
            }
            return list.All(e => IsNaN(e)) ? NaN : maxValue;
        }

        public static Quadruple operator -(Quadruple a) => new Quadruple(-a._value);

        public static Quadruple operator +(Quadruple a, Quadruple b)
        {
            return new Quadruple(a._value + b._value);
        }

        public static Quadruple operator -(Quadruple a, Quadruple b)
        {
            return new Quadruple(a._value - b._value);
        }

        public static Quadruple operator *(Quadruple a, Quadruple b)
        {
            return new Quadruple(a._value * b._value);
        }

        public static Quadruple operator /(Quadruple a, Quadruple b)
        {
            return new Quadruple(a._value / b._value);
        }

        public static bool operator >(Quadruple a, Quadruple b)
        {
            return a._value > b._value;
        }

        public static bool operator >=(Quadruple a, Quadruple b)
        {
            return a._value >= b._value;
        }

        public static bool operator <(Quadruple a, Quadruple b)
        {
            return a._value < b._value;
        }

        public static bool operator <=(Quadruple a, Quadruple b)
        {
            return a._value <= b._value;
        }

        public static bool operator ==(Quadruple a, Quadruple b)
        {
            return a._value == b._value;
        }

        public static bool operator !=(Quadruple a, Quadruple b)
        {
            return a._value != b._value;
        }

        public static Quadruple Abs(Quadruple a)
        {
            return new Quadruple(ddouble.Abs(a._value));
        }

        public static Quadruple Min(Quadruple a, Quadruple b)
        {
            return new Quadruple(ddouble.Min(a._value, b._value));
        }

        public static Quadruple Max(Quadruple a, Quadruple b)
        {
            return new Quadruple(ddouble.Max(a._value, b._value));
        }

        public static Quadruple Min(Quadruple a, Quadruple b, Quadruple c)
        {
            return new Quadruple(ddouble.Min(a._value, b._value, c._value));
        }

        public static Quadruple Max(Quadruple a, Quadruple b, Quadruple c)
        {
            return new Quadruple(ddouble.Max(a._value, b._value, c._value));
        }

        public static Quadruple Min(Quadruple a, Quadruple b, Quadruple c, Quadruple d)
        {
            return new Quadruple(ddouble.Min(a._value, b._value, c._value, d._value));
        }

        public static Quadruple Max(Quadruple a, Quadruple b, Quadruple c, Quadruple d)
        {
            return new Quadruple(ddouble.Max(a._value, b._value, c._value, d._value));
        }

        public static Quadruple Sqrt(Quadruple a)
        {
            return new Quadruple(ddouble.Sqrt(a._value));
        }

        public static Quadruple Square(Quadruple a)
        {
            return new Quadruple(a._value * a._value);
        }

        public static Quadruple Sign(Quadruple a)
        {
            return new Quadruple(ddouble.Sign(a._value));
        }

        public static Quadruple Floor(Quadruple a)
        {
            return new Quadruple(ddouble.Floor(a._value));
        }

        public static Quadruple Ceiling(Quadruple a)
        {
            return new Quadruple(ddouble.Ceiling(a._value));
        }

        public static Quadruple operator ^(Quadruple a, Quadruple b)
        {
            return new Quadruple(ddouble.Pow(a._value, b._value));
        }

        public static Quadruple Pow(Quadruple a, Quadruple b)
        {
            return new Quadruple(ddouble.Pow(a._value, b._value));
        }

        public static Quadruple NaN
        {
            get { return new Quadruple(ddouble.NaN); }
        }

        public static Quadruple MinValue
        {
            get { return new Quadruple(ddouble.MinValue); }
        }

        public static Quadruple MaxValue
        {
            get { return new Quadruple(ddouble.MaxValue); }
        }

        public static bool IsEqual(Quadruple x, Quadruple y, double epsilon = DifferenceError)
        {
            if (x == y) { return true; }

            var absoluteDifference = Abs(x - y);
            return absoluteDifference < epsilon;
        }

        public static bool AreEqual(params Quadruple[] v)
        {
            for (int i = 1; i < v.Length; i++)
            {
                if (!IsEqual(v[0], v[i])) { return false; }
            }
            return true;
        }

        public static bool IsOnInterval(Quadruple a, Quadruple x, Quadruple b)
        {
            return a - DifferenceError < x && x < b + DifferenceError;
        }

        public static bool IsOnInterval(Quadruple a, Quadruple x, Quadruple b, Quadruple zone)
        {
            return a - zone < x && x < b + zone;
        }

        public static bool IsOutsideInterval(Quadruple a, Quadruple x, Quadruple b)
        {
            return a - DifferenceError > x || x > b + DifferenceError;
        }

        public static bool IsInInterval(Quadruple a, Quadruple x, Quadruple b)
        {
            return a + DifferenceError < x && x < b - DifferenceError;
        }

        public static bool IsBetween(Quadruple x, Quadruple min, Quadruple max)
        {
            return x >= min && x <= max;
        }

        public static Quadruple RoundToZero(Quadruple x)
        {
            if (Abs(x) < DifferenceError) { return new Quadruple(0); }
            return x;
        }

        public static bool IsValid(Quadruple value)
        {
            if (IsNaN(value)) { return false; }
            if (IsInfinity(value)) { return false; }
            return true;
        }

        public static bool IsNaN(Quadruple value)
        {
            return ddouble.IsNaN(value._value);
        }

        public static bool IsInfinity(Quadruple value)
        {
            return ddouble.IsInfinity(value._value);
        }

        public static Quadruple e
        {
            get { return new Quadruple(ddouble.E); }
        }

        public static Quadruple π
        {
            get { return new Quadruple(ddouble.Pi); }
        }

        public static Quadruple Sin(Quadruple a)
        {
            return new Quadruple(ddouble.Sin(a._value));
        }

        public static Quadruple Cos(Quadruple a)
        {
            return new Quadruple(ddouble.Cos(a._value));
        }

        public static Quadruple Tan(Quadruple a)
        {
            return new Quadruple(ddouble.Tan(a._value));
        }

        public static Quadruple Ln(Quadruple a)
        {
            return new Quadruple(ddouble.Log(a._value));
        }

        public static Quadruple Log10(Quadruple a)
        {
            return new Quadruple(ddouble.Log10(a._value));
        }

        public static Quadruple Asin(Quadruple a)
        {
            return new Quadruple(ddouble.Asin(a._value));
        }

        public static Quadruple Acos(Quadruple a)
        {
            return new Quadruple(ddouble.Acos(a._value));
        }

        public static Quadruple Atan(Quadruple a)
        {
            return new Quadruple(ddouble.Atan(a._value));
        }

        public static Quadruple Atan2(Quadruple a, Quadruple b)
        {
            return new Quadruple(ddouble.Atan2(a._value, b._value));
        }

        public static Quadruple Sinh(Quadruple a)
        {
            return new Quadruple(ddouble.Sinh(a._value));
        }

        public static Quadruple Cosh(Quadruple a)
        {
            return new Quadruple(ddouble.Cosh(a._value));
        }

        public static Quadruple Tanh(Quadruple a)
        {
            return new Quadruple(ddouble.Tanh(a._value));
        }

        public static Quadruple Asinh(Quadruple a)
        {
            return new Quadruple(ddouble.Asinh(a._value));
        }

        public static Quadruple Acosh(Quadruple a)
        {
            return new Quadruple(ddouble.Acosh(a._value));
        }

        public static Quadruple Atanh(Quadruple a)
        {
            return new Quadruple(ddouble.Atanh(a._value));
        }
    }

    public static class QuadrupleCollections{
        public static Quadruple Average(this IEnumerable<Quadruple> source)
        {
            List<Quadruple> list = source.ToList();

            Quadruple sum = list[0];

            for (int i = 1; i < list.Count; i++)
            {
                sum += list[i];
            }

            return sum / list.Count;
        }
    }
}
