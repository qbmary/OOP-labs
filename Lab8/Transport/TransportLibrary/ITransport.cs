namespace TransportLibrary
{
    /// <summary>
    /// Интерфейс, описывающий общий функционал транспорта.
    /// </summary>
    public interface ITransport
    {
        /// <summary>
        /// Пункт отправления.
        /// </summary>
        string DeparturePoint { get; }

        /// <summary>
        /// Пункт назначения.
        /// </summary>
        string DestinationPoint { get; }

        /// <summary>
        /// Тип транспорта.
        /// </summary>
        string TransportType { get; }

        /// <summary>
        /// Количество свободных мест.
        /// </summary>
        int FreeSeats { get; }

        /// <summary>
        /// Индексатор для получения стоимости билета по типу.
        /// </summary>
        /// <param name="type">Тип билета (например, "эконом", "бизнес", "люкс").</param>
        /// <returns>Стоимость билета указанного типа.</returns>
        double this[string type] { get; }

        /// <summary>
        /// Метод для получения текстовой информации о транспорте.
        /// </summary>
        /// <returns>Описание рейса.</returns>
        string GetInfo();
    }
}
