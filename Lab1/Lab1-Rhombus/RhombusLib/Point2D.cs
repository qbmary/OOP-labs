using System;

namespace OopLabs.Lab1
{
    /// <summary>
    /// Точка на плоскости (X, Y).
    /// </summary>
    public class Point2D
    {
        /// <summary>Координата X.</summary>
        public double X { get; }

        /// <summary>Координата Y.</summary>
        public double Y { get; }

        /// <summary>Создаёт точку (x, y).</summary>
        public Point2D(double x, double y)
        {
            X = x;
            Y = y;
        }

        /// <summary>Евклидово расстояние до другой точки.</summary>
        public double DistanceTo(Point2D other)
        {
            double dx = X - other.X;
            double dy = Y - other.Y;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        public override string ToString() => $"({X:G4}, {Y:G4})";
    }
}
