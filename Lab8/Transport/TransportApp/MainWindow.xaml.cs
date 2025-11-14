using Microsoft.Win32;
using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using TransportLibrary;
using Microsoft.VisualBasic;

namespace TransportApp
{
    public class TransportViewModel
    {
        public ITransport Transport { get; }

        public TransportViewModel(ITransport transport)
        {
            Transport = transport;
        }

        public string TransportType => Transport.TransportType;
        public int FlightNumber => (int)(Transport.GetType().GetProperty("FlightNumber")?.GetValue(Transport) ?? 0);
        public string Departure => Transport.DeparturePoint;
        public string Destination => Transport.DestinationPoint;
        public int FreeSeats => Transport.FreeSeats;
        public string Info => Transport.GetInfo();

        public string PricesString
        {
            get
            {
                var cats = new[] { "эконом", "бизнес", "первый", "мягкий", "жесткий", "люкс", "купейный", "плацкартный", "общий" };
                var sb = new StringBuilder();
                foreach (var c in cats)
                {
                    try
                    {
                        var price = Transport[c];
                        if (price > 0)
                        {
                            if (sb.Length > 0) sb.Append(", ");
                            sb.Append($"{c}:{price}");
                        }
                    }
                    catch { }
                }
                return sb.Length > 0 ? sb.ToString() : "(нет данных)";
            }
        }
    }

    public partial class MainWindow : Window
    {
        private readonly ObservableCollection<TransportViewModel> transports = new();
        private string currentFilePath = string.Empty;

        public MainWindow()
        {
            InitializeComponent();
            dgTransports.ItemsSource = transports;
        }

        // ===== Загрузка из файла =====
        private void BtnLoad_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog
            {
                Title = "Выберите файл",
                Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*"
            };

            if (dlg.ShowDialog() == true)
            {
                currentFilePath = dlg.FileName;
                LoadFromFile(currentFilePath);
            }
        }

        private void LoadFromFile(string path)
        {
            transports.Clear();
            foreach (var line in File.ReadAllLines(path))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                try
                {
                    var t = ParseLine(line);
                    if (t != null)
                        transports.Add(new TransportViewModel(t));
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка в строке:\n{line}\n{ex.Message}");
                }
            }
        }

        // ===== Парсер строк =====
        private static ITransport ParseLine(string line)
        {
            var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 6)
                throw new FormatException("Недостаточно данных.");

            string type = parts[0].ToLower();
            int flight = int.Parse(parts[1]);
            int firstPriceIndex = Array.FindIndex(parts, 2,
                p => double.TryParse(p, NumberStyles.Any, CultureInfo.InvariantCulture, out _));

            string dep = string.Join(' ', parts[2..(firstPriceIndex - 1)]);
            string dest = parts[firstPriceIndex - 1];
            var nums = parts[firstPriceIndex..].Select(x => double.Parse(x, CultureInfo.InvariantCulture)).ToList();

            return type switch
            {
                "bus" or "автобус" => ParseBus(flight, dep, dest, nums),
                "train" or "поезд" => ParseTrain(flight, dep, dest, nums),
                "plane" or "самолет" or "самолёт" => ParsePlane(flight, dep, dest, nums),
                _ => throw new FormatException($"Неизвестный тип транспорта: {type}")
            };
        }

        private static ITransport ParseBus(int flight, string dep, string dest, System.Collections.Generic.List<double> nums)
        {
            int soft = 0, hard = 0;
            if (nums.Count >= 3)
            {
                soft = (int)nums[^2];
                hard = (int)nums[^1];
                nums.RemoveRange(nums.Count - 2, 2);
            }
            return new Bus(flight, dep, dest, nums.ToArray(), soft, hard);
        }

        private static ITransport ParseTrain(int flight, string dep, string dest, System.Collections.Generic.List<double> nums)
        {
            int[] seats = new int[4];
            if (nums.Count >= 5)
            {
                seats = nums.TakeLast(4).Select(x => (int)x).ToArray();
                nums.RemoveRange(nums.Count - 4, 4);
            }
            return new Train(flight, dep, dest, nums.ToArray(), seats);
        }

        private static ITransport ParsePlane(int flight, string dep, string dest, System.Collections.Generic.List<double> nums)
        {
            int free = 0;
            if (nums.Count >= 2)
            {
                free = (int)nums[^1];
                nums.RemoveAt(nums.Count - 1);
            }
            return new Plane(flight, dep, dest, nums.ToArray(), free);
        }

        // ===== Добавление нового транспорта =====
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            string type = Interaction.InputBox("Введите тип транспорта (автобус, поезд, самолет):", "Добавление", "автобус").Trim().ToLower();
            if (string.IsNullOrWhiteSpace(type)) return;

            try
            {
                int flight = int.Parse(Interaction.InputBox("Введите номер рейса:", "Добавление", "1"));
                string dep = Interaction.InputBox("Пункт отправления:", "Добавление", "Москва");
                string dest = Interaction.InputBox("Пункт назначения:", "Добавление", "Питер");

                ITransport? t = type switch
                {
                    "автобус" or "bus" => CreateBus(flight, dep, dest),
                    "поезд" or "train" => CreateTrain(flight, dep, dest),
                    "самолет" or "самолёт" or "plane" => CreatePlane(flight, dep, dest),
                    _ => throw new Exception("Неизвестный тип транспорта.")
                };

                transports.Add(new TransportViewModel(t));
                SaveToFile();
                MessageBox.Show("Добавлено и сохранено!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private static ITransport CreateBus(int flight, string dep, string dest)
        {
            var prices = Interaction.InputBox("Введите цены (мягкий, жесткий):", "Автобус", "100 150")
                .Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(double.Parse).ToArray();
            var seats = Interaction.InputBox("Введите места (мягкий, жесткий):", "Автобус", "10 20")
                .Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray();
            return new Bus(flight, dep, dest, prices, seats[0], seats[1]);
        }

        private static ITransport CreateTrain(int flight, string dep, string dest)
        {
            var prices = Interaction.InputBox("Введите цены (люкс купейный плацкартный общий):", "Поезд", "250 200 150 100")
                .Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(double.Parse).ToArray();
            var seats = Interaction.InputBox("Введите места (люкс купейный плацкартный общий):", "Поезд", "5 10 20 30")
                .Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray();
            return new Train(flight, dep, dest, prices, seats);
        }

        private static ITransport CreatePlane(int flight, string dep, string dest)
        {
            var prices = Interaction.InputBox("Введите цены (эконом, бизнес, первый):", "Самолет", "250 280 350")
                .Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(double.Parse).ToArray();
            int free = int.Parse(Interaction.InputBox("Введите количество свободных мест:", "Самолет", "20"));
            return new Plane(flight, dep, dest, prices, free);
        }

        // ===== Редактирование мест =====
        private void BtnEditSeats_Click(object sender, RoutedEventArgs e)
        {
            if (dgTransports.SelectedItem is not TransportViewModel vm)
            {
                MessageBox.Show("Выберите транспорт.");
                return;
            }

            var t = vm.Transport;

            if (t is Bus bus)
            {
                var input = Interaction.InputBox("Введите новые места (мягкий, жесткий):", "Редактирование", $"{bus.FreeSeats}");
                var arr = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (arr.Length >= 2)
                {
                    int soft = int.Parse(arr[0]), hard = int.Parse(arr[1]);
                    Replace(vm, new Bus(bus.FlightNumber, bus.DeparturePoint, bus.DestinationPoint, GetPrices(t), soft, hard));
                }
            }
            else if (t is Plane plane)
            {
                var input = Interaction.InputBox("Введите количество свободных мест:", "Редактирование", $"{plane.FreeSeats}");
                int free = int.Parse(input);
                Replace(vm, new Plane(plane.FlightNumber, plane.DeparturePoint, plane.DestinationPoint, GetPrices(t), free));
            }
            else if (t is Train train)
            {
                var input = Interaction.InputBox("Введите места (люкс купейный плацкартный общий):", "Редактирование", "5 10 20 30");
                var arr = input.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray();
                Replace(vm, new Train(train.FlightNumber, train.DeparturePoint, train.DestinationPoint, GetPrices(t), arr));
            }

            SaveToFile();
        }

        // ===== Поиск цены =====
        private void BtnPriceLookup_Click(object sender, RoutedEventArgs e)
        {
            if (dgTransports.SelectedItem is not TransportViewModel vm)
            {
                MessageBox.Show("Выберите транспорт.");
                return;
            }

            string cat = Interaction.InputBox("Введите категорию (эконом, купейный, мягкий...)", "Поиск цены", "эконом");
            try
            {
                double price = vm.Transport[cat];
                MessageBox.Show(price > 0 ? $"Цена билета: {price}" : "Нет данных для этой категории.");
            }
            catch
            {
                MessageBox.Show("Некорректная категория.");
            }
        }

        // ===== Вспомогательные =====
        private static double[] GetPrices(ITransport t)
        {
            var cats = new[] { "эконом", "бизнес", "первый", "мягкий", "жесткий", "люкс", "купейный", "плацкартный", "общий" };
            return cats.Select(c =>
            {
                try { return t[c]; }
                catch { return 0.0; }
            }).Where(x => x > 0).ToArray();
        }

        private void Replace(TransportViewModel oldVm, ITransport newT)
        {
            int i = transports.IndexOf(oldVm);
            if (i >= 0)
                transports[i] = new TransportViewModel(newT);
        }

        // ===== Автоматическое сохранение =====
        private void SaveToFile()
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                var dlg = new SaveFileDialog
                {
                    Title = "Сохранить файл",
                    Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*"
                };
                if (dlg.ShowDialog() == true)
                    currentFilePath = dlg.FileName;
                else return;
            }

            var lines = transports.Select(vm =>
            {
                var t = vm.Transport;
                var prices = string.Join(' ', GetPrices(t));
                return $"{t.TransportType} {GetFlightNumber(t)} {t.DeparturePoint} {t.DestinationPoint} {prices} {t.FreeSeats}";
            });

            File.WriteAllLines(currentFilePath, lines);
        }

        private static int GetFlightNumber(ITransport t)
        {
            var p = t.GetType().GetProperty("FlightNumber");
            var v = p?.GetValue(t);
            return v is int i ? i : 0;
        }
    }
}
