using System;

namespace OopLabs.Lab2
{
    /// <summary>
    /// Класс, представляющий матрицу и основные операции с ней.
    /// </summary>
    public class Matrix
    {
        /// <summary>
        /// Двумерный массив, в котором хранятся элементы матрицы.
        /// </summary>
        private readonly double[,] _data;

        /// <summary>
        /// Количество строк в матрице.
        /// </summary>
        public int Rows { get; }

        /// <summary>
        /// Количество столбцов в матрице.
        /// </summary>
        public int Cols { get; }

        /// <summary>
        /// Создаёт матрицу заданного размера.
        /// </summary>
        /// <param name="rows">Количество строк.</param>
        /// <param name="cols">Количество столбцов.</param>
        public Matrix(int rows, int cols)
        {
            Rows = rows;
            Cols = cols;
            _data = new double[rows, cols];
        }

        /// <summary>
        /// Индексатор для доступа к элементам матрицы.
        /// </summary>
        public double this[int i, int j]
        {
            get => _data[i, j];
            set => _data[i, j] = value;
        }

        /// <summary>
        /// Умножает две матрицы и возвращает новую.
        /// </summary>
        public static Matrix operator *(Matrix a, Matrix b)
        {
            if (a.Cols != b.Rows)
                throw new InvalidOperationException("Число столбцов первой матрицы должно быть равно числу строк второй.");

            Matrix result = new Matrix(a.Rows, b.Cols);

            for (int i = 0; i < a.Rows; i++)
                for (int j = 0; j < b.Cols; j++)
                    for (int k = 0; k < a.Cols; k++)
                        result[i, j] += a[i, k] * b[k, j];

            return result;
        }

        /// <summary>
        /// Умножает матрицу на вектор (массив).
        /// </summary>
        public double[] MultiplyByVector(double[] vector)
        {
            if (Cols != vector.Length)
                throw new InvalidOperationException("Длина вектора должна быть равна числу столбцов матрицы.");

            double[] result = new double[Rows];

            for (int i = 0; i < Rows; i++)
                for (int j = 0; j < Cols; j++)
                    result[i] += this[i, j] * vector[j];

            return result;
        }
    }
}
