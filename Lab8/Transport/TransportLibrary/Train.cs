using System;
using System.Linq;

namespace TransportLibrary
{
    /// <summary>
    /// Класс, представляющий поезд.
    /// </summary>
    /// <remarks>
    /// Наследует <see cref="GroundTransport"/> и реализует дополнительные категории мест.
    /// </remarks>
    public class Train : GroundTransport
    {
        private int[] wagonSeats; // [люкс, купейный, плацкартный, общий]

        /// <summary>
        /// Создаёт экземпляр поезда.
        /// </summary>
        /// <param name="flightNumber">Номер рейса.</param>
        /// <param name="departure">Пункт отправления.</param>
        /// <param name="destination">Пункт назначения.</param>
        /// <param name="ticketPrices">Массив цен по типам мест (люкс, купейный, плацкартный, общий).</param>
        /// <param name="wagonSeats">Массив количества свободных мест по каждому типу вагонов.</param>
        public Train(int flightNumber, string departure, string destination, double[] ticketPrices, int[] wagonSeats)
            : base(flightNumber, departure, destination, ticketPrices)
        {
            this.wagonSeats = wagonSeats;
            TransportType = "Поезд";
        }

        /// <summary>
        /// Общее количество свободных мест.
        /// </summary>
        public override int FreeSeats => wagonSeats.Sum();

        /// <summary>
        /// Индексатор для получения стоимости билета по типу вагона.
        /// </summary>
        public override double this[string type]
        {
            get
            {
                return type.ToLower() switch
                {
                    "люкс" => TicketPrices.Length > 0 ? TicketPrices[0] : 0,
                    "купейный" => TicketPrices.Length > 1 ? TicketPrices[1] : 0,
                    "плацкартный" => TicketPrices.Length > 2 ? TicketPrices[2] : 0,
                    "общий" => TicketPrices.Length > 3 ? TicketPrices[3] : 0,
                    _ => 0
                };
            }
        }

        /// <summary>
        /// Возвращает информацию о поезде и распределении мест по типам вагонов.
        /// </summary>
        public override string GetInfo()
        {
            return base.GetInfo() + $" (мест по вагонам: {string.Join(", ", wagonSeats)})";
        }
    }
}
