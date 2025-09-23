using System;
using System.Collections.Generic;
using System.Globalization;
using OopLabs.Lab2;

namespace MatrixConsoleApp
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Lab2: Matrix Tester ===");
            Console.WriteLine("Выберите операцию:");
            Console.WriteLine("1 - Умножение матрицы на матрицу");
            Console.WriteLine("2 - Умножение матрицы на вектор");

            int choice = ReadChoice();

            // Считываем первую матрицу A
            Matrix a = ReadMatrix("A");

            if (choice == 1)
            {
                // Матричное умножение: считываем вторую матрицу и перемножаем
                Matrix b = ReadMatrix("B");
                try
                {
                    Matrix c = a * b;
                    Console.WriteLine("\nРезультат A * B:");
                    PrintMatrix(c);
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine($"\nОшибка: {ex.Message}");
                }
            }
            else if (choice == 2)
            {
                // Умножение на вектор: длина вектора должна равняться числу столбцов A
                Console.WriteLine($"\nМатрица A имеет {a.Rows} строк и {a.Cols} столбцов.");
                Console.WriteLine($"Для умножения вектор должен иметь длину {a.Cols} (число столбцов).");
                double[] vector = ReadVector(a.Cols);

                try
                {
                    double[] res = a.MultiplyByVector(vector);
                    Console.WriteLine("\nРезультат умножения матрицы на вектор:");
                    PrintVector(res);
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine($"\nОшибка: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("Некорректный выбор операции.");
            }

            Console.WriteLine("\nГотово. Нажмите Enter для выхода.");
            Console.ReadLine();
        }

        /// <summary>
        /// Считывает выбор операции (1 или 2) от пользователя.
        /// </summary>
        private static int ReadChoice()
        {
            while (true)
            {
                Console.Write("Ваш выбор (1 или 2): ");
                string? s = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(s) && int.TryParse(s.Trim(), out int val) && (val == 1 || val == 2))
                    return val;
                Console.WriteLine("Неверный ввод. Введите 1 или 2.");
            }
        }

        /// <summary>
        /// Считывает матрицу с консоли. Поддерживает ввод всех элементов в одной строке,
        /// построчный ввод или ввод по одному числу.
        /// </summary>
        private static Matrix ReadMatrix(string name)
        {
            Console.WriteLine($"\nВведите размер матрицы {name} (строки столбцы), например: 2 3");

            int rows, cols;
            while (true)
            {
                Console.Write($"Размер {name}: ");
                string? sizeLine = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(sizeLine))
                {
                    Console.WriteLine("Пустая строка — введите размеры (например: 2 3).");
                    continue;
                }

                var parts = sizeLine.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 2 && int.TryParse(parts[0], out rows) && int.TryParse(parts[1], out cols) && rows > 0 && cols > 0)
                    break;

                Console.WriteLine("Неверный формат размеров. Попробуйте ещё раз (например: 2 3).");
            }

            Console.WriteLine($"Введите {rows * cols} чисел для матрицы {name} — можно в одной строке, по строкам или по одному числу:");
            var tokens = new List<string>();
            while (tokens.Count < rows * cols)
            {
                string? line = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(line))
                {
                    Console.WriteLine("Пустая строка — введите числа продолжая ввод.");
                    continue;
                }
                var parts = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                tokens.AddRange(parts);
            }

            var m = new Matrix(rows, cols);
            int idx = 0;
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    while (true)
                    {
                        string tok = tokens[idx++];
                        if (TryParseDouble(tok, out double val))
                        {
                            m[i, j] = val;
                            break;
                        }
                        Console.WriteLine($"Не удалось распознать '{tok}' как число для элемента [{i},{j}]. Введите корректное число:");
                        string? repl = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(repl)) { Console.WriteLine("Ввод пустой — повторите"); continue; }
                        tokens.Insert(idx, repl.Trim());
                    }
                }
            }

            return m;
        }

        /// <summary>
        /// Считывает вектор длины expectedLength; повторяет ввод, пока не будет введено нужное количество чисел.
        /// </summary>
        private static double[] ReadVector(int expectedLength)
        {
            Console.WriteLine($"Введите {expectedLength} чисел для вектора (через пробел, построчно или по одному):");
            var tokens = new List<string>();
            while (tokens.Count < expectedLength)
            {
                string? line = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(line))
                {
                    Console.WriteLine("Пустая строка — введите числа продолжая ввод.");
                    continue;
                }
                var parts = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                tokens.AddRange(parts);
            }

            var vector = new double[expectedLength];
            int idx = 0;
            for (int i = 0; i < expectedLength; i++)
            {
                while (true)
                {
                    string tok = tokens[idx++];
                    if (TryParseDouble(tok, out double val))
                    {
                        vector[i] = val;
                        break;
                    }
                    Console.WriteLine($"Не удалось распознать '{tok}' как число для элемента вектора [{i}]. Введите корректное число:");
                    string? repl = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(repl)) { Console.WriteLine("Ввод пустой — повторите"); continue; }
                    tokens.Insert(idx, repl.Trim());
                }
            }

            return vector;
        }

        /// <summary>Печатает матрицу построчно в консоль.</summary>
        private static void PrintMatrix(Matrix m)
        {
            for (int i = 0; i < m.Rows; i++)
            {
                for (int j = 0; j < m.Cols; j++)
                {
                    Console.Write($"{m[i, j],10:G6} ");
                }
                Console.WriteLine();
            }
        }

        /// <summary>Печатает вектор в консоль (по строкам).</summary>
        private static void PrintVector(double[] v)
        {
            for (int i = 0; i < v.Length; i++)
                Console.WriteLine($"{v[i],10:G6}");
        }

        /// <summary>
        /// Пробует распарсить строку в double. Сначала invariant (точка), затем текущую культуру (на случай запятой).
        /// </summary>
        private static bool TryParseDouble(string s, out double value)
        {
            if (double.TryParse(s, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out value))
                return true;
            return double.TryParse(s, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.CurrentCulture, out value);
        }
    }
}
