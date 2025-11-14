using System;

namespace TransportLibrary
{
    /// <summary>
    /// Класс, представляющий автобус.
    /// </summary>
    /// <remarks>
    /// Наследует <see cref="GroundTransport"/> и переопределяет индексатор и свойства мест.
    /// </remarks>
    public class Bus : GroundTransport
    {
        private int softSeats;
        private int hardSeats;

        /// <summary>
        /// Создаёт экземпляр автобуса.
        /// </summary>
        /// <param name="flightNumber">Номер рейса.</param>
        /// <param name="departure">Пункт отправления.</param>
        /// <param name="destination">Пункт назначения.</param>
        /// <param name="ticketPrices">Массив цен на билеты (мягкий, жёсткий).</param>
        /// <param name="softSeats">Количество мягких мест.</param>
        /// <param name="hardSeats">Количество жёстких мест.</param>
        public Bus(int flightNumber, string departure, string destination, double[] ticketPrices, int softSeats, int hardSeats)
            : base(flightNumber, departure, destination, ticketPrices)
        {
            this.softSeats = softSeats;
            this.hardSeats = hardSeats;
            TransportType = "Автобус";
        }

        /// <summary>
        /// Количество свободных мест (мягкие + жёсткие).
        /// </summary>
        public override int FreeSeats => softSeats + hardSeats;

        /// <summary>
        /// Индексатор, возвращающий стоимость билета по типу сидения.
        /// </summary>
        /// <param name="type">Тип места: "мягкий" или "жесткий".</param>
        /// <returns>Стоимость билета.</returns>
        public override double this[string type]
        {
            get
            {
                return type.ToLower() switch
                {
                    "мягкий" => TicketPrices.Length > 0 ? TicketPrices[0] : 0,
                    "жесткий" => TicketPrices.Length > 1 ? TicketPrices[1] : 0,
                    _ => 0
                };
            }
        }

        /// <summary>
        /// Возвращает информацию об автобусе.
        /// </summary>
        /// <returns>Строка с данными о количестве мест и маршруте.</returns>
        public override string GetInfo()
        {
            return base.GetInfo() + $" (мягких: {softSeats}, жёстких: {hardSeats})";
        }
    }
}
