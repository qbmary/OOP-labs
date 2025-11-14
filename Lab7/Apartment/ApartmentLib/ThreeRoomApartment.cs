using ApartmentLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApartmentLibrary
{
    /// <summary>
    /// Класс, представляющий трёхкомнатную квартиру.
    /// </summary>
    public class ThreeRoomApartment : Apartment
    {
        /// <summary>
        /// Создаёт объект трёхкомнатной квартиры.
        /// </summary>
        /// <param name="floor">Этаж квартиры.</param>
        /// <param name="hasWashingMachine">Есть ли стиральная машина.</param>
        /// <param name="stove">Тип кухонной плиты.</param>
        public ThreeRoomApartment(int floor, bool hasWashingMachine, StoveType stove)
            : base(floor, hasWashingMachine, stove)
        {
        }

        /// <summary>
        /// Переопределяет расчёт аренды для трёхкомнатных квартир.
        /// </summary>
        /// <remarks>
        /// Если в квартире есть стиральная машина, к стоимости применяется надбавка 10%.
        /// </remarks>
        /// <returns>Общая стоимость аренды квартиры.</returns>
        public override double CalculateRent()
        {
            double rent = base.CalculateRent();

            if (HasWashingMachine)
                rent *= 1.1;

            return rent;
        }

        /// <summary>
        /// Вычисляет стоимость аренды одного квадратного метра площади квартиры.
        /// </summary>
        /// <returns>Арендная плата за 1 м².</returns>
        public double GetRentPerSquareMeter() => CalculateRent() / TotalArea;
    }
}
