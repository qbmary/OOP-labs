using System;
using System.Collections.Generic;
using System.Linq;

namespace ApartmentLibrary
{
    /// <summary>
    /// Класс для управления коллекцией квартир.
    /// </summary>
    public class ApartmentManager
    {
        private List<Apartment> apartments = new List<Apartment>();

        /// <summary>
        /// Добавить квартиру.
        /// </summary>
        public void AddApartment(Apartment apartment)
        {
            apartments.Add(apartment);
        }

        /// <summary>
        /// Удалить квартиру
        /// </summary>
        /// <param name="apartment"></param>
        /// <returns></returns>
        public bool RemoveApartment(Apartment apartment)
        {
            return apartments.Remove(apartment);
        }


        /// <summary>
        /// Получить все квартиры.
        /// </summary>
        public IEnumerable<Apartment> GetAll() => apartments;

        /// <summary>
        /// Средняя стоимость аренды 1 м^2 для трёхкомнатных квартир.
        /// </summary>
        public double GetAverageRentPerSquareMeterForThreeRooms()
        {
            var threeRooms = apartments
                .OfType<ThreeRoomApartment>()
                .Where(a => a.RoomCount == 3)
                .ToList();

            if (!threeRooms.Any()) return 0;

            return threeRooms.Average(a => a.GetRentPerSquareMeter());
        }

        /// <summary>
        /// Количество квартир по числу комнат.
        /// </summary>
        public Dictionary<int, int> GetCountByRoomNumber()
        {
            return apartments
                .GroupBy(a => a.RoomCount)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        /// <summary>
        /// Получить квартиры с электрической плитой.
        /// </summary>
        public IEnumerable<Apartment> GetWithElectricStove()
        {
            return apartments.Where(a => a.Stove == StoveType.Electric);
        }
    }
}
