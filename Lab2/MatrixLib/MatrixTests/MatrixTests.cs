using Microsoft.VisualStudio.TestTools.UnitTesting;
using OopLabs.Lab2;
using System;

namespace MatrixTests
{
    [TestClass]
    public sealed class MatrixTests
    {
        /// <summary>
        /// Проверяет, что конструктор создаёт матрицу с нужным числом строк и столбцов.
        /// </summary>
        [TestMethod]
        public void Constructor_CreatesCorrectSizeMatrix()
        {
            var m = new Matrix(2, 3);
            Assert.AreEqual(2, m.Rows);
            Assert.AreEqual(3, m.Cols);
        }

        /// <summary>
        /// Проверяет, что индексатор корректно записывает и возвращает значения элементов.
        /// </summary>
        [TestMethod]
        public void Indexer_SetsAndGetsValues()
        {
            var m = new Matrix(2, 2);
            m[0, 0] = 5.5;
            Assert.AreEqual(5.5, m[0, 0]);
        }

        /// <summary>
        /// Проверяет корректность умножения матрицы 2x2 на матрицу 2x2.
        /// </summary>
        [TestMethod]
        public void Multiply_2x2Matrices_ShouldReturnCorrectResult()
        {
            var a = new Matrix(2, 2);
            a[0, 0] = 1; a[0, 1] = 2;
            a[1, 0] = 3; a[1, 1] = 4;

            var b = new Matrix(2, 2);
            b[0, 0] = 2; b[0, 1] = 0;
            b[1, 0] = 1; b[1, 1] = 2;

            var result = a * b;

            Assert.AreEqual(4, result[0, 0]);
            Assert.AreEqual(4, result[0, 1]);
            Assert.AreEqual(10, result[1, 0]);
            Assert.AreEqual(8, result[1, 1]);
        }

        /// <summary>
        /// Проверяет корректность умножения матрицы 2x3 на матрицу 3x2.
        /// </summary>
        [TestMethod]
        public void Multiply_2x3And3x2_ShouldReturn2x2()
        {
            var a = new Matrix(2, 3);
            a[0, 0] = 1; a[0, 1] = 2; a[0, 2] = 3;
            a[1, 0] = 4; a[1, 1] = 5; a[1, 2] = 6;

            var b = new Matrix(3, 2);
            b[0, 0] = 7; b[0, 1] = 8;
            b[1, 0] = 9; b[1, 1] = 10;
            b[2, 0] = 11; b[2, 1] = 12;

            var result = a * b;

            Assert.AreEqual(58, result[0, 0]);
            Assert.AreEqual(64, result[0, 1]);
            Assert.AreEqual(139, result[1, 0]);
            Assert.AreEqual(154, result[1, 1]);
        }

        /// <summary>
        /// Проверяет, что при несовместимых размерах матриц при умножении выбрасывается исключение.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void Multiply_IncompatibleMatrices_ShouldThrowException()
        {
            var a = new Matrix(2, 3);
            var b = new Matrix(4, 2);
            var _ = a * b;
        }

        /// <summary>
        /// Проверяет, что умножение единичной матрицы на другую матрицу возвращает ту же матрицу.
        /// </summary>
        [TestMethod]
        public void IdentityMatrix_MultipliedByMatrix_EqualsMatrix()
        {
            var id = new Matrix(2, 2);
            id[0, 0] = 1;
            id[1, 1] = 1;

            var m = new Matrix(2, 2);
            m[0, 0] = 2; m[0, 1] = 3;
            m[1, 0] = 4; m[1, 1] = 5;

            var result = id * m;

            Assert.AreEqual(2, result[0, 0]);
            Assert.AreEqual(3, result[0, 1]);
            Assert.AreEqual(4, result[1, 0]);
            Assert.AreEqual(5, result[1, 1]);
        }

        /// <summary>
        /// Проверяет, что умножение на нулевую матрицу даёт нулевую матрицу.
        /// </summary>
        [TestMethod]
        public void Multiply_ByZeroMatrix_ShouldReturnZeroMatrix()
        {
            var a = new Matrix(2, 3);
            a[0, 0] = 2; a[0, 1] = 4; a[0, 2] = 6;
            a[1, 0] = 1; a[1, 1] = 3; a[1, 2] = 5;

            var zero = new Matrix(3, 2);

            var result = a * zero;

            Assert.AreEqual(0, result[0, 0]);
            Assert.AreEqual(0, result[0, 1]);
            Assert.AreEqual(0, result[1, 0]);
            Assert.AreEqual(0, result[1, 1]);
        }

        /// <summary>
        /// Проверяет корректность умножения матрицы на вектор правильной длины.
        /// </summary>
        [TestMethod]
        public void MultiplyByVector_WorksCorrectly()
        {
            var m = new Matrix(2, 3);
            m[0, 0] = 1; m[0, 1] = 2; m[0, 2] = 3;
            m[1, 0] = 4; m[1, 1] = 5; m[1, 2] = 6;

            var v = new double[] { 1, 2, 3 };

            var result = m.MultiplyByVector(v);

            Assert.AreEqual(14, result[0]);
            Assert.AreEqual(32, result[1]);
        }

        /// <summary>
        /// Проверяет, что при неверной длине вектора при умножении выбрасывается исключение.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void MultiplyByVector_InvalidLength_ThrowsException()
        {
            var m = new Matrix(2, 2);
            var v = new double[] { 1, 2, 3 };
            var _ = m.MultiplyByVector(v);
        }

        /// <summary>
        /// Проверяет, что умножение единичной матрицы на вектор возвращает тот же вектор.
        /// </summary>
        [TestMethod]
        public void IdentityMatrix_MultipliedByVector_EqualsVector()
        {
            var m = new Matrix(3, 3);
            m[0, 0] = 1;
            m[1, 1] = 1;
            m[2, 2] = 1;

            var v = new double[] { 5, -2, 7 };

            var result = m.MultiplyByVector(v);

            CollectionAssert.AreEqual(v, result);
        }

        /// <summary>
        /// Проверяет корректность умножения прямоугольной матрицы 3x2 на вектор длины 2.
        /// </summary>
        [TestMethod]
        public void MultiplyByVector_RectangularMatrix_WorksCorrectly()
        {
            var m = new Matrix(3, 2);
            m[0, 0] = 1; m[0, 1] = 2;
            m[1, 0] = 3; m[1, 1] = 4;
            m[2, 0] = 5; m[2, 1] = 6;

            var v = new double[] { 2, 1 };

            var result = m.MultiplyByVector(v);

            Assert.AreEqual(4, result[0]);
            Assert.AreEqual(10, result[1]);
            Assert.AreEqual(16, result[2]);
        }

        /// <summary>
        /// Проверяет, что отрицательные числа корректно учитываются при умножении на вектор.
        /// </summary>
        [TestMethod]
        public void MultiplyByVector_WithNegativeNumbers_WorksCorrectly()
        {
            var m = new Matrix(2, 2);
            m[0, 0] = -1; m[0, 1] = 2;
            m[1, 0] = 3; m[1, 1] = -4;

            var v = new double[] { 2, -1 };

            var result = m.MultiplyByVector(v);

            Assert.AreEqual(-4, result[0]);
            Assert.AreEqual(10, result[1]);
        }

        /// <summary>
        /// Проверяет, что умножение нулевого вектора на матрицу даёт нулевой результат.
        /// </summary>
        [TestMethod]
        public void MultiplyByVector_ZeroVector_ReturnsZeroResult()
        {
            var m = new Matrix(2, 3);
            m[0, 0] = 1; m[0, 1] = 2; m[0, 2] = 3;
            m[1, 0] = 4; m[1, 1] = 5; m[1, 2] = 6;

            var v = new double[] { 0, 0, 0 };

            var result = m.MultiplyByVector(v);

            Assert.AreEqual(0, result[0]);
            Assert.AreEqual(0, result[1]);
        }

        /// <summary>
        /// Проверяет, что умножение вектора-строки (1x3) на вектор-столбец (3x1) даёт матрицу 1x1 (скаляр).
        /// </summary>
        [TestMethod]
        public void Multiply_RowVectorAndColumnVector_ShouldReturnScalarMatrix()
        {
            var row = new Matrix(1, 3);
            row[0, 0] = 2; row[0, 1] = 3; row[0, 2] = 4;

            var col = new Matrix(3, 1);
            col[0, 0] = 5; col[1, 0] = 6; col[2, 0] = 7;

            var result = row * col;

            Assert.AreEqual(56, result[0, 0]);
        }

        /// <summary>
        /// Проверяет, что умножение матрицы на единичную справа возвращает ту же матрицу.
        /// </summary>
        [TestMethod]
        public void Multiply_ByIdentity_ShouldReturnSameMatrix()
        {
            var a = new Matrix(2, 2);
            a[0, 0] = 5; a[0, 1] = 7;
            a[1, 0] = 1; a[1, 1] = -3;

            var identity = new Matrix(2, 2);
            identity[0, 0] = 1; identity[0, 1] = 0;
            identity[1, 0] = 0; identity[1, 1] = 1;

            var result = a * identity;

            Assert.AreEqual(5, result[0, 0]);
            Assert.AreEqual(7, result[0, 1]);
            Assert.AreEqual(1, result[1, 0]);
            Assert.AreEqual(-3, result[1, 1]);
        }
    }
}
