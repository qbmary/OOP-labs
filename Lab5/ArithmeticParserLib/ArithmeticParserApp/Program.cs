using System;
using ArithmeticParserLib;

namespace ArithmeticParserApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("=== Парсер арифметических выражений ===");
            Console.WriteLine("Поддерживаются операции: +, -, *, / и скобки ().");
            Console.WriteLine("Примеры выражений:");
            Console.WriteLine("  2+3*4");
            Console.WriteLine("  10 / (2 + 3)");
            Console.WriteLine("  (1 + 2) * (3 + 4)");
            Console.WriteLine("Введите выражение (или оставьте пустым для выхода):");

            var parser = new ExpressionParser();

            while (true)
            {
                Console.Write("\nВыражение: ");
                string input = Console.ReadLine() ?? string.Empty;

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Завершение работы.");
                    break;
                }

                try
                {
                    // Парсим и вычисляем
                    double result = parser.Evaluate(input);
                    Console.WriteLine($"Результат: {result}");
                }
                catch (DivideByZeroException ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Неизвестная ошибка: {ex.Message}");
                }
            }
        }
    }
}
