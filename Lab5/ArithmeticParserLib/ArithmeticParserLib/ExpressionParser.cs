using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace ArithmeticParserLib
{
    /// <summary>
    /// Класс для разбора и вычисления арифметических выражений.
    /// Поддерживает операции +, -, *, /, скобки (), десятичные числа и отрицательные значения.
    /// </summary>
    public class ExpressionParser
    {
        /// <summary>
        /// Вычисляет арифметическое выражение и возвращает его числовой результат.
        /// </summary>
        /// <param name="expression">Строка с арифметическим выражением.</param>
        /// <returns>Результат вычисления выражения.</returns>
        /// <exception cref="ArgumentException">Если строка пустая.</exception>
        /// <exception cref="FormatException">Если структура выражения неверна или есть некорректные символы.</exception>
        /// <exception cref="DivideByZeroException">Если выполняется деление на ноль.</exception>
        public double Evaluate(string expression)
        {
            if (string.IsNullOrWhiteSpace(expression))
                throw new ArgumentException("Выражение не должно быть пустым.");

            // Убираем пробелы
            expression = expression.Replace(" ", "").Trim();

            // Заменяем запятую на точку (для десятичных чисел)
            expression = expression.Replace(',', '.');

            // Проверяем, что выражение содержит только допустимые символы
            if (!Regex.IsMatch(expression, @"^[0-9+\-*/().]+$"))
                throw new FormatException("Выражение содержит недопустимые символы.");

            try
            {
                var postfix = ConvertToPostfix(expression);
                return EvaluatePostfix(postfix);
            }
            catch (DivideByZeroException)
            {
                throw;
            }
            catch
            {
                throw new FormatException("Ошибка структуры выражения.");
            }
        }

        /// <summary>
        /// Конвертирует инфиксное выражение (с обычным порядком операторов) в постфиксное (обратная польская запись).
        /// Это нужно для правильного учёта приоритета операций.
        /// </summary>
        private List<string> ConvertToPostfix(string expression)
        {
            var output = new List<string>();
            var operators = new Stack<char>();

            // Токенизация выражения
            var matches = Regex.Matches(expression, @"(\d+(\.\d+)?|\+|\-|\*|/|\(|\))");

            bool expectUnary = true; // для обработки унарных минусов

            foreach (Match match in matches)
            {
                string token = match.Value;

                if (double.TryParse(token, NumberStyles.Any, CultureInfo.InvariantCulture, out _))
                {
                    output.Add(token);
                    expectUnary = false;
                }
                else if (token == "(")
                {
                    operators.Push('(');
                    expectUnary = true;
                }
                else if (token == ")")
                {
                    while (operators.Count > 0 && operators.Peek() != '(')
                        output.Add(operators.Pop().ToString());
                    if (operators.Count == 0)
                        throw new FormatException("Несбалансированные скобки.");
                    operators.Pop();
                    expectUnary = false;
                }
                else // оператор
                {
                    char op = token[0];

                    // обработка унарного минуса
                    if (expectUnary && op == '-')
                    {
                        output.Add("0");
                    }

                    while (operators.Count > 0 && Priority(operators.Peek()) >= Priority(op))
                        output.Add(operators.Pop().ToString());

                    operators.Push(op);
                    expectUnary = true;
                }
            }

            while (operators.Count > 0)
            {
                if (operators.Peek() == '(')
                    throw new FormatException("Несбалансированные скобки.");
                output.Add(operators.Pop().ToString());
            }

            return output;
        }

        /// <summary>
        /// Вычисляет значение выражения, записанного в постфиксной форме.
        /// </summary>
        private double EvaluatePostfix(List<string> postfix)
        {
            var stack = new Stack<double>();

            foreach (string token in postfix)
            {
                if (double.TryParse(token, NumberStyles.Any, CultureInfo.InvariantCulture, out double num))
                {
                    stack.Push(num);
                }
                else
                {
                    if (stack.Count < 2)
                        throw new FormatException("Ошибка структуры выражения.");

                    double b = stack.Pop();
                    double a = stack.Pop();

                    switch (token)
                    {
                        case "+": stack.Push(a + b); break;
                        case "-": stack.Push(a - b); break;
                        case "*": stack.Push(a * b); break;
                        case "/":
                            if (Math.Abs(b) < 1e-12)
                                throw new DivideByZeroException("Деление на ноль.");
                            stack.Push(a / b);
                            break;
                        default:
                            throw new FormatException("Неизвестный оператор.");
                    }
                }
            }

            if (stack.Count != 1)
                throw new FormatException("Ошибка структуры выражения.");

            return stack.Pop();
        }

        /// <summary>
        /// Определяет приоритет операций.
        /// </summary>
        private int Priority(char op)
        {
            return op switch
            {
                '+' or '-' => 1,
                '*' or '/' => 2,
                _ => 0
            };
        }
    }
}
