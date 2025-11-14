using System;
using System.Collections.Generic;
using System.Linq;

namespace TicketLibrary
{
    /// <summary>
    /// Перечисление типов мест в театре.
    /// </summary>
    public enum TicketType
    {
        /// <summary>
        /// Партер.
        /// </summary>
        Parter,

        /// <summary>
        /// Лоджия.
        /// </summary>
        Lodge,

        /// <summary>
        /// Балкон.
        /// </summary>
        Balcony
    }

    /// <summary>
    /// Класс, описывающий продажу билетов.
    /// </summary>
    public class TicketSale
    {
        /// <summary>
        /// Дата продажи.
        /// </summary>
        public DateTime Date { get; set; }

        /// <summary>
        /// Тип места, на которое был продан билет.
        /// </summary>
        public TicketType Type { get; set; }

        /// <summary>
        /// Количество проданных билетов.
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Конструктор класса <see cref="TicketSale"/>.
        /// </summary>
        /// <param name="date">Дата продажи.</param>
        /// <param name="type">Тип билета (Партер, Лоджия, Балкон).</param>
        /// <param name="quantity">Количество проданных билетов.</param>
        public TicketSale(DateTime date, TicketType type, int quantity)
        {
            Date = date;
            Type = type;
            Quantity = quantity;
        }
    }

    /// <summary>
    /// Менеджер для управления продажами билетов.
    /// </summary>
    public class TicketManager
    {
        private readonly List<TicketSale> sales = new List<TicketSale>();

        /// <summary>
        /// Добавляет новую продажу билетов в список.
        /// </summary>
        /// <param name="date">Дата продажи.</param>
        /// <param name="type">Тип билета.</param>
        /// <param name="quantity">Количество проданных билетов.</param>
        /// <exception cref="ArgumentException">Выбрасывается, если количество отрицательное.</exception>
        public void AddTicketSale(DateTime date, TicketType type, int quantity)
        {
            if (quantity < 0)
                throw new ArgumentException("Количество билетов не может быть отрицательным");

            sales.Add(new TicketSale(date, type, quantity));
        }

        /// <summary>
        /// Удаляет продажу по указанному индексу.
        /// </summary>
        /// <param name="index">Индекс продажи в списке.</param>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если индекс некорректен.</exception>
        public void RemoveSale(int index)
        {
            if (index < 0 || index >= sales.Count)
                throw new ArgumentOutOfRangeException(nameof(index), "Неверный индекс для удаления");

            sales.RemoveAt(index);
        }

        /// <summary>
        /// Возвращает все продажи.
        /// </summary>
        /// <returns>Коллекция всех продаж.</returns>
        public IEnumerable<TicketSale> GetAllSales() => sales;

        /// <summary>
        /// Возвращает количество проданных билетов на указанный день.
        /// </summary>
        /// <param name="day">Дата, за которую нужно посчитать продажи.</param>
        /// <returns>Количество проданных билетов за день.</returns>
        public int GetTicketsSoldOnDay(DateTime day)
        {
            return sales
                .Where(s => s.Date.Date == day.Date)
                .Sum(s => s.Quantity);
        }

        /// <summary>
        /// Вычисляет среднее количество проданных билетов по типам мест за указанный период.
        /// </summary>
        /// <param name="start">Начальная дата периода.</param>
        /// <param name="end">Конечная дата периода.</param>
        /// <returns>
        /// Словарь, где ключ — тип билета, а значение — среднее количество проданных билетов.
        /// </returns>
        public Dictionary<TicketType, double> GetAverageTicketsByType(DateTime start, DateTime end)
        {
            var result = new Dictionary<TicketType, double>();
            int totalDays = (end.Date - start.Date).Days + 1; // Количество дней в периоде

            foreach (TicketType type in Enum.GetValues(typeof(TicketType)))
            {
                double totalTickets = sales
                    .Where(s => s.Type == type && s.Date >= start && s.Date <= end)
                    .Sum(s => s.Quantity);

                result[type] = totalDays > 0 ? totalTickets / totalDays : 0;
            }

            return result;
        }

        /// <summary>
        /// Находит день с минимальным количеством проданных билетов за указанный период.
        /// </summary>
        /// <param name="start">Начальная дата периода.</param>
        /// <param name="end">Конечная дата периода.</param>
        /// <returns>
        /// Дата с минимальными продажами или <see langword="null"/>, если данных нет.
        /// </returns>
        public DateTime? GetDayWithMinSales(DateTime start, DateTime end)
        {
            var grouped = sales
                .Where(s => s.Date >= start && s.Date <= end)
                .GroupBy(s => s.Date)
                .Select(g => new { Date = g.Key, Total = g.Sum(x => x.Quantity) })
                .ToList();

            if (!grouped.Any())
                return null;

            return grouped.OrderBy(g => g.Total).First().Date;
        }
    }
}
