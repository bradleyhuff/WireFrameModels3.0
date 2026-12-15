using BasicObjects.GeometricObjects;
using BasicObjects.MathExtensions;
using Collections.Buckets.Interfaces;
using Collections.WireFrameMesh.Basics;
using Collections.WireFrameMesh.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Operations.Intermesh.Basics
{
    public class FillTriangleQ : IBoxQ
    {
        private static int _id = 0;
        private static object lockObject = new object();

        internal FillTriangleQ(IntermeshTriangleQ triangle, IntermeshPointQ pointA, IntermeshPointQ pointB, IntermeshPointQ pointC) :
            this(triangle, pointA, triangle.NormalFromProjectedPoint(pointA.Point),
            pointB, triangle.NormalFromProjectedPoint(pointB.Point),
            pointC, triangle.NormalFromProjectedPoint(pointC.Point))
        { Key = new Combination3(pointA.Id, pointB.Id, pointC.Id); }

        private FillTriangleQ(IntermeshTriangleQ triangle, IntermeshPointQ pointA, Vector3DQ normalA, IntermeshPointQ pointB, Vector3DQ normalB, IntermeshPointQ pointC, Vector3DQ normalC)
        {
            lock (lockObject)
            {
                Id = _id++;
            }

            PointA = pointA;
            PointB = pointB;
            PointC = pointC;
            NormalA = normalA;
            NormalB = normalB;
            NormalC = normalC;
            _positionTriangle = triangle.PositionTriangle;
            _intermeshTriangle = triangle;
        }

        public Combination3 Key { get; }
        public Combination LoopKey { get; set; }
        public IntermeshPoint[] Loop { get; set; }

        public int Id { get; }

        private Triangle3DQ _triangle = null;
        private PositionTriangleQ _positionTriangle;
        private IntermeshTriangleQ _intermeshTriangle;

        public Rectangle3DQ Box
        {
            get
            {
                return Triangle.Box;
            }
        }
        public IntermeshTriangleQ Parent
        {
            get { return _intermeshTriangle; }
        }

        public IntermeshPointQ PointA { get; }
        public Vector3DQ NormalA { get; }
        public IntermeshPointQ PointB { get; }
        public Vector3DQ NormalB { get; }
        public IntermeshPointQ PointC { get; }
        public Vector3DQ NormalC { get; }

        public bool IsDisabled { get; set; }
        public Triangle3DQ Triangle
        {
            get
            {
                if (_triangle is null)
                {
                    _triangle = new Triangle3DQ(PointA.Point, PointB.Point, PointC.Point);
                }
                return _triangle;
            }
        }

        public PositionTriangleQ AddWireFrameTriangle(IWireFrameMeshQ mesh)
        {
            var positionTriangle = mesh.AddTriangle(PointA.Point, NormalA, PointB.Point, NormalB, PointC.Point, NormalC, _positionTriangle.Trace, _positionTriangle.Tag);
            return positionTriangle;
        }
    }
}
