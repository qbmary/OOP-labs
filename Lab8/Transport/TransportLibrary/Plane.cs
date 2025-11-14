using System;

namespace TransportLibrary
{
    /// <summary>
    /// Класс, представляющий самолёт.
    /// </summary>
    /// <remarks>
    /// Реализует интерфейс <see cref="ITransport"/>.
    /// </remarks>
    public class Plane : ITransport
    {
        private double[] ticketPrices; // [эконом, бизнес, первый]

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
        /// Тип транспорта.
        /// </summary>
        public string TransportType => "Самолёт";

        /// <summary>
        /// Количество свободных мест.
        /// </summary>
        public int FreeSeats { get; }

        /// <summary>
        /// Создаёт экземпляр самолёта.
        /// </summary>
        /// <param name="flightNumber">Номер рейса.</param>
        /// <param name="departure">Пункт отправления.</param>
        /// <param name="destination">Пункт назначения.</param>
        /// <param name="ticketPrices">Массив цен на билеты (эконом, бизнес, первый).</param>
        /// <param name="freeSeats">Количество свободных мест.</param>
        public Plane(int flightNumber, string departure, string destination, double[] ticketPrices, int freeSeats)
        {
            FlightNumber = flightNumber;
            DeparturePoint = departure;
            DestinationPoint = destination;
            this.ticketPrices = ticketPrices;
            FreeSeats = freeSeats;
        }

        /// <summary>
        /// Индексатор для получения стоимости билета по типу места.
        /// </summary>
        /// <param name="type">Тип места (эконом, бизнес, первый).</param>
        /// <returns>Стоимость билета.</returns>
        public double this[string type]
        {
            get
            {
                return type.ToLower() switch
                {
                    "эконом" => ticketPrices.Length > 0 ? ticketPrices[0] : 0,
                    "бизнес" => ticketPrices.Length > 1 ? ticketPrices[1] : 0,
                    "первый" => ticketPrices.Length > 2 ? ticketPrices[2] : 0,
                    _ => 0
                };
            }
        }

        /// <summary>
        /// Возвращает информацию о самолёте.
        /// </summary>
        public string GetInfo()
        {
            return $"{TransportType} №{FlightNumber}: {DeparturePoint} → {DestinationPoint}, свободных мест: {FreeSeats}";
        }
    }
}
