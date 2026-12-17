using BaseObjects;
using Collections.WireFrameMesh.Basics;
using Collections.WireFrameMesh.Interfaces;
using Operations.Basics;
using Operations.Intermesh.Basics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Operations.Intermesh.Classes
{
    internal class UpdateResultsGridQ
    {
        internal static IEnumerable<PositionTriangleQ> Action(IWireFrameMeshQ mesh, IEnumerable<IntermeshTriangleQ> processTriangles)
        {
            var start = DateTime.Now;

            var processPositionTriangles = processTriangles.Select(p => p.PositionTriangle).ToArray();
            var removalCount = mesh.RemoveAllTriangles(processPositionTriangles);
            var fillings = processTriangles.SelectMany(t => t.Fillings).Where(f => !f.IsDisabled).ToArray();
            var addedTriangles = fillings.Select(f => f.AddWireFrameTriangle(mesh)).ToArray();
            if (!Mode.ThreadedRun) ConsoleLog.WriteLine($"Update result grid: Triangle removals:  Fills:  Elapsed time {(DateTime.Now - start).TotalSeconds} seconds.");
            return addedTriangles;
        }
    }
}
