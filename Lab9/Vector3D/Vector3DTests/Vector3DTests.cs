using NUnit.Framework;
using System;
using Vector3DLibrary;

namespace Vector3DTests
{
    /// <summary>
    /// Набор модульных тестов для класса <see cref="Vector3D"/>.
    /// </summary>
    [TestFixture]
    public class Vector3DTests
    {
        [Test]
        public void Constructor_ShouldInitializeCorrectly()
        {
            var v = new Vector3D(3, 4, 5);
            Assert.Multiple(() =>
            {
                Assert.That(v.X, Is.EqualTo(3));
                Assert.That(v.Y, Is.EqualTo(4));
                Assert.That(v.Z, Is.EqualTo(5));
            });
        }

        [Test]
        public void Length_ShouldReturnCorrectValue()
        {
            var v = new Vector3D(3, 4, 0);
            Assert.That(v.Length(), Is.EqualTo(5).Within(0.0001));
        }

        [Test]
        public void AdditionOperator_ShouldAddVectors()
        {
            var v1 = new Vector3D(1, 2, 3);
            var v2 = new Vector3D(4, 5, 6);
            var result = v1 + v2;
            Assert.That(result, Is.EqualTo(new Vector3D(5, 7, 9)));
        }

        [Test]
        public void SubtractionOperator_ShouldSubtractVectors()
        {
            var v1 = new Vector3D(5, 6, 7);
            var v2 = new Vector3D(1, 2, 3);
            var result = v1 - v2;
            Assert.That(result, Is.EqualTo(new Vector3D(4, 4, 4)));
        }

        [Test]
        public void MultiplyByScalar_ShouldScaleVector()
        {
            var v = new Vector3D(2, 3, 4);
            var result = v * 2;
            Assert.That(result, Is.EqualTo(new Vector3D(4, 6, 8)));
        }

        [Test]
        public void DivideByZero_ShouldThrowException()
        {
            var v = new Vector3D(1, 2, 3);
            Assert.Throws<VectorDivisionByZeroException>(() => _ = v / 0);
        }

        [Test]
        public void DotProduct_ShouldReturnCorrectResult()
        {
            var v1 = new Vector3D(1, 2, 3);
            var v2 = new Vector3D(4, 5, 6);
            double result = Vector3D.Dot(v1, v2);
            Assert.That(result, Is.EqualTo(32));
        }

        [Test]
        public void CrossProduct_ShouldReturnCorrectVector()
        {
            var v1 = new Vector3D(1, 0, 0);
            var v2 = new Vector3D(0, 1, 0);
            var result = Vector3D.Cross(v1, v2);
            Assert.That(result, Is.EqualTo(new Vector3D(0, 0, 1)));
        }

        [Test]
        public void Normalize_ZeroVector_ShouldThrowException()
        {
            var v = new Vector3D(0, 0, 0);
            Assert.Throws<ZeroVectorException>(() => v.Normalize());
        }

        [Test]
        public void CreateFromString_ShouldReturnCorrectVector()
        {
            var v = Vector3D.CreateFromString("1 2 3");
            Assert.That(v, Is.EqualTo(new Vector3D(1, 2, 3)));
        }

        [Test]
        public void CreateFromString_InvalidFormat_ShouldThrowVectorException()
        {
            Assert.Throws<NullVectorException>(() => Vector3D.CreateFromString("a b c"));
        }

        [Test]
        public void CreateFromString_WrongNumberOfValues_ShouldThrowVectorException()
        {
            Assert.Throws<NullVectorException>(() => Vector3D.CreateFromString("1 2"));
        }

        [Test]
        public void DotProduct_WithNullVector_ShouldThrowException()
        {
            Vector3D v = new Vector3D(1, 2, 3);
            Assert.Throws<NullVectorException>(() => Vector3D.Dot(v, null));
        }

        [Test]
        public void CrossProduct_WithNullVector_ShouldThrowException()
        {
            Vector3D v = new Vector3D(1, 0, 0);
            Assert.Throws<NullVectorException>(() => Vector3D.Cross(null, v));
        }

        [Test]
        public void EqualityOperators_ShouldCompareCorrectly()
        {
            var v1 = new Vector3D(1, 2, 3);
            var v2 = new Vector3D(1, 2, 3);
            var v3 = new Vector3D(1, 2, 4);

            Assert.Multiple(() =>
            {
                Assert.That(v1 == v2, Is.True);
                Assert.That(v1 != v3, Is.True);
            });
        }
    }
}
