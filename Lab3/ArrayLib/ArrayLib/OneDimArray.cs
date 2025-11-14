namespace ArrayLib
{
    /// <summary>
    /// Класс, представляющий одномерный массив вещественных чисел
    /// </summary>
    public class OneDimArray
    {
        private double[] _data; // Внутреннее представление массива

        /// <summary>
        /// Возвращает количество элементов в массиве
        /// </summary>
        public int Length => _data.Length;

        /// <summary>
        /// Конструктор по умолчанию - создаёт пустой массив
        /// </summary>
        public OneDimArray()
        {
            _data = new double[0];
        }

        /// <summary>
        /// Конструктор с параметром - создаёт массив указанной длины
        /// </summary>
        public OneDimArray(int length)
        {
            _data = new double[length];
        }

        /// <summary>
        /// Индексатор для доступа к элементам массива
        /// </summary>
        public double this[int index]
        {
            get { return _data[index]; }
            set { _data[index] = value; }
        }

        /// <summary>
        /// Устанавливает значения массива из готового набора
        /// </summary>
        public void SetValues(double[] values)
        {
            if (values.Length != _data.Length)
                throw new ArgumentException("Размер входных данных не совпадает с размером массива");

            for (int i = 0; i < values.Length; i++)
                _data[i] = values[i];
        }

        /// <summary>
        /// Возвращает копию массива в виде строки
        /// </summary>
        public override string ToString()
        {
            return string.Join(" ", _data);
        }

        /// <summary>
        /// Возвращает сумму элементов массива по указанным индексам
        /// Если индексы не указаны, возвращает сумму всех элементов
        /// </summary>
        public double Sum(params int[] indices)
        {
            if (indices.Length == 0)
            {
                return _data.Sum();
            }
            else
            {
                double sum = 0;
                foreach (int idx in indices)
                {
                    if (idx >= 0 && idx < _data.Length)
                        sum += _data[idx];
                    else
                        throw new IndexOutOfRangeException($"Индекс {idx} вне диапазона массива");
                }
                return sum;
            }
        }

        /// <summary>
        /// Оператор сложения двух массивов: второй массив добавляется в конец первого
        /// </summary>
        public static OneDimArray operator +(OneDimArray first, OneDimArray second)
        {
            int newLength = first.Length + second.Length;
            OneDimArray result = new OneDimArray(newLength);

            for (int i = 0; i < first.Length; i++)
                result[i] = first[i];

            for (int i = 0; i < second.Length; i++)
                result[i + first.Length] = second[i];

            return result;
        }

        /// <summary>
        /// Оператор вычитания: удаляет элементы по заданным индексам
        /// </summary>
        public static OneDimArray operator -(OneDimArray source, int[] indices)
        {
            var uniqueIndices = indices.Distinct().OrderBy(i => i).ToArray();

            foreach (int idx in uniqueIndices)
            {
                if (idx < 0 || idx >= source.Length)
                    throw new IndexOutOfRangeException($"Индекс {idx} вне диапазона массива");
            }

            OneDimArray result = new OneDimArray(source.Length - uniqueIndices.Length);

            int resultPos = 0;
            for (int i = 0; i < source.Length; i++)
            {
                if (!uniqueIndices.Contains(i))
                {
                    result[resultPos] = source[i];
                    resultPos++;
                }
            }

            return result;
        }

        /// <summary>
        /// Оператор увеличения массива на 2: дублирует все элементы
        /// </summary>
        public static OneDimArray operator *(OneDimArray source, int factor)
        {
            if (factor != 2)
                throw new ArgumentException("Этот оператор поддерживает только умножение на 2");

            OneDimArray result = new OneDimArray(source.Length * factor);

            for (int i = 0; i < source.Length; i++)
            {
                result[i] = source[i];
                result[i + source.Length] = source[i];
            }

            return result;
        }

        /// <summary>
        /// Оператор проверки истинности: true, если есть ненулевой элемент
        /// </summary>
        public static bool operator true(OneDimArray array)
        {
            return array._data.Any(x => x != 0);
        }

        /// <summary>
        /// Оператор проверки ложности: true, если все элементы равны нулю
        /// </summary>
        public static bool operator false(OneDimArray array)
        {
            return array._data.All(x => x == 0);
        }

        /// <summary>
        /// Проверяет, есть ли хотя бы один ненулевой элемент
        /// </summary>
        public bool HasNonZeroElements()
        {
            return _data.Any(x => x != 0);
        }
    }
}
