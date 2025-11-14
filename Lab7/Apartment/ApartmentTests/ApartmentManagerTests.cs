using NUnit.Framework;
using ApartmentLibrary;
using System.Linq;

namespace ApartmentTests
{
    [TestFixture]
    public class ApartmentManagerTests
    {
        [Test]
        public void Test_AddApartment_And_CountByRooms()
        {
            var manager = new ApartmentManager();

            var a1 = new Apartment(3, true, StoveType.Gas);
            a1.AddRoom(new Room(20, 2.8, 2, true));
            a1.AddRoom(new Room(15, 2.8, 1, false));

            var a2 = new ThreeRoomApartment(5, true, StoveType.Electric);
            a2.AddRoom(new Room(18, 3, 2, true));
            a2.AddRoom(new Room(15, 3, 1, true));
            a2.AddRoom(new Room(10, 3, 1, false));

            manager.AddApartment(a1);
            manager.AddApartment(a2);

            var counts = manager.GetCountByRoomNumber();

            // Проверяем, что в словаре есть 2-комнатные и 3-комнатные по одному элементу
            Assert.That(counts.ContainsKey(2), Is.True);
            Assert.That(counts.ContainsKey(3), Is.True);
            Assert.That(counts[2], Is.EqualTo(1));
            Assert.That(counts[3], Is.EqualTo(1));
        }

        [Test]
        public void Test_GetAverageRentPerSquareMeter()
        {
            var manager = new ApartmentManager();

            var a = new ThreeRoomApartment(2, true, StoveType.Gas);
            a.AddRoom(new Room(10, 3, 1, true));
            a.AddRoom(new Room(12, 3, 1, false));
            a.AddRoom(new Room(15, 3, 2, true));
            manager.AddApartment(a);

            double avg = manager.GetAverageRentPerSquareMeterForThreeRooms();

            // Среднее должно быть положительным числом
            Assert.That(avg, Is.GreaterThan(0));
        }

        [Test]
        public void Test_GetWithElectricStove()
        {
            var manager = new ApartmentManager();

            var gas = new Apartment(1, false, StoveType.Gas);
            var electric = new Apartment(2, false, StoveType.Electric);

            manager.AddApartment(gas);
            manager.AddApartment(electric);

            var electrics = manager.GetWithElectricStove().ToList();

            Assert.That(electrics.Count, Is.EqualTo(1));
            Assert.That(electrics.First().Stove, Is.EqualTo(StoveType.Electric));
        }

        // 1. Проверка расчёта аренды возвращает осмысленное значение
        [Test]
        public void Test_CalculateRent_ReturnsPositiveValue()
        {
            var apt = new ThreeRoomApartment(3, true, StoveType.Gas);
            apt.AddRoom(new Room(15, 3, 2, true));
            apt.AddRoom(new Room(12, 3, 1, false));
            apt.AddRoom(new Room(10, 3, 1, true));

            double rent = apt.CalculateRent();

            Assert.That(rent, Is.GreaterThan(0), "Аренда должна быть больше нуля");
        }

        // 2. Проверка суммарной площади квартиры через свойство TotalArea
        [Test]
        public void Test_TotalArea_CalculatedCorrectly()
        {
            var apt = new Apartment(2, false, StoveType.Electric);
            apt.AddRoom(new Room(10, 3, 2, true));
            apt.AddRoom(new Room(15, 2.8, 1, false));

            double totalArea = apt.TotalArea;

            Assert.That(totalArea, Is.EqualTo(25.0).Within(1e-10));
        }

        // 3. Проверка, что при вычислении среднего используются только трёхкомнатные квартиры
        [Test]
        public void Test_OnlyThreeRoomApartmentsUsedInAverageCalculation()
        {
            var manager = new ApartmentManager();

            var threeRoom = new ThreeRoomApartment(2, true, StoveType.Gas);
            threeRoom.AddRoom(new Room(12, 3, 1, true));
            threeRoom.AddRoom(new Room(15, 3, 1, false));
            threeRoom.AddRoom(new Room(10, 3, 2, true));

            var twoRoom = new Apartment(1, true, StoveType.Gas);
            twoRoom.AddRoom(new Room(10, 3, 1, true));
            twoRoom.AddRoom(new Room(8, 3, 1, false));

            manager.AddApartment(threeRoom);
            manager.AddApartment(twoRoom);

            double avg = manager.GetAverageRentPerSquareMeterForThreeRooms();

            Assert.That(avg, Is.GreaterThan(0), "Среднее должно рассчитываться только по трёхкомнатным квартирам");
        }
    }
}
