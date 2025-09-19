using System;

namespace OopLabs.Lab1
{
    /// <summary>
    /// Класс, представляющий ромб на плоскости.
    /// Задаётся четырьмя вершинами (точками).
    /// </summary>
    public class Rhombus
    {
        /// <summary>
        /// Массив вершин ромба (A, B, C, D).
        /// </summary>
        public Point2D[] Vertices { get; }

        /// <summary>
        /// Создание ромба по четырём вершинам.
        /// </summary>
        public Rhombus(Point2D a, Point2D b, Point2D c, Point2D d)
        {
            Vertices = new[] { a, b, c, d };
        }

        /// <summary>
        /// Проверка, является ли фигура корректным ромбом.
        /// </summary>
        public bool IsValid()
        {
            // Вычисляем длины всех сторон
            double[] sides = GetSideLengths();

            // Берём максимальную и минимальную длину стороны
            double max = Math.Max(Math.Max(sides[0], sides[1]), Math.Max(sides[2], sides[3]));
            double min = Math.Min(Math.Min(sides[0], sides[1]), Math.Min(sides[2], sides[3]));

            // Проверяем, что все стороны равны с учётом допустимой погрешности
            // Math.Abs(max - min) — разница между самой длинной и самой короткой стороной
            // Math.Max(1.0, max) * 1e-6 — масштабируемая погрешность (работает и для маленьких, и для больших ромбов)
            if (Math.Abs(max - min) > Math.Max(1.0, max) * 1e-6)
                return false;

            // Дополнительно можно проверить, что диагонали не равны нулю (чтобы не был "вырожденный ромб")
            var diagonals = GetDiagonals();
            if (diagonals.DiagonalAC < 1e-9 || diagonals.DiagonalBD < 1e-9)
                return false;

            return true;
        }

        /// <summary>
        /// Возвращает длины всех четырёх сторон ромба.
        /// </summary>
        public double[] GetSideLengths()
        {
            double[] sides = new double[4];
            for (int i = 0; i < 4; i++)
            {
                Point2D p1 = Vertices[i];
                Point2D p2 = Vertices[(i + 1) % 4]; // Следующая вершина (замыкаем цикл)
                sides[i] = p1.DistanceTo(p2);
            }
            return sides;
        }

        /// <summary>
        /// Возвращает периметр ромба.
        /// </summary>
        public double GetPerimeter()
        {
            double[] sides = GetSideLengths();
            return sides[0] + sides[1] + sides[2] + sides[3];
        }

        /// <summary>
        /// Возвращает диагонали ромба (AC и BD).
        /// </summary>
        public (double DiagonalAC, double DiagonalBD) GetDiagonals()
        {
            double d1 = Vertices[0].DistanceTo(Vertices[2]); // AC
            double d2 = Vertices[1].DistanceTo(Vertices[3]); // BD
            return (d1, d2);
        }

        /// <summary>
        /// Возвращает площадь ромба (через диагонали).
        /// </summary>
        public double GetArea()
        {
            var d = GetDiagonals();
            return 0.5 * d.DiagonalAC * d.DiagonalBD;
        }

        /// <summary>
        /// Проверка, лежит ли точка на границе ромба.
        /// </summary>
        public bool IsPointOnBoundary(Point2D p)
        {
            // Точка принадлежит стороне, если сумма расстояний до концов стороны = длине стороны (с допуском)
            for (int i = 0; i < 4; i++)
            {
                var p1 = Vertices[i];
                var p2 = Vertices[(i + 1) % 4];
                double dist = p1.DistanceTo(p) + p.DistanceTo(p2);
                double side = p1.DistanceTo(p2);

                if (Math.Abs(dist - side) < 1e-6) return true;
            }
            return false;
        }

        /// <summary>
        /// Проверка, лежит ли точка строго внутри ромба (не на границе).
        /// </summary>
        public bool IsPointInside(Point2D p)
        {
            // Метод площадей: точка внутри, если сумма площадей треугольников с точкой = площади ромба
            double totalArea = GetArea();

            double areaSum = TriangleArea(Vertices[0], Vertices[1], p)
                           + TriangleArea(Vertices[1], Vertices[2], p)
                           + TriangleArea(Vertices[2], Vertices[3], p)
                           + TriangleArea(Vertices[3], Vertices[0], p);

            return Math.Abs(totalArea - areaSum) < 1e-6;
        }

        /// <summary>
        /// Проверка, принадлежит ли точка ромбу (внутри или на границе).
        /// </summary>
        public bool ContainsPoint(Point2D p)
        {
            return IsPointInside(p) || IsPointOnBoundary(p);
        }

        /// <summary>
        /// Вспомогательный метод: площадь треугольника по трём точкам.
        /// Используется для метода площадей.
        /// </summary>
        private static double TriangleArea(Point2D a, Point2D b, Point2D c)
        {
            return 0.5 * Math.Abs(
                (a.X * (b.Y - c.Y)) +
                (b.X * (c.Y - a.Y)) +
                (c.X * (a.Y - b.Y))
            );
        }
    }
}
