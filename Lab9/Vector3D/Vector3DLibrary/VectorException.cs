using System;

namespace Vector3DLibrary
{
    /// <summary>
    /// Исключение: попытка деления вектора на ноль.
    /// </summary>
    public class VectorDivisionByZeroException : Exception
    {
        /// <summary>
        /// Создаёт новое исключение при делении вектора на ноль.
        /// </summary>
        /// <param name="message">Сообщение об ошибке.</param>
        public VectorDivisionByZeroException(string message) : base(message) { }
    }

    /// <summary>
    /// Исключение: операция с нулевым вектором (например, нормализация).
    /// </summary>
    public class ZeroVectorException : Exception
    {
        /// <summary>
        /// Создаёт новое исключение при операции с нулевым вектором.
        /// </summary>
        /// <param name="message">Сообщение об ошибке.</param>
        public ZeroVectorException(string message) : base(message) { }
    }

    /// <summary>
    /// Исключение: попытка операции с неинициализированным (null) вектором.
    /// </summary>
    public class NullVectorException : Exception
    {
        /// <summary>
        /// Создаёт новое исключение при попытке работы с <see langword="null"/>-вектором.
        /// </summary>
        /// <param name="message">Сообщение об ошибке.</param>
        public NullVectorException(string message) : base(message) { }
    }
}
