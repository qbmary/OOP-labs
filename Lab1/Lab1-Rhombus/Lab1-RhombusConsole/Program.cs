using System;
using System.Globalization;
using OopLabs.Lab1;

// Тестовый коммит из Visual Studio

namespace OopLabs.Lab1.ConsoleApp
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Lab1: Rhombus Tester ===");

            // Массив для хранения 4 вершин ромба
            var pts = new Point2D[4];

            // Вводим 4 вершины по очереди
            for (int i = 0; i < 4; i++)
            {
                Console.Write($"Вершина #{i + 1} (X Y): ");
                string? line = Console.ReadLine();

                // Если строка пустая — завершаем программу
                if (string.IsNullOrWhiteSpace(line))
                {
                    Console.WriteLine("Ввод прерван.");
                    return;
                }

                // Разбиваем строку на части (координаты X и Y)
                var parts = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

                // Проверяем, что есть хотя бы 2 числа, и пытаемся их преобразовать в double
                if (parts.Length < 2 || !TryParseDouble(parts[0], out double x) || !TryParseDouble(parts[1], out double y))
                {
                    Console.WriteLine("Неверный ввод. Попробуйте ещё раз.");
                    i--; // уменьшаем индекс, чтобы повторить ввод этой же вершины
                    continue;
                }

                // Создаём точку с координатами (x, y)
                pts[i] = new Point2D(x, y);
            }

            // Создаём ромб из введённых точек
            var rhombus = new Rhombus(pts[0], pts[1], pts[2], pts[3]);

            // Выводим вершины (в том порядке, в котором они упорядочены внутри класса Rhombus)
            Console.WriteLine($"\nВершины (внутренний порядок):");
            foreach (var v in rhombus.Vertices) Console.WriteLine($"  {v}");

            // Проверяем, корректный ли ромб
            Console.WriteLine($"\nВалидность ромба: {rhombus.IsValid()}");
            if (!rhombus.IsValid())
            {
                Console.WriteLine("Заданные точки не формируют корректный ромб. Выход.");
                return;
            }

            // Выводим характеристики ромба: стороны, периметр, диагонали, площадь
            var sides = rhombus.GetSideLengths();
            Console.WriteLine($"Длины сторон: {sides[0]:G6}, {sides[1]:G6}, {sides[2]:G6}, {sides[3]:G6}");
            Console.WriteLine($"Периметр: {rhombus.GetPerimeter():G6}");
            var d = rhombus.GetDiagonals();
            Console.WriteLine($"Диагонали: AC={d.DiagonalAC:G6}, BD={d.DiagonalBD:G6}");
            Console.WriteLine($"Площадь: {rhombus.GetArea():G6}");

            // Проверка произвольной точки на принадлежность ромбу
            Console.Write("\nПроверить точку (X Y) или Enter для выхода: ");
            string? pl = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(pl)) return;

            var pp = pl.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            if (pp.Length < 2 || !TryParseDouble(pp[0], out double px) || !TryParseDouble(pp[1], out double py))
            {
                Console.WriteLine("Неверный ввод точки.");
                return;
            }

            // Создаём точку и проверяем её положение относительно ромба
            var pt = new Point2D(px, py);
            Console.WriteLine($"На границе: {rhombus.IsPointOnBoundary(pt)}");
            Console.WriteLine($"Внутри (без границы): {rhombus.IsPointInside(pt)}");
            Console.WriteLine($"Принадлежит (включая границу): {rhombus.ContainsPoint(pt)}");
        }

        /// <summary>
        /// Преобразует строку в число double, учитывая как точку, так и запятую
        /// </summary>
        private static bool TryParseDouble(string s, out double value)
        {
            // Сначала пробуем с invariant-культурой (точка в числе),
            // если не получилось — используем текущую культуру (например, с запятой)
            if (double.TryParse(s, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out value))
                return true;
            return double.TryParse(s, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.CurrentCulture, out value);
        }
    }
}
