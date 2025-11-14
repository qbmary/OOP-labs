using System;

namespace Vector3DLibrary
{
    /// <summary>
    /// Класс, представляющий трёхмерный вектор.
    /// </summary>
    /// <remarks>
    /// Реализует основные операции: сложение, вычитание, умножение, деление, нормализацию и сравнение.
    /// Содержит обработку исключительных ситуаций через собственные классы исключений.
    /// </remarks>
    public class Vector3D
    {
        /// <summary>Координата X.</summary>
        public double X { get; set; }

        /// <summary>Координата Y.</summary>
        public double Y { get; set; }

        /// <summary>Координата Z.</summary>
        public double Z { get; set; }

        /// <summary>
        /// Создаёт вектор по координатам.
        /// </summary>
        /// <param name="x">Координата X.</param>
        /// <param name="y">Координата Y.</param>
        /// <param name="z">Координата Z.</param>
        public Vector3D(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        /// <summary>
        /// Создаёт нулевой вектор (0, 0, 0).
        /// </summary>
        public Vector3D() : this(0, 0, 0) { }

        /// <summary>
        /// Вычисляет длину (модуль) вектора.
        /// </summary>
        /// <returns>Длина вектора.</returns>
        public double Length() => Math.Sqrt(X * X + Y * Y + Z * Z);

        /// <summary>
        /// Возвращает нормализованный вектор (единичной длины).
        /// </summary>
        /// <returns>Новый нормализованный вектор.</returns>
        /// <exception cref="ZeroVectorException">Выбрасывается, если длина равна нулю.</exception>
        public Vector3D Normalize()
        {
            double length = Length();
            if (Math.Abs(length) < 1e-12)
                throw new ZeroVectorException("Невозможно нормализовать нулевой вектор.");

            return new Vector3D(X / length, Y / length, Z / length);
        }

        /// <summary>
        /// Скалярное произведение двух векторов.
        /// </summary>
        /// <param name="a">Первый вектор.</param>
        /// <param name="b">Второй вектор.</param>
        /// <returns>Скалярное произведение.</returns>
        /// <exception cref="NullVectorException">Если один из векторов равен <see langword="null"/>.</exception>
        public static double Dot(Vector3D? a, Vector3D? b)
        {
            if (a is null || b is null)
                throw new NullVectorException("Невозможно выполнить скалярное произведение: один из векторов не существует.");

            return a.X * b.X + a.Y * b.Y + a.Z * b.Z;
        }

        /// <summary>
        /// Векторное произведение двух векторов.
        /// </summary>
        /// <param name="a">Первый вектор.</param>
        /// <param name="b">Второй вектор.</param>
        /// <returns>Новый вектор — результат векторного произведения.</returns>
        /// <exception cref="NullVectorException">Если один из векторов равен <see langword="null"/>.</exception>
        public static Vector3D Cross(Vector3D? a, Vector3D? b)
        {
            if (a is null || b is null)
                throw new NullVectorException("Невозможно выполнить векторное произведение: один из векторов не существует.");

            return new Vector3D(
                a.Y * b.Z - a.Z * b.Y,
                a.Z * b.X - a.X * b.Z,
                a.X * b.Y - a.Y * b.X
            );
        }

        // --- Перегрузки операторов ---

        /// <summary>
        /// Сложение двух векторов.
        /// </summary>
        public static Vector3D operator +(Vector3D? a, Vector3D? b)
        {
            if (a is null || b is null)
                throw new NullVectorException("Невозможно сложить: один из векторов не существует.");
            return new Vector3D(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        }

        /// <summary>
        /// Вычитание двух векторов.
        /// </summary>
        public static Vector3D operator -(Vector3D? a, Vector3D? b)
        {
            if (a is null || b is null)
                throw new NullVectorException("Невозможно вычесть: один из векторов не существует.");
            return new Vector3D(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        }

        /// <summary>
        /// Умножение вектора на число (справа).
        /// </summary>
        public static Vector3D operator *(Vector3D? a, double scalar)
        {
            if (a is null)
                throw new NullVectorException("Невозможно умножить: вектор не существует.");
            return new Vector3D(a.X * scalar, a.Y * scalar, a.Z * scalar);
        }

        /// <summary>
        /// Умножение числа на вектор (слева).
        /// </summary>
        public static Vector3D operator *(double scalar, Vector3D? a)
        {
            if (a is null)
                throw new NullVectorException("Невозможно умножить: вектор не существует.");
            return new Vector3D(a.X * scalar, a.Y * scalar, a.Z * scalar);
        }

        /// <summary>
        /// Деление вектора на число.
        /// </summary>
        /// <exception cref="VectorDivisionByZeroException">Если деление на ноль.</exception>
        public static Vector3D operator /(Vector3D? a, double scalar)
        {
            if (a is null)
                throw new NullVectorException("Невозможно разделить: вектор не существует.");
            if (Math.Abs(scalar) < 1e-12)
                throw new VectorDivisionByZeroException("Деление на ноль невозможно.");

            return new Vector3D(a.X / scalar, a.Y / scalar, a.Z / scalar);
        }

        /// <summary>
        /// Проверка равенства двух векторов.
        /// </summary>
        public static bool operator ==(Vector3D? a, Vector3D? b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;
            return Math.Abs(a.X - b.X) < 1e-9 &&
                   Math.Abs(a.Y - b.Y) < 1e-9 &&
                   Math.Abs(a.Z - b.Z) < 1e-9;
        }

        /// <summary>
        /// Проверка неравенства двух векторов.
        /// </summary>
        public static bool operator !=(Vector3D? a, Vector3D? b) => !(a == b);

        /// <inheritdoc/>
        public override bool Equals(object? obj) => obj is Vector3D v && this == v;

        /// <inheritdoc/>
        public override int GetHashCode() => HashCode.Combine(X, Y, Z);

        /// <summary>
        /// Возвращает строковое представление вектора.
        /// </summary>
        public override string ToString() => $"({X:F2}; {Y:F2}; {Z:F2})";

        /// <summary>
        /// Создаёт вектор на основе строки вида "x y z".
        /// </summary>
        /// <param name="input">Строка с координатами.</param>
        /// <returns>Экземпляр <see cref="Vector3D"/>.</returns>
        /// <exception cref="NullVectorException">Если входная строка пустая или имеет неверный формат.</exception>
        public static Vector3D CreateFromString(string input)
        {
            // Проверка на null/пустую строку
            if (string.IsNullOrWhiteSpace(input))
                throw new NullVectorException("Входная строка пуста или содержит только пробелы.");

            // Разбиваем по пробельным разделителям
            var parts = input.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            // Должно быть ровно 3 числа
            if (parts.Length != 3)
                throw new NullVectorException("Строка должна содержать ровно три числовых значения (x y z).");

            // Пытаемся распарсить каждое число (используем InvariantCulture для стабильности)
            if (!double.TryParse(parts[0], System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double x) ||
                !double.TryParse(parts[1], System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double y) ||
                !double.TryParse(parts[2], System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double z))
            {
                throw new NullVectorException("Ошибка формата: в строке должны быть числа (например: \"1 2 3\" с разделителем пробел).");
            }

            // Успешно — возвращаем вектор
            return new Vector3D(x, y, z);
        }

    }
}
