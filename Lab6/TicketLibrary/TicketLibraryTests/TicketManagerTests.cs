using NUnit.Framework;
using System;
using TicketLibrary;

namespace TicketSalesTests
{
    [TestFixture]
    public class TicketManagerTests
    {
        private TicketManager manager;

        [SetUp]
        public void Setup()
        {
            manager = new TicketManager();
        }

        // 1. Добавление одной продажи
        [Test]
        public void AddTicketSale_SingleSale_CountIncreases()
        {
            manager.AddTicketSale(DateTime.Today, TicketType.Parter, 10);
            var sold = manager.GetTicketsSoldOnDay(DateTime.Today);
            Assert.That(sold, Is.EqualTo(10));
        }

        // 2. Добавление нескольких продаж в один день
        [Test]
        public void AddTicketSale_MultipleSales_CountCorrect()
        {
            manager.AddTicketSale(DateTime.Today, TicketType.Parter, 5);
            manager.AddTicketSale(DateTime.Today, TicketType.Lodge, 3);
            var sold = manager.GetTicketsSoldOnDay(DateTime.Today);
            Assert.That(sold, Is.EqualTo(8));
        }

        // 3. Удаление продажи по индексу
        [Test]
        public void RemoveSale_ExistingSale_CountDecreases()
        {
            manager.AddTicketSale(DateTime.Today, TicketType.Balcony, 7);
            // Удаляем первую запись (индекс 0)
            manager.RemoveSale(0);
            var sold = manager.GetTicketsSoldOnDay(DateTime.Today);
            Assert.That(sold, Is.EqualTo(0));
        }

        // 4. Удаление по несуществующему индексу – исключение
        [Test]
        public void RemoveSale_InvalidIndex_ThrowsException()
        {
            manager.AddTicketSale(DateTime.Today, TicketType.Parter, 4);
            // Индекс 1 не существует
            Assert.Throws<ArgumentOutOfRangeException>(() => manager.RemoveSale(1));
        }

        // 5. Продажи за день без продаж
        [Test]
        public void GetTicketsSoldOnDay_NoSales_ReturnsZero()
        {
            var sold = manager.GetTicketsSoldOnDay(DateTime.Today);
            Assert.That(sold, Is.EqualTo(0));
        }

        // 6. Средние продажи по типам
        [Test]
        public void GetAverageTicketsByType_ReturnsCorrectAverages()
        {
            manager.AddTicketSale(new DateTime(2025, 10, 1), TicketType.Parter, 5);
            manager.AddTicketSale(new DateTime(2025, 10, 1), TicketType.Lodge, 3);
            manager.AddTicketSale(new DateTime(2025, 10, 2), TicketType.Parter, 7);
            manager.AddTicketSale(new DateTime(2025, 10, 2), TicketType.Balcony, 2);

            var averages = manager.GetAverageTicketsByType(new DateTime(2025, 10, 1), new DateTime(2025, 10, 2));
            Assert.That(averages[TicketType.Parter], Is.EqualTo(6));
            Assert.That(averages[TicketType.Lodge], Is.EqualTo(1.5));
            Assert.That(averages[TicketType.Balcony], Is.EqualTo(1));
        }

        // 7. День с минимальными продажами
        [Test]
        public void GetDayWithMinSales_ReturnsCorrectDay()
        {
            manager.AddTicketSale(new DateTime(2025, 10, 1), TicketType.Parter, 5);
            manager.AddTicketSale(new DateTime(2025, 10, 2), TicketType.Parter, 2);
            manager.AddTicketSale(new DateTime(2025, 10, 3), TicketType.Lodge, 8);

            var minDay = manager.GetDayWithMinSales(new DateTime(2025, 10, 1), new DateTime(2025, 10, 3));
            Assert.That(minDay, Is.EqualTo(new DateTime(2025, 10, 2)));
        }

        // 8. Продажа на будущую дату
        [Test]
        public void AddTicketSale_FutureDate_CountCorrect()
        {
            var future = DateTime.Today.AddDays(5);
            manager.AddTicketSale(future, TicketType.Balcony, 10);
            Assert.That(manager.GetTicketsSoldOnDay(future), Is.EqualTo(10));
        }

        // 9. Продажа на прошлую дату
        [Test]
        public void AddTicketSale_PastDate_CountCorrect()
        {
            var past = DateTime.Today.AddDays(-3);
            manager.AddTicketSale(past, TicketType.Lodge, 6);
            Assert.That(manager.GetTicketsSoldOnDay(past), Is.EqualTo(6));
        }

        // 10. Удаление по индексу, которого нет – исключение
        [Test]
        public void RemoveSale_NonExistentIndex_ThrowsException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => manager.RemoveSale(0));
        }

        // 11. Средние продажи за период без продаж
        [Test]
        public void GetAverageTicketsByType_NoSales_ReturnsZero()
        {
            var averages = manager.GetAverageTicketsByType(DateTime.Today, DateTime.Today.AddDays(5));
            Assert.That(averages[TicketType.Parter], Is.EqualTo(0));
            Assert.That(averages[TicketType.Lodge], Is.EqualTo(0));
            Assert.That(averages[TicketType.Balcony], Is.EqualTo(0));
        }

        // 12. Минимальный день за период без продаж
        [Test]
        public void GetDayWithMinSales_NoSales_ReturnsNull()
        {
            var minDay = manager.GetDayWithMinSales(DateTime.Today, DateTime.Today.AddDays(5));
            Assert.That(minDay, Is.Null);
        }

        // 13. Добавление отрицательного количества – исключение
        [Test]
        public void AddTicketSale_NegativeQuantity_ThrowsException()
        {
            Assert.Throws<ArgumentException>(() =>
                manager.AddTicketSale(DateTime.Today, TicketType.Parter, -5));
        }

        // 14. Комбинированные продажи
        [Test]
        public void AddMultipleSalesAndCheckTotals()
        {
            manager.AddTicketSale(DateTime.Today, TicketType.Parter, 2);
            manager.AddTicketSale(DateTime.Today, TicketType.Lodge, 3);
            manager.AddTicketSale(DateTime.Today, TicketType.Balcony, 1);
            Assert.That(manager.GetTicketsSoldOnDay(DateTime.Today), Is.EqualTo(6));
        }

        // 15. Продажи на один и тот же день разными типами
        [Test]
        public void AddSalesDifferentTypes_SameDay()
        {
            manager.AddTicketSale(DateTime.Today, TicketType.Parter, 4);
            manager.AddTicketSale(DateTime.Today, TicketType.Balcony, 6);
            Assert.That(manager.GetTicketsSoldOnDay(DateTime.Today), Is.EqualTo(10));
        }
    }
}
