using MultiPrecision;
using System;
using System.Collections.Generic;
using System.Text;
using WireFrameModels3._0;

namespace Projects.Projects
{
    internal class Multiprecision : ProjectBase
    {
        protected override void RunProject()
        {
            MultiPrecision<Pow2.N8> a = "1";
            MultiPrecision<Pow2.N8> b = "7";

            var c = a / b;
            var d = MultiPrecision < Pow2.N8 > .Sqrt(c);
            var e = MultiPrecision<Pow2.N8>.E;

            Console.WriteLine(c);
            Console.WriteLine(d);
            Console.WriteLine(e);
            Console.WriteLine(MultiPrecision<Pow2.N8>.Log(e));
            Console.WriteLine(MultiPrecision<Pow2.N8>.Pi);
        }
    }
}
