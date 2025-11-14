using System;

namespace ApartmentLibrary
{
    /// <summary>
    /// Класс, описывающий отдельную комнату в квартире.
    /// </summary>
    public class Room
    {
        /// <summary>
        /// Площадь комнаты в квадратных метрах.
        /// </summary>
        public double Area { get; set; }

        /// <summary>
        /// Высота потолка в метрах.
        /// </summary>
        public double Height { get; set; }

        /// <summary>
        /// Количество окон в комнате.
        /// </summary>
        public int Windows { get; set; }

        /// <summary>
        /// Признак наличия мебели в комнате.
        /// </summary>
        public bool HasFurniture { get; set; }

        /// <summary>
        /// Создаёт новый экземпляр комнаты с заданными параметрами.
        /// </summary>
        /// <param name="area">Площадь комнаты (в м^2).</param>
        /// <param name="height">Высота потолка (в метрах).</param>
        /// <param name="windows">Количество окон.</param>
        /// <param name="hasFurniture">Есть ли мебель в комнате.</param>
        /// <exception cref="ArgumentException">
        /// Выбрасывается, если площадь или высота меньше либо равны нулю,
        /// или количество окон отрицательное.
        /// </exception>
        public Room(double area, double height, int windows, bool hasFurniture)
        {
            if (area <= 0 || height <= 0 || windows < 0)
                throw new ArgumentException("Некорректные параметры комнаты");

            Area = area;
            Height = height;
            Windows = windows;
            HasFurniture = hasFurniture;
        }

        /// <summary>
        /// Вычисляет объём комнаты в кубических метрах.
        /// </summary>
        /// <returns>Произведение площади на высоту (м^3).</returns>
        public double GetVolume() => Area * Height;
    }
}
