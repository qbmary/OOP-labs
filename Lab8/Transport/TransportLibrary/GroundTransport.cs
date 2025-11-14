using System;

namespace TransportLibrary
{
    /// <summary>
    /// Абстрактный класс, представляющий наземный транспорт.
    /// </summary>
    /// <remarks>
    /// Содержит общие свойства и методы для автобусов и поездов.
    /// Реализует интерфейс <see cref="ITransport"/>.
    /// </remarks>
    public abstract class GroundTransport : ITransport
    {
        /// <summary>
        /// Массив цен на билеты для разных типов мест.
        /// </summary>
        protected double[] TicketPrices;

        /// <summary>
        /// Номер рейса.
        /// </summary>
        public int FlightNumber { get; }

        /// <summary>
        /// Пункт отправления.
        /// </summary>
        public string DeparturePoint { get; }

        /// <summary>
        /// Пункт назначения.
        /// </summary>
        public string DestinationPoint { get; }

        /// <summary>
        /// Количество свободных мест.
        /// </summary>
        public abstract int FreeSeats { get; }

        /// <summary>
        /// Тип транспорта (например, автобус, поезд).
        /// </summary>
        public string TransportType { get; protected set; } = "Неизвестный транспорт";

        /// <summary>
        /// Конструктор класса наземного транспорта.
        /// </summary>
        /// <param name="flightNumber">Номер рейса.</param>
        /// <param name="departure">Пункт отправления.</param>
        /// <param name="destination">Пункт назначения.</param>
        /// <param name="ticketPrices">Массив цен на билеты.</param>
        protected GroundTransport(int flightNumber, string departure, string destination, double[] ticketPrices)
        {
            FlightNumber = flightNumber;
            DeparturePoint = departure;
            DestinationPoint = destination;
            TicketPrices = ticketPrices;
        }

        /// <summary>
        /// Индексатор для получения стоимости билета по типу.
        /// </summary>
        /// <param name="type">Тип билета (например, "обычный").</param>
        /// <returns>Стоимость билета указанного типа.</returns>
        public virtual double this[string type]
        {
            get
            {
                return type.ToLower() switch
                {
                    "обычный" => TicketPrices.Length > 0 ? TicketPrices[0] : 0,
                    _ => 0
                };
            }
        }

        /// <summary>
        /// Возвращает информацию о транспорте.
        /// </summary>
        /// <returns>Строка с краткой информацией о транспорте.</returns>
        public virtual string GetInfo()
        {
            return $"{TransportType} №{FlightNumber}: {DeparturePoint} → {DestinationPoint}, свободных мест: {FreeSeats}";
        }
    }
}
