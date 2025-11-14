using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using ApartmentLibrary;

namespace ApartmentWpfApp
{
    public partial class MainWindow : Window
    {
        private ApartmentManager manager = new ApartmentManager();
        private ObservableCollection<ApartmentViewModel> apartments = new ObservableCollection<ApartmentViewModel>();
        private List<Room> currentRooms = new List<Room>();

        public MainWindow()
        {
            InitializeComponent();

            cmbStove.ItemsSource = Enum.GetValues(typeof(StoveType));
            cmbStove.SelectedIndex = 0;
            dgApartments.ItemsSource = apartments;

            btnAddRoom.Click += BtnAddRoom_Click;
            btnCreateApartment.Click += BtnCreateApartment_Click;
            btnClearInputs.Click += BtnClearInputs_Click;
            btnRemoveApartment.Click += BtnRemoveApartment_Click;
            btnShowElectric.Click += BtnShowElectric_Click;
            btnCountByRooms.Click += BtnCountByRooms_Click;
            btnAverage3.Click += BtnAverage3_Click;
        }

        private void BtnAddRoom_Click(object sender, RoutedEventArgs e)
        {
            if (!double.TryParse(txtArea.Text, out double area) || area <= 0)
            {
                MessageBox.Show("Введите корректную площадь.");
                return;
            }

            if (!double.TryParse(txtHeight.Text, out double height) || height <= 0)
            {
                MessageBox.Show("Введите корректную высоту.");
                return;
            }

            if (!int.TryParse(txtWindows.Text, out int windows) || windows < 0)
            {
                MessageBox.Show("Введите корректное число окон.");
                return;
            }

            bool furniture = chkFurniture.IsChecked == true;
            var room = new Room(area, height, windows, furniture);
            currentRooms.Add(room);
            lbRooms.Items.Add($"Пл: {area}м², h: {height}м, окна: {windows}, меб.: {(furniture ? "да" : "нет")}");
        }

        private void BtnCreateApartment_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(txtFloor.Text, out int floor) || floor <= 0)
            {
                MessageBox.Show("Введите корректный этаж.");
                return;
            }

            if (currentRooms.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы одну комнату.");
                return;
            }

            bool washing = chkWashing.IsChecked == true;
            var stove = (StoveType)cmbStove.SelectedItem;

            Apartment apt = currentRooms.Count == 3
                ? new ThreeRoomApartment(floor, washing, stove)
                : new Apartment(floor, washing, stove);

            foreach (var r in currentRooms)
                apt.AddRoom(r);

            manager.AddApartment(apt);
            apartments.Add(new ApartmentViewModel(apt));

            currentRooms.Clear();
            lbRooms.Items.Clear();
            txtResult.Text = "Квартира добавлена.";
        }

        private void BtnClearInputs_Click(object sender, RoutedEventArgs e)
        {
            currentRooms.Clear();
            lbRooms.Items.Clear();
            txtArea.Text = "10";
            txtHeight.Text = "3";
            txtWindows.Text = "1";
            chkFurniture.IsChecked = false;
            txtFloor.Text = "1";
            chkWashing.IsChecked = false;
            cmbStove.SelectedIndex = 0;
            txtResult.Text = "Ввод очищен.";
        }

        private void BtnRemoveApartment_Click(object sender, RoutedEventArgs e)
        {
            if (dgApartments.SelectedItem is ApartmentViewModel vm)
            {
                manager.RemoveApartment(vm.Model);
                apartments.Remove(vm);
                txtResult.Text = "Квартира удалена.";
            }
            else
            {
                MessageBox.Show("Выберите квартиру в таблице.");
            }
        }

        private void BtnShowElectric_Click(object sender, RoutedEventArgs e)
        {
            var electrics = manager.GetWithElectricStove().ToList();
            txtResult.Text = electrics.Any()
                ? string.Join("\n", electrics.Select(a => $"Этаж {a.Floor}, {a.RoomCount} комн., {a.TotalArea} м²"))
                : "Квартир с электрическими плитами нет.";
        }

        private void BtnCountByRooms_Click(object sender, RoutedEventArgs e)
        {
            var dict = manager.GetCountByRoomNumber();
            txtResult.Text = "Количество квартир по комнатам:\n" +
                             string.Join("\n", dict.Select(kv => $"{kv.Key}-комн.: {kv.Value}"));
        }

        private void BtnAverage3_Click(object sender, RoutedEventArgs e)
        {
            double avg = manager.GetAverageRentPerSquareMeterForThreeRooms();
            txtResult.Text = avg > 0
                ? $"Средняя аренда 1 м² для 3-комн.: {Math.Round(avg, 2)}"
                : "Трёхкомнатных квартир нет.";
        }
    }
}
