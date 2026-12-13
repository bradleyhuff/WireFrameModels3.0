using DoubleDouble;
using System.Diagnostics.CodeAnalysis;

namespace BaseObjects.Math
{
    public struct Quadruple
    {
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

        public static Quadruple Sqrt(Quadruple a)
        {
            return new Quadruple(ddouble.Sqrt(a._value));
        }

        public static Quadruple operator ^(Quadruple a, Quadruple b)
        {
            return new Quadruple(ddouble.Pow(a._value, b._value));
        }

        public static Quadruple Pow(Quadruple a, Quadruple b)
        {
            return new Quadruple(ddouble.Pow(a._value, b._value));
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
}
