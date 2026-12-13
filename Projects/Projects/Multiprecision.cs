using MultiPrecision;
using System;
using System.Collections.Generic;
using System.Text;
using WireFrameModels3._0;
using BaseObjects.Math;

namespace Projects.Projects
{
    internal class Multiprecision : ProjectBase
    {
        protected override void RunProject()
        {
            Quadruple a = 1;
            Quadruple b = 7;

            var c = a / b;
            var d = Quadruple.Sqrt(c);
            var e = Quadruple.e;
            var f = d ^ e;

            Console.WriteLine(c);
            Console.WriteLine(d);
            Console.WriteLine(e);
            Console.WriteLine(Quadruple.Ln(e));
            Console.WriteLine(Quadruple.π);

            int loops = 1000000;
            var start = DateTime.Now;
            double test1 = 2;
            double sum1 = 0;
            for (int i = 0; i < loops; i++)
            {
                sum1 += double.Sqrt(test1);
            }
            var end = DateTime.Now;
            var doublePrecisionTime = end - start;
            Console.WriteLine($"Double precision sum: {sum1}");
            Console.WriteLine($"Double precision time: {doublePrecisionTime.TotalSeconds} Operations/sec: {(loops / doublePrecisionTime.TotalSeconds).ToString("F0")}");

            start = DateTime.Now;
            Quadruple test2 = 2;
            Quadruple sum2 = 0;
            for (int i = 0; i < loops; i++)
            {
                sum2 += Quadruple.Sqrt(test2);
            }
            end = DateTime.Now;
            var quadruplePrecisionTime = end - start;
            Console.WriteLine($"Quadruple precision sum: {sum2}");
            Console.WriteLine($"Quadruple precision time: {quadruplePrecisionTime.TotalSeconds} Operations/sec: {(loops / quadruplePrecisionTime.TotalSeconds).ToString("F0")}");

            Console.WriteLine($"Quadruple time factor: {(quadruplePrecisionTime.TotalMilliseconds / doublePrecisionTime.TotalMilliseconds).ToString("F0")}");
        }
    }
}
