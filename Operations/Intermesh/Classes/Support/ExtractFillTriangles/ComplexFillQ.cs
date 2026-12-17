using BasicObjects.GeometricObjects;
using BasicObjects.MathExtensions;
using Collections.WireFrameMesh.Basics;
using FileExportImport;
using Operations.Cover;
using Operations.Diagnostics;
using Operations.Intermesh.Basics;
using Operations.PlanarFilling.Basics;
using Operations.PlanarFilling.Filling;
using Operations.SurfaceSegmentChaining.Basics;
using Operations.SurfaceSegmentChaining.Chaining;
using Operations.SurfaceSegmentChaining.Collections;
using System;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace Operations.Intermesh.Classes.Support.ExtractFillTriangles
{
    internal class ComplexFillQ
    {
        public void GetFillings(IEnumerable<IntermeshTriangleQ> intermeshTriangles)
        {
            GetFillChains(intermeshTriangles);
            GetFillTriangles(intermeshTriangles);
        }

        private void GetFillChains(IEnumerable<IntermeshTriangleQ> intermeshTriangles)
        {
            foreach (var triangle in intermeshTriangles)
            {
                var surfaceSets = triangle.CreateSurfaceSegmentSets().ToArray();
                //if (!surfaceSets.Any()) { BaseObjects.Console.WriteLine($"Triangle: {triangle.Id} No surface sets.", ConsoleColor.Red); }

                foreach (var surfaceSet in surfaceSets)
                {
                    var collection = new SurfaceSegmentCollectionsQ<PlanarFillingGroupQ, IntermeshPointQ>(surfaceSet);
                    try
                    {
                        triangle.FillChains.Add(SurfaceSegmentChainingQ<PlanarFillingGroupQ, IntermeshPointQ>.Create(collection));
                    }
                    catch (Exception e)
                    {
                        BaseObjects.Console.WriteLine($"Triangle: {triangle.Id} {e.Message}", ConsoleColor.Red);
                        triangle.Show();
                    }
                }
            }
        }

        private void GetFillTriangles(IEnumerable<IntermeshTriangleQ> intermeshTriangles)
        {
            foreach (var triangle in intermeshTriangles)
            {
                foreach (var chain in triangle.FillChains)
                {
                    var fillings = new SurfaceTriangleContainerQ<IntermeshPointQ>[0];
                    try
                    {
                        var planarFilling = new PlanarFillingQ<PlanarFillingGroupQ, IntermeshPointQ>(chain, triangle.Id);
                        fillings = planarFilling.GetFillTriangles().ToArray();
                    }
                    catch (Exception e)
                    {
                        BaseObjects.Console.WriteLine($"Triangle: {triangle.Id} {e.Message}", ConsoleColor.Yellow);
                        triangle.Show();
                        return;
                    }

                    //if (!fillings.Any()) { BaseObjects.Console.WriteLine($"Triangle: {triangle.Id} No fillings", ConsoleColor.Yellow); }

                    foreach (var filling in fillings)
                    {
                        var fillTriangle = new FillTriangleQ(triangle,
                            filling.A.Reference,
                            filling.B.Reference,
                            filling.C.Reference);
                        triangle.Fillings.Add(fillTriangle);
                    }
                }
            }
        }

        private void ShowSlotInfo(IntermeshTriangleQ triangle, SurfaceSegmentSets<PlanarFillingGroupQ, IntermeshPointQ> surfaceSet)
        {
            var slotTable = new Combination2Dictionary<int>();
            foreach (var slot in triangle.EdgeSlots)
            {
                foreach (var segment in slot.Segments)
                {
                    slotTable[segment.Key] = slot.Id;
                }
            }

            BaseObjects.Console.WriteLine();
            BaseObjects.Console.WriteLine($"Perimeters {string.Join(", ", surfaceSet.PerimeterSegments.Select(s => $"{slotTable[new Combination2(s.A.Reference.Id, s.B.Reference.Id)]}: [{s.A.Reference.Id}, {s.B.Reference.Id}]"))}");
            BaseObjects.Console.WriteLine($"Dividings {string.Join(", ", surfaceSet.IntersectionSegments.Select(s => $"{slotTable[new Combination2(s.A.Reference.Id, s.B.Reference.Id)]}: [{s.A.Reference.Id}, {s.B.Reference.Id}]"))}");
            var pointCount = surfaceSet.PerimeterSegments.SelectMany(ss => ss.Points).GroupBy(g => g.Reference.Id);
            BaseObjects.Console.WriteLine($"Boundary points [{string.Join(",", pointCount.Where(g => g.Count() > 2).Select(g => g.Key))}]");
            //var center = triangle.Segments.SelectMany(s => s.Points).FirstOrDefault(p => p.Id == 1752);
            //var center = triangle.Triangle.Center;
            //triangle.Dump(center, 1e0);
            //WavefrontFile.Export([triangle.Triangle], $"Wavefront/Trim/ErrorTriangle-{triangle.Id}");
        }
    }
}
