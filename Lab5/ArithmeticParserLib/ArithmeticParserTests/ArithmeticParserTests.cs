using NUnit.Framework;
using ArithmeticParserLib;
using System;

namespace ArithmeticParserTests
{
    [TestFixture]
    public class ExpressionParserTests
    {
        private ExpressionParser parser;

        [SetUp]
        public void Setup()
        {
            parser = new ExpressionParser();
        }

        // 1. Простое сложение
        [Test]
        public void Evaluate_SimpleAddition_ReturnsCorrectResult()
        {
            double result = parser.Evaluate("2+3");
            Assert.That(result, Is.EqualTo(5).Within(1e-10));
        }

        // 2. Простое вычитание
        [Test]
        public void Evaluate_SimpleSubtraction_ReturnsCorrectResult()
        {
            double result = parser.Evaluate("10-7");
            Assert.That(result, Is.EqualTo(3).Within(1e-10));
        }

        // 3. Умножение
        [Test]
        public void Evaluate_SimpleMultiplication_ReturnsCorrectResult()
        {
            double result = parser.Evaluate("4*5");
            Assert.That(result, Is.EqualTo(20).Within(1e-10));
        }

        // 4. Деление
        [Test]
        public void Evaluate_SimpleDivision_ReturnsCorrectResult()
        {
            double result = parser.Evaluate("20/4");
            Assert.That(result, Is.EqualTo(5).Within(1e-10));
        }

        // 5. Приоритет операций
        [Test]
        public void Evaluate_OperatorPrecedence_MultiplicationBeforeAddition()
        {
            double result = parser.Evaluate("2+3*4");
            Assert.That(result, Is.EqualTo(14).Within(1e-10));
        }

        // 6. Скобки меняют приоритет
        [Test]
        public void Evaluate_Parentheses_ChangesOrderOfOperations()
        {
            double result = parser.Evaluate("(2+3)*4");
            Assert.That(result, Is.EqualTo(20).Within(1e-10));
        }

        // 7. Несколько уровней скобок
        [Test]
        public void Evaluate_NestedParentheses_ReturnsCorrectResult()
        {
            double result = parser.Evaluate("((2+3)*(4+1))");
            Assert.That(result, Is.EqualTo(25).Within(1e-10));
        }

        // 8. Деление на ноль
        [Test]
        public void Evaluate_DivisionByZero_ThrowsException()
        {
            Assert.Throws<DivideByZeroException>(() => parser.Evaluate("10/0"));
        }

        // 9. Пробелы игнорируются
        [Test]
        public void Evaluate_ExpressionWithSpaces_ReturnsCorrectResult()
        {
            double result = parser.Evaluate("  3 + 4 * 2  ");
            Assert.That(result, Is.EqualTo(11).Within(1e-10));
        }

        // 10. Отрицательные числа
        [Test]
        public void Evaluate_NegativeNumbers_ReturnsCorrectResult()
        {
            double result = parser.Evaluate("-5+2");
            Assert.That(result, Is.EqualTo(-3).Within(1e-10));
        }

        // 11. Комбинация отрицательных и скобок
        [Test]
        public void Evaluate_NegativeWithParentheses_ReturnsCorrectResult()
        {
            double result = parser.Evaluate("-(2+3)*2");
            Assert.That(result, Is.EqualTo(-10).Within(1e-10));
        }

        // 12. Пустая строка
        [Test]
        public void Evaluate_EmptyString_ThrowsException()
        {
            Assert.Throws<ArgumentException>(() => parser.Evaluate(""));
        }

        // 13. Некорректные символы
        [Test]
        public void Evaluate_InvalidCharacters_ThrowsException()
        {
            Assert.Throws<FormatException>(() => parser.Evaluate("2+3a"));
        }

        // 14. Множественные операции
        [Test]
        public void Evaluate_MultipleOperators_ReturnsCorrectResult()
        {
            double result = parser.Evaluate("10-2*3+4/2");
            Assert.That(result, Is.EqualTo(10 - 6 + 2).Within(1e-10));
        }

        // 15. Десятичные числа
        [Test]
        public void Evaluate_DecimalNumbers_ReturnsCorrectResult()
        {
            double result = parser.Evaluate("3.5*2");
            Assert.That(result, Is.EqualTo(7).Within(1e-10));
        }
    }
}
