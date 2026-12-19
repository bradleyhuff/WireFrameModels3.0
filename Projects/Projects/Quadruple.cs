using BaseObjects;
using BaseObjects.Math;
using WireFrameModels3._0;
using Console = System.Console;

namespace Projects.Projects
{
    internal class Quadruple : ProjectBase
    {
        protected override void RunProject()
        {
            BaseObjects.Math.Quadruple a = 1;
            BaseObjects.Math.Quadruple b = 7;

            var templateP = $"0.{"0".Repeat(24)}";

            var c = a / b;
            var d = BaseObjects.Math.Quadruple.Sqrt(c);
            var e = BaseObjects.Math.Quadruple.e;
            var f = d ^ e;

            Console.WriteLine(c.ToString("E24"));
            Console.WriteLine(d);
            Console.WriteLine(e);
            Console.WriteLine(BaseObjects.Math.Quadruple.Ln(e));
            Console.WriteLine(BaseObjects.Math.Quadruple.π);
            Console.WriteLine(c);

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
            BaseObjects.Math.Quadruple test2 = 2;
            BaseObjects.Math.Quadruple sum2 = 0;
            for (int i = 0; i < loops; i++)
            {
                sum2 += BaseObjects.Math.Quadruple.Sqrt(test2);
            }
            end = DateTime.Now;
            var quadruplePrecisionTime = end - start;
            Console.WriteLine($"Quadruple precision sum: {sum2}");
            Console.WriteLine($"Quadruple precision time: {quadruplePrecisionTime.TotalSeconds} Operations/sec: {(loops / quadruplePrecisionTime.TotalSeconds).ToString("F0")}");

            Console.WriteLine($"Quadruple time factor: {(quadruplePrecisionTime.TotalMilliseconds / doublePrecisionTime.TotalMilliseconds).ToString("F0")}");
        }
    }
}
