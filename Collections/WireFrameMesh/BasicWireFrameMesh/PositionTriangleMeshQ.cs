using Collections.WireFrameMesh.Basics;
using BasicObjects.GeometricObjects;

namespace Collections.WireFrameMesh.BasicWireFrameMesh
{
    public abstract class PositionTriangleMeshQ
    {
        private int _rowIndex = 0;
        private List<PositionNormalQ> _rowA = new List<PositionNormalQ>();
        private List<PositionNormalQ> _rowB = new List<PositionNormalQ>();

        protected class DisabledPositionsQ
        {
            List<PositionQ> _list;

            public DisabledPositionsQ(List<PositionQ> list)
            {
                _list = list;
            }

            public List<PositionQ> Get(ref bool wasChanged)
            {
                if (wasChanged) { _list = _list.Where(e => !e.Disabled).ToList(); wasChanged = false; }
                return _list;
            }
        }

        protected class DisabledPositionTrianglesQ
        {
            List<PositionTriangleQ> _list;

            public DisabledPositionTrianglesQ(List<PositionTriangleQ> list)
            {
                _list = list;
            }

            public List<PositionTriangleQ> Get(ref bool wasChanged)
            {
                if (wasChanged) { _list = _list.Where(e => !e.Disabled).ToList(); wasChanged = false; }
                return _list;
            }
        }

        protected void AddPoint(PositionNormalQ element)
        {
            List<PositionNormalQ> row;
            if (_rowIndex == 0)
            {
                row = _rowA;
            }
            else
            {
                row = _rowB;
            }

            row.Add(element);
        }

        public IEnumerable<PositionTriangleQ> EndRow()
        {
            PositionTriangleQ[] output = Array.Empty<PositionTriangleQ>();
            if (_rowIndex > 0)
            {
                output = BuildRow(_rowA, _rowB).ToArray();
                _rowA = _rowB;
                _rowB = new List<PositionNormalQ>();
            }
            _rowIndex++;
            return output;
        }

        public virtual IEnumerable<PositionTriangleQ> EndGrid()
        {
            var output = EndRow();
            _rowIndex = 0;
            _rowA = new List<PositionNormalQ>();
            _rowB = new List<PositionNormalQ>();
            return output;
        }

        private IEnumerable<PositionTriangleQ> BuildRow(IEnumerable<PositionNormalQ> rowA, IEnumerable<PositionNormalQ> rowB)
        {
            if (!rowA.Any() || !rowB.Any()) { return Enumerable.Empty<PositionTriangleQ>(); }

            return BuildRow(rowA.ToArray(), rowB.ToArray());
        }

        private static IEnumerable<PositionTriangleQ> BuildRow(PositionNormalQ[] rowA, PositionNormalQ[] rowB)
        {
            if (rowB.Length > rowA.Length) { foreach (var t in BuildRow(rowB, rowA)) { yield return t; }; }

            int iA = 0;
            int iB = 0;

            do
            {
                int fork = (int)Math.Round(((iA + 1) * rowA.Length)/(double)rowB.Length) - (int)Math.Round(iA * rowA.Length / (double)rowB.Length);
                foreach (var t in ForkB(fork, rowA, rowB, ref iA, ref iB)) { yield return t; };
                foreach (var t in Split(rowA, rowB, ref iA, ref iB)){ yield return t; };

            } while (iA < rowA.Length - 1 && iB < rowB.Length - 1);
        }

        private static IEnumerable<PositionTriangleQ> Split(PositionNormalQ[] rowA, PositionNormalQ[] rowB, ref int iA, ref int iB)
        {
            int iAplus = (iA + 1) % rowA.Length;
            int iBplus = (iB + 1) % rowB.Length;
            var output = new PositionTriangleQ[2];
            output[0] =  new PositionTriangleQ(rowA[iA], rowB[iB], rowB[iBplus]);
            output[1] = new PositionTriangleQ(rowA[iA], rowA[iAplus], rowB[iBplus]);
            iA = iAplus;
            iB = iBplus;
            return output;
        }

        private static IEnumerable<PositionTriangleQ> ForkB(int forkB, PositionNormalQ[] rowA, PositionNormalQ[] rowB, ref int iA, ref int iB)
        {
            var output = new PositionTriangleQ[forkB - 1];
            for (int i = 0; i < forkB - 1; i++)
            {
                int iAplus = (iA + 1) % rowA.Length;
                output[i] = new PositionTriangleQ(rowA[iA], rowA[iAplus], rowB[iB]);
                iA = iAplus;
            }
            return output;
        }
    }
}
