using Microsoft.VisualStudio.TestTools.UnitTesting;
using ArrayLib;
using System;

namespace ArrayLib.Tests
{
    [TestClass]
    public class OneDimArrayTests
    {
        [TestMethod]
        public void Constructor_WithLength_CreatesArray()
        {
            var arr = new OneDimArray(5);
            Assert.AreEqual(5, arr.Length);
        }

        [TestMethod]
        public void Indexer_SetAndGet_WorksCorrectly()
        {
            var arr = new OneDimArray(3);
            arr[0] = 42.5;
            Assert.AreEqual(42.5, arr[0]);
        }

        [TestMethod]
        public void Sum_AllElements_ReturnsCorrectValue()
        {
            var arr = new OneDimArray(3);
            arr[0] = 1; arr[1] = 2; arr[2] = 3;

            Assert.AreEqual(6.0, arr.Sum());
        }

        [TestMethod]
        public void Sum_SelectedIndices_ReturnsCorrectValue()
        {
            var arr = new OneDimArray(4);
            arr[0] = 10; arr[1] = 20; arr[2] = 30; arr[3] = 40;

            Assert.AreEqual(60.0, arr.Sum(1, 3));
        }

        [TestMethod]
        public void OperatorPlus_ConcatenatesArrays()
        {
            var arr1 = new OneDimArray(2);
            arr1[0] = 1; arr1[1] = 2;

            var arr2 = new OneDimArray(2);
            arr2[0] = 3; arr2[1] = 4;

            var result = arr1 + arr2;

            Assert.AreEqual(4, result.Length);
            Assert.AreEqual(1, result[0]);
            Assert.AreEqual(4, result[3]);
        }

        [TestMethod]
        public void OperatorMinus_RemovesSpecifiedIndices()
        {
            var arr = new OneDimArray(4);
            arr[0] = 1; arr[1] = 2; arr[2] = 3; arr[3] = 4;

            var result = arr - new int[] { 1, 3 };

            Assert.AreEqual(2, result.Length);
            Assert.AreEqual(1, result[0]);
            Assert.AreEqual(3, result[1]);
        }

        [TestMethod]
        [ExpectedException(typeof(IndexOutOfRangeException))]
        public void OperatorMinus_InvalidIndex_Throws()
        {
            var arr = new OneDimArray(2);
            var _ = arr - new int[] { 5 }; // вне диапазона
        }

        [TestMethod]
        public void OperatorMultiplyBy2_DuplicatesElements()
        {
            var arr = new OneDimArray(2);
            arr[0] = 7; arr[1] = 8;

            var result = arr * 2;

            Assert.AreEqual(4, result.Length);
            Assert.AreEqual(7, result[0]);
            Assert.AreEqual(8, result[1]);
            Assert.AreEqual(7, result[2]);
            Assert.AreEqual(8, result[3]);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void OperatorMultiplyByOtherFactor_Throws()
        {
            var arr = new OneDimArray(2);
            var _ = arr * 3; // должно упасть
        }
    }
}
