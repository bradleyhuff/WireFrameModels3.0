using BaseObjects.Math;
using BaseObjects.Transformations;
using BasicObjects.GeometricObjects;
using Collections.WireFrameMesh.BasicWireFrameMesh;
using Collections.WireFrameMesh.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FundamentalMeshes
{
    public static class SphereQ
    {
        public static IWireFrameMeshQ Create(double radius, int octantSubDivisions)
        {            
            var octant = OctantMesh(radius, octantSubDivisions);

            var octantClones = octant.Clones(3).ToArray();
            for(int i = 0; i < 3; i++)
            {
                octantClones[i].Apply(TransformQ.Rotation(Vector3DQ.BasisZ, (i + 1) * Quadruple.π / 2));
            }

            var hemisphere = WireFrameMeshQ.Create();
            hemisphere.AddGrid(octant);
            hemisphere.AddGrids(octantClones);
 
            var hemisphere2 = hemisphere.Clone();
            hemisphere2.Apply(TransformQ.Rotation(Vector3DQ.BasisX, Quadruple.π));

            var sphere = WireFrameMeshQ.Create();
            sphere.AddGrid(hemisphere);
            sphere.AddGrid(hemisphere2);

            return sphere;
        }

        private static IWireFrameMeshQ OctantMesh(double radius, int subdivisions)
        {
            int cubeSubdivisions = subdivisions / 2;

            IWireFrameMeshQ octantMesh = WireFrameMeshQ.Create();

            //Z triad
            for (int x = 0; x <= cubeSubdivisions; x++)
            {
                for (int y = 0; y <= cubeSubdivisions; y++)
                {
                    Vector3DQ sphericalVector = SphericalVector((Quadruple)x / cubeSubdivisions, (Quadruple)y / cubeSubdivisions, 0);
                    Quadruple ux = sphericalVector.X;
                    Quadruple uy = sphericalVector.Y;
                    Quadruple uz = sphericalVector.Z;
                    octantMesh.AddPoint(new Point3DQ(radius * ux, radius * uy, radius * uz), new Vector3DQ(ux, uy, uz));
                }
                octantMesh.EndRow();
            }
            octantMesh.EndGrid();

            //Y triad
            for (int x = 0; x <= cubeSubdivisions; x++)
            {
                for (int z = 0; z <= cubeSubdivisions; z++)
                {
                    Vector3DQ sphericalVector = SphericalVector((Quadruple)x / cubeSubdivisions, 0, (Quadruple)z / cubeSubdivisions);
                    Quadruple ux = sphericalVector.X;
                    Quadruple uy = sphericalVector.Y;
                    Quadruple uz = sphericalVector.Z;
                    octantMesh.AddPoint(new Point3DQ(radius * ux, radius * uy, radius * uz), new Vector3DQ(ux, uy, uz));
                }
                octantMesh.EndRow();
            }
            octantMesh.EndGrid();

            //X triad
            for (int y = 0; y <= cubeSubdivisions; y++)
            {
                for (int z = 0; z <= cubeSubdivisions; z++)
                {
                    Vector3DQ sphericalVector = SphericalVector(0, (Quadruple)y / cubeSubdivisions, (Quadruple)z / cubeSubdivisions);
                    Quadruple ux = sphericalVector.X;
                    Quadruple uy = sphericalVector.Y;
                    Quadruple uz = sphericalVector.Z;
                    octantMesh.AddPoint(new Point3DQ(radius * ux, radius * uy, radius * uz), new Vector3DQ(ux, uy, uz));
                }
                octantMesh.EndRow();
            }
            octantMesh.EndGrid();

            return octantMesh;
        }

        //Alphas must be between 0 and 1 and at least one alpha must be zero
        private static Vector3DQ SphericalVector(Quadruple alphaX, Quadruple alphaY, Quadruple alphaZ)
        {
            return (TangentConversion(1 - alphaX) * Vector3DQ.BasisX + TangentConversion(1 - alphaY) * Vector3DQ.BasisY + TangentConversion(1 - alphaZ) * Vector3DQ.BasisZ).Direction;
        }

        private static Quadruple TangentConversion(Quadruple alpha)
        {
            Quadruple theta = alpha * Quadruple.π / 4;
            return Quadruple.Tan(theta);
        }
    }
}
