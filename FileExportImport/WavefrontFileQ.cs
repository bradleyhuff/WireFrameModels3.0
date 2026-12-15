using Collections.WireFrameMesh.Basics;
using Collections.WireFrameMesh.Interfaces;
using Console = BaseObjects.Console;
using BaseObjects;
using Collections.WireFrameMesh.BasicWireFrameMesh;
using BasicObjects.GeometricObjects;

namespace FileExportImport
{
    public static class WavefrontFileQ
    {
        public static void Export(IEnumerable<PositionTriangleQ> triangles, string fileName)
        {
            var grid = WireFrameMeshQ.Create();
            grid.AddRangeTriangles(triangles.Select(t => t.Triangle), "", 0);
            Export(grid, fileName);
        }

        public static void Export(IEnumerable<PositionEdgeQ> edges, string fileName)
        {
            var grid = WireFrameMeshQ.Create();
            grid.AddRangeTriangles(edges.Select(t => new Triangle3DQ(t.Segment.Start, t.Segment.Center, t.Segment.End)), "", 0);
            Export(grid, fileName);
        }

        public static void Export(IEnumerable<Triangle3DQ> triangles, string fileName)
        {
            var grid = WireFrameMeshQ.Create();
            grid.AddRangeTriangles(triangles, "", 0);
            Export(grid, fileName);
        }

        public static void Export(IEnumerable<LineSegment3DQ> segments, string fileName)
        {
            var grid = WireFrameMeshQ.Create();
            grid.AddRangeTriangles(segments.Where(s => s is not null).Select(s => new Triangle3DQ(s.Start, s.Center, s.End)), "", 0);
            Export(grid, fileName);
        }
        public static void Export(IEnumerable<IWireFrameMeshQ> meshes, string fileName)
        {
            int count = 0;
            foreach (var mesh in meshes)
            {
                Export(mesh, $"{fileName}-{count++}");
            }
        }
        public static void Export(IWireFrameMeshQ mesh, string fileName)
        {
            DateTime start = DateTime.Now;
            fileName = $"{fileName}.obj";
            Directory.CreateDirectory(Path.GetDirectoryName(fileName));
            FileWrite(mesh, fileName);
            DateTime end = DateTime.Now;
            FileInfo info = new FileInfo(fileName);
            Console.WriteLine();
            Console.WriteLine($"Exported .OBJ Wavefront File: {fileName}", ConsoleColor.Cyan, ConsoleColor.DarkBlue);
            Console.WriteLine($"Positions: {(mesh?.Positions?.Count ?? 0).ToString("#,##0")} PositionNormals: {(mesh?.Positions?.Sum(p => p.PositionNormals.Count) ?? 0).ToString("#,##0")} Triangles: {(mesh?.Triangles?.Count ?? 0).ToString("#,##0")}", ConsoleColor.Cyan, ConsoleColor.DarkBlue);
            Console.WriteLine($"Elapsed time: {(end - start).TotalMilliseconds.ToString("#,##0")} milliseconds. File size: {info.DisplayFileSize()}", ConsoleColor.Cyan, ConsoleColor.DarkBlue);           
        }

        public static void ErrorExport(IWireFrameMeshQ mesh, string fileName)
        {
            DateTime start = DateTime.Now;
            fileName = $"{fileName}.obj";
            Directory.CreateDirectory(Path.GetDirectoryName(fileName));
            FileWrite(mesh, fileName);
            DateTime end = DateTime.Now;
            FileInfo info = new FileInfo(fileName);
            Console.WriteLine($"Exported .OBJ Wavefront File: {fileName}", ConsoleColor.Magenta, ConsoleColor.DarkRed);
            Console.WriteLine($"Positions: {(mesh?.Positions?.Count ?? 0).ToString("#,##0")} PositionNormals: {(mesh?.Positions?.Sum(p => p.PositionNormals.Count) ?? 0).ToString("#,##0")} Triangles: {(mesh?.Triangles?.Count ?? 0).ToString("#,##0")}", ConsoleColor.Magenta, ConsoleColor.DarkRed);
            Console.WriteLine($"Elapsed time: {(end - start).TotalMilliseconds.ToString("#,##0")} milliseconds. File size: {info.DisplayFileSize()}", ConsoleColor.Magenta, ConsoleColor.DarkRed);
            Console.WriteLine();
        }

        private static void FileWrite(IWireFrameMeshQ mesh, string fileName)
        {
            var templateP = $"0.{"0".Repeat(9)}";
            var templateN = $"0.{"0".Repeat(6)}";

            using (StreamWriter file = new StreamWriter(fileName))
            {
                Dictionary<PositionNormalQ, int> indexTable = new Dictionary<PositionNormalQ, int>();
                List<PositionNormalQ> positionNormals = new List<PositionNormalQ>();
                int index = 0;
                foreach (var position in mesh?.Positions ?? Enumerable.Empty<PositionQ>())
                {
                    foreach (var positionNormal in position.PositionNormals)
                    {
                        indexTable[positionNormal] = ++index;
                        positionNormals.Add(positionNormal);
                    }
                }

                foreach (var positionNormal in positionNormals)
                {
                    file.WriteLine($"v {positionNormal.Position.X.ToDouble().ToString(templateP)} {positionNormal.Position.Y.ToDouble().ToString(templateP)} {positionNormal.Position.Z.ToDouble().ToString(templateP)}");
                }
                foreach (var positionNormal in positionNormals)
                {
                    file.WriteLine($"vn {positionNormal.Normal.X.ToDouble().ToString(templateN)} {positionNormal.Normal.Y.ToDouble().ToString(templateN)} {positionNormal.Normal.Z.ToDouble().ToString(templateN)}");
                }
                foreach (var triangle in mesh?.Triangles ?? Enumerable.Empty<PositionTriangleQ>())
                {
                    int indexA = indexTable[triangle.A];
                    int indexB = indexTable[triangle.B];
                    int indexC = indexTable[triangle.C];
                    file.WriteLine($"f {indexA}//{indexA} {indexB}//{indexB} {indexC}//{indexC}");
                }
            }
        }
    }
}
