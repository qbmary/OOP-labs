using System;
using Vector3DLibrary;

namespace Vector3DConsoleApp
{
    /// <summary>
    /// Консольное приложение для работы с трёхмерными векторами.
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Точка входа в приложение.
        /// </summary>
        static void Main()
        {
            bool exit = false;

            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("=== Работа с трёхмерными векторами ===");
                try
                {
                    Console.WriteLine("\nВыберите действие:");
                    Console.WriteLine("1 - Создать вектор");
                    Console.WriteLine("2 - Сложение векторов");
                    Console.WriteLine("3 - Вычитание векторов");
                    Console.WriteLine("4 - Умножение на число");
                    Console.WriteLine("5 - Деление на число");
                    Console.WriteLine("6 - Длина вектора");
                    Console.WriteLine("7 - Нормализация");
                    Console.WriteLine("8 - Скалярное произведение");
                    Console.WriteLine("9 - Векторное произведение");
                    Console.WriteLine("0 - Выход");

                    Console.Write("Ваш выбор: ");
                    string? choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            CreateVectorDemo();
                            break;
                        case "2":
                            AddVectorsDemo();
                            break;
                        case "3":
                            SubtractVectorsDemo();
                            break;
                        case "4":
                            MultiplyVectorDemo();
                            break;
                        case "5":
                            DivideVectorDemo();
                            break;
                        case "6":
                            LengthVectorDemo();
                            break;
                        case "7":
                            NormalizeVectorDemo();
                            break;
                        case "8":
                            DotProductDemo();
                            break;
                        case "9":
                            CrossProductDemo();
                            break;
                        case "0":
                            exit = true;
                            continue;
                        default:
                            Console.WriteLine("Неверный выбор. Попробуйте снова.");
                            Pause();
                            break;
                    }
                }
                catch (NullVectorException ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                    Pause();
                }
                catch (ZeroVectorException ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                    Pause();
                }
                catch (VectorDivisionByZeroException ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                    Pause();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Непредвиденная ошибка: {ex.Message}");
                    Pause();
                }
            }
        }

        private static void Pause()
        {
            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        private static void CreateVectorDemo()
        {
            Console.Clear();
            Console.Write("Введите координаты вектора через пробел (x y z): ");
            var v = Vector3D.CreateFromString(Console.ReadLine() ?? string.Empty);
            Console.WriteLine($"Создан вектор: {v}");
            Pause();
        }

        private static void AddVectorsDemo()
        {
            Console.Clear();
            Console.Write("Введите первый вектор: ");
            var v1 = Vector3D.CreateFromString(Console.ReadLine() ?? string.Empty);

            Console.Write("Введите второй вектор: ");
            var v2 = Vector3D.CreateFromString(Console.ReadLine() ?? string.Empty);

            var result = v1 + v2;
            Console.WriteLine($"Результат сложения: {result}");
            Pause();
        }

        private static void SubtractVectorsDemo()
        {
            Console.Clear();
            Console.Write("Введите первый вектор: ");
            var v1 = Vector3D.CreateFromString(Console.ReadLine() ?? string.Empty);

            Console.Write("Введите второй вектор: ");
            var v2 = Vector3D.CreateFromString(Console.ReadLine() ?? string.Empty);

            var result = v1 - v2;
            Console.WriteLine($"Результат вычитания: {result}");
            Pause();
        }

        private static void MultiplyVectorDemo()
        {
            Console.Clear();
            Console.Write("Введите вектор: ");
            var v = Vector3D.CreateFromString(Console.ReadLine() ?? string.Empty);

            Console.Write("Введите число для умножения: ");
            double scalar = double.Parse(Console.ReadLine() ?? "1");

            var result = v * scalar;
            Console.WriteLine($"Результат умножения: {result}");
            Pause();
        }

        private static void DivideVectorDemo()
        {
            Console.Clear();
            Console.Write("Введите вектор: ");
            var v = Vector3D.CreateFromString(Console.ReadLine() ?? string.Empty);

            Console.Write("Введите число для деления: ");
            double scalar = double.Parse(Console.ReadLine() ?? "1");

            var result = v / scalar;
            Console.WriteLine($"Результат деления: {result}");
            Pause();
        }

        private static void LengthVectorDemo()
        {
            Console.Clear();
            Console.Write("Введите вектор: ");
            var v = Vector3D.CreateFromString(Console.ReadLine() ?? string.Empty);
            Console.WriteLine($"Длина вектора: {v.Length():F3}");
            Pause();
        }

        private static void NormalizeVectorDemo()
        {
            Console.Clear();
            Console.Write("Введите вектор: ");
            var v = Vector3D.CreateFromString(Console.ReadLine() ?? string.Empty);
            var normalized = v.Normalize();
            Console.WriteLine($"Нормализованный вектор: {normalized}");
            Pause();
        }

        private static void DotProductDemo()
        {
            Console.Clear();
            Console.Write("Введите первый вектор: ");
            var v1 = Vector3D.CreateFromString(Console.ReadLine() ?? string.Empty);

            Console.Write("Введите второй вектор: ");
            var v2 = Vector3D.CreateFromString(Console.ReadLine() ?? string.Empty);

            double result = Vector3D.Dot(v1, v2);
            Console.WriteLine($"Скалярное произведение: {result:F3}");
            Pause();
        }

        private static void CrossProductDemo()
        {
            Console.Clear();
            Console.Write("Введите первый вектор: ");
            var v1 = Vector3D.CreateFromString(Console.ReadLine() ?? string.Empty);

            Console.Write("Введите второй вектор: ");
            var v2 = Vector3D.CreateFromString(Console.ReadLine() ?? string.Empty);

            var result = Vector3D.Cross(v1, v2);
            Console.WriteLine($"Векторное произведение: {result}");
            Pause();
        }
    }
}
