using BaseObjects;
using Collections.Threading;
using Collections.WireFrameMesh.Interfaces;
using Operations.Basics;
using Operations.Diagnostics.Intermesh;
using Operations.Intermesh.Basics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Operations.Intermesh.Classes
{
    internal class SurfaceResolveQ
    {
        internal static void Action(IWireFrameMeshQ mesh)
        {
            var start = DateTime.Now;
            mesh.ShowSurfaceBoundary();

            if (!Mode.ThreadedRun) ConsoleLog.WriteLine($"Surface Resolve. Elapsed time {(DateTime.Now - start).TotalSeconds} seconds.");
        }
    }
}
