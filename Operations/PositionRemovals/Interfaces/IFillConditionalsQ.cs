
using Collections.WireFrameMesh.Basics;

namespace Operations.PositionRemovals.Interfaces
{
    public interface IFillConditionalsQ
    {
        public bool AllowFill(PositionNormalQ a, PositionNormalQ b, PositionNormalQ c);
        public bool AllowFill(PositionQ a, PositionQ b, PositionQ c);
    }
}
