using BaseObjects.Math;
namespace BasicObjects.Math
{
    public struct λQ
    {
        public λQ(Quadruple λ1, Quadruple λ2, Quadruple λ3)
        {
            this.λ1 = λ1;
            this.λ2 = λ2;
            this.λ3 = λ3;
        }

        public Quadruple λ1 { get; }
        public Quadruple λ2 { get; }
        public Quadruple λ3 { get; }

        public override string ToString()
        {
            return $"λ: [{λ1}, {λ2}, {λ3}]";
        }

        public bool IsInUnitInterval()
        {
            return Quadruple.IsInInterval(0, λ1, 1) && Quadruple.IsInInterval(0, λ2, 1) && Quadruple.IsInInterval(0, λ3, 1);
        }

        public bool IsOnUnitInterval()
        {
            return Quadruple.IsOnInterval(0, λ1, 1) && Quadruple.IsOnInterval(0, λ2, 1) && Quadruple.IsOnInterval(0, λ3, 1);
        }

        public bool IsOnUnitInterval(Quadruple zone)
        {
            return Quadruple.IsOnInterval(0, λ1, 1, zone) && Quadruple.IsOnInterval(0, λ2, 1, zone) && Quadruple.IsOnInterval(0, λ3, 1, zone);
        }
    }
}
