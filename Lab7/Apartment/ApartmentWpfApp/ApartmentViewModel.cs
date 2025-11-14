using System;
using ApartmentLibrary;

namespace ApartmentWpfApp
{
    /// <summary>
    /// Обёртка для отображения квартиры в интерфейсе.
    /// </summary>
    public class ApartmentViewModel
    {
        public Apartment Model { get; }

        public ApartmentViewModel(Apartment model)
        {
            Model = model ?? throw new ArgumentNullException(nameof(model));
        }

        public int Floor => Model.Floor;
        public int RoomsCount => Model.RoomCount;
        public double TotalArea => Model.TotalArea;
        public bool HasWashingMachine => Model.HasWashingMachine;
        public StoveType Stove => Model.Stove;

        public double Rent => Math.Round(Model.CalculateRent(), 2);
    }
}
