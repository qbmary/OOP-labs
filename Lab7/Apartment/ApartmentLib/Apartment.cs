using System;
using System.Collections.Generic;
using System.Linq;

namespace ApartmentLibrary
{
    /// <summary>
    /// Перечисление, описывающее тип кухонной плиты.
    /// </summary>
    public enum StoveType
    {
        /// <summary>
        /// Газовая плита.
        /// </summary>
        Gas,

        /// <summary>
        /// Электрическая плита.
        /// </summary>
        Electric
    }

    /// <summary>
    /// Базовый класс, представляющий квартиру.
    /// </summary>
    public class Apartment
    {
        /// <summary>
        /// Этаж, на котором расположена квартира.
        /// </summary>
        public int Floor { get; set; }

        /// <summary>
        /// Список комнат, входящих в квартиру.
        /// </summary>
        public List<Room> Rooms { get; set; } = new List<Room>();

        /// <summary>
        /// Признак наличия стиральной машины.
        /// </summary>
        public bool HasWashingMachine { get; set; }

        /// <summary>
        /// Тип кухонной плиты (газовая или электрическая).
        /// </summary>
        public StoveType Stove { get; set; }

        /// <summary>
        /// Создаёт новый объект квартиры с заданными параметрами.
        /// </summary>
        /// <param name="floor">Этаж квартиры (должен быть больше нуля).</param>
        /// <param name="hasWashingMachine">Есть ли стиральная машина.</param>
        /// <param name="stove">Тип кухонной плиты.</param>
        /// <exception cref="ArgumentException">Выбрасывается, если этаж меньше или равен нулю.</exception>
        public Apartment(int floor, bool hasWashingMachine, StoveType stove)
        {
            if (floor <= 0)
                throw new ArgumentException("Этаж должен быть положительным");

            Floor = floor;
            HasWashingMachine = hasWashingMachine;
            Stove = stove;
        }

        /// <summary>
        /// Добавляет комнату в список комнат квартиры.
        /// </summary>
        /// <param name="room">Комната, которую нужно добавить.</param>
        public void AddRoom(Room room)
        {
            Rooms.Add(room);
        }

        /// <summary>
        /// Возвращает количество комнат в квартире.
        /// </summary>
        public int RoomCount => Rooms.Count;

        /// <summary>
        /// Возвращает суммарную площадь всех комнат квартиры.
        /// </summary>
        public double TotalArea => Rooms.Sum(r => r.Area);

        /// <summary>
        /// Рассчитывает стоимость аренды квартиры.
        /// </summary>
        /// <remarks>
        /// Базовая стоимость каждой комнаты вычисляется как:
        /// <c>объём комнаты * 100</c>.
        /// Затем итоговая сумма умножается на коэффициент, зависящий от этажа:
        /// <c>(1.0 + Floor * 0.05)</c>.
        /// </remarks>
        /// <returns>Стоимость аренды квартиры в денежных единицах.</returns>
        public virtual double CalculateRent()
        {
            double baseSum = Rooms.Sum(r => r.GetVolume() * 100);
            return baseSum * (1.0 + Floor * 0.05);
        }
    }
}
