using Collections.WireFrameMesh.Interfaces;
using Operations.Groupings.Basics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Operations.ParallelSurfaces.Basics
{
    public class FaceSetQ
    {
        private static int _id = 0;
        private static object lockObject = new object();
        public FaceSetQ(GroupingCollectionQ face) 
        { 
            Face = face;
            lock (lockObject)
            {
                Id = _id++;
            }
        }
        public int Id { get; }
        public GroupingCollectionQ Face { get; }

        public IWireFrameMeshQ FacePlate { get; set; }
    }
}
