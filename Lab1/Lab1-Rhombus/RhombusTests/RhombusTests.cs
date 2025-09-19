using Microsoft.VisualStudio.TestTools.UnitTesting;
using OopLabs.Lab1;

namespace OopLabs.Lab1.Tests
{
    [TestClass]
    public class RhombusTests
    {
        private Rhombus MakeDemo()
            => new Rhombus(
                new Point2D(0, 0),
                new Point2D(2, 2),
                new Point2D(4, 0),
                new Point2D(2, -2)
            );

        [TestMethod]
        public void Perimeter_IsCorrect()
        {
            var r = MakeDemo();
            double expected = 4.0 * System.Math.Sqrt(8.0); // 4 * sqrt( (2-0)^2 + (2-0)^2 )
            Assert.AreEqual(expected, r.GetPerimeter(), 1e-6);
        }

        [TestMethod]
        public void Area_IsCorrect()
        {
            var r = MakeDemo();
            Assert.AreEqual(8.0, r.GetArea(), 1e-9);
        }

        [TestMethod]
        public void ContainsPoint_Inside_ReturnsTrue()
        {
            var r = MakeDemo();
            var p = new Point2D(2, 0);
            Assert.IsTrue(r.ContainsPoint(p));
        }

        [TestMethod]
        public void IsPointOnBoundary_Vertex_ReturnsTrue()
        {
            var r = MakeDemo();
            var p = new Point2D(0, 0); // вершина
            Assert.IsTrue(r.IsPointOnBoundary(p));
        }

        [TestMethod]
        public void ContainsPoint_Outside_ReturnsFalse()
        {
            var r = MakeDemo();
            var p = new Point2D(10, 10);
            Assert.IsFalse(r.ContainsPoint(p));
        }

        [TestMethod]
        public void InvalidPoints_IsValid_ReturnsFalse()
        {
            var r = new Rhombus(
                new Point2D(0, 0),
                new Point2D(3, 0),
                new Point2D(3, 1),
                new Point2D(0, 1)
            );
            Assert.IsFalse(r.IsValid());
        }
    }
}
