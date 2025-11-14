using NUnit.Framework;
using TransportLibrary;

namespace TransportTests
{
    /// <summary>
    /// Набор модульных тестов для классов библиотеки TransportLibrary.
    /// </summary>
    public class TransportUnitTests
    {
        [Test]
        public void Bus_GetInfo_ReturnsCorrectFormat()
        {
            var bus = new Bus(123, "Москва", "Питер", new double[] { 100, 150 }, 20, 30);
            StringAssert.Contains("Автобус", bus.GetInfo());
            StringAssert.Contains("Москва", bus.GetInfo());
            StringAssert.Contains("Питер", bus.GetInfo());
        }

        [Test]
        public void Bus_FreeSeats_ReturnsSumOfSoftAndHard()
        {
            var bus = new Bus(1, "A", "B", new double[] { 100, 200 }, 5, 7);
            Assert.That(bus.FreeSeats, Is.EqualTo(12));
        }

        [Test]
        public void Bus_Indexer_ReturnsCorrectPriceForTypes()
        {
            var bus = new Bus(1, "A", "B", new double[] { 100, 200 }, 5, 7);
            Assert.That(bus["мягкий"], Is.EqualTo(100));
            Assert.That(bus["жесткий"], Is.EqualTo(200));
        }

        [Test]
        public void Train_FreeSeats_CalculatesSumOfAllWagons()
        {
            var train = new Train(202, "Казань", "Москва", new double[] { 2000, 1500, 1000, 700 }, new int[] { 5, 10, 20, 15 });
            Assert.That(train.FreeSeats, Is.EqualTo(50));
        }

        [Test]
        public void Train_Indexer_ReturnsCorrectPrices()
        {
            var train = new Train(1, "X", "Y", new double[] { 2000, 1500, 1000, 700 }, new int[] { 1, 2, 3, 4 });
            Assert.Multiple(() =>
            {
                Assert.That(train["люкс"], Is.EqualTo(2000));
                Assert.That(train["купейный"], Is.EqualTo(1500));
                Assert.That(train["плацкартный"], Is.EqualTo(1000));
                Assert.That(train["общий"], Is.EqualTo(700));
            });
        }

        [Test]
        public void Plane_Indexer_ReturnsCorrectPrice()
        {
            var plane = new Plane(303, "СПб", "Париж", new double[] { 250, 280, 350 }, 15);
            Assert.That(plane["бизнес"], Is.EqualTo(280));
        }

        [Test]
        public void Plane_FreeSeats_PropertyWorks()
        {
            var plane = new Plane(1, "A", "B", new double[] { 100, 200, 300 }, 42);
            Assert.That(plane.FreeSeats, Is.EqualTo(42));
        }

        [Test]
        public void Plane_GetInfo_ReturnsStringWithAllFields()
        {
            var plane = new Plane(777, "Москва", "Лондон", new double[] { 250, 400, 600 }, 50);
            var info = plane.GetInfo();
            StringAssert.Contains("Москва", info);
            StringAssert.Contains("Лондон", info);
            StringAssert.Contains("Самолёт", info);
        }

        [Test]
        public void GroundTransport_Indexer_DefaultReturnsZeroForUnknownType()
        {
            var bus = new Bus(1, "A", "B", new double[] { 100, 200 }, 5, 5);
            Assert.That(bus["VIP"], Is.EqualTo(0));
        }

        [Test]
        public void ITransport_GetInfo_ReturnsExpectedStringForBus()
        {
            ITransport t = new Bus(10, "City1", "City2", new double[] { 80, 120 }, 2, 3);
            var result = t.GetInfo();
            StringAssert.Contains("City1", result);
            StringAssert.Contains("City2", result);
        }
    }
}
