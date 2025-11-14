using System;
using System.Linq;
using System.Windows.Forms;
using TicketLibrary;

#nullable disable

namespace TicketWinFormsApp
{
    public partial class MainForm : Form
    {
        private TicketManager ticketManager = new TicketManager();

        public MainForm()
        {
            InitializeComponent();

            // Заполняем ComboBox типами мест
            cmbType.DataSource = Enum.GetValues(typeof(TicketType));

            // Подключаем обработчики кнопок
            btnAdd.Click += BtnAdd_Click;
            btnRemove.Click += BtnRemove_Click;
            btnDaySales.Click += BtnDaySales_Click;
            btnAverage.Click += BtnAverage_Click;
            btnMinDay.Click += BtnMinDay_Click;

            UpdateGrid();
        }

        // Добавление продажи
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var date = dtpDate.Value.Date;
                if (cmbType.SelectedItem == null)
                {
                    MessageBox.Show("Выберите тип места.");
                    return;
                }
                var type = (TicketType)cmbType.SelectedItem;
                int quantity = (int)nudQuantity.Value;

                if (quantity <= 0)
                {
                    MessageBox.Show("Количество должно быть больше нуля.");
                    return;
                }

                ticketManager.AddTicketSale(date, type, quantity);
                UpdateGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        // Удаление выбранной строки
        private void BtnRemove_Click(object sender, EventArgs e)
        {
            if (dgvTickets.CurrentRow == null)
            {
                MessageBox.Show("Выберите строку для удаления");
                return;
            }

            int index = dgvTickets.CurrentRow.Index;

            if (index < 0 || index >= ticketManager.GetAllSales().Count())
            {
                MessageBox.Show("Неверный индекс для удаления");
                return;
            }

            ticketManager.RemoveSale(index);
            UpdateGrid();
        }


        // Продажи за выбранный день
        private void BtnDaySales_Click(object sender, EventArgs e)
        {
            var day = dtpReportDay.Value.Date;
            int count = ticketManager.GetTicketsSoldOnDay(day);
            txtResult.Text = $"Продано билетов: {count} на {day:d}";
        }

        // Средние продажи по местам за период
        private void BtnAverage_Click(object sender, EventArgs e)
        {
            var start = dtpStart.Value.Date;
            var end = dtpEnd.Value.Date;

            if (start > end)
            {
                MessageBox.Show("Начало периода не может быть позже конца.");
                return;
            }

            var averages = ticketManager.GetAverageTicketsByType(start, end);

            txtResult.Text =
                $"Среднее продажи (Партер: {averages[TicketType.Parter]:F1}, " +
                $"Лоджия: {averages[TicketType.Lodge]:F1}, " +
                $"Балкон: {averages[TicketType.Balcony]:F1})";
        }

        // День с минимальными продажами
        private void BtnMinDay_Click(object sender, EventArgs e)
        {
            var start = dtpStart.Value.Date;
            var end = dtpEnd.Value.Date;

            if (start > end)
            {
                MessageBox.Show("Начало периода не может быть позже конца.");
                return;
            }

            var minDay = ticketManager.GetDayWithMinSales(start, end);

            txtResult.Text = minDay == null
                ? "Нет данных за выбранный период."
                : $"Минимальные продажи: {minDay.Value:d}";
        }

        // Обновление таблицы DataGridView
        private void UpdateGrid()
        {
            dgvTickets.Rows.Clear();

            foreach (var sale in ticketManager.GetAllSales())
            {
                dgvTickets.Rows.Add(sale.Date.ToShortDateString(), sale.Type, sale.Quantity);
            }
        }

        private void btnRemove_Click_1(object sender, EventArgs e)
        {

        }
    }
}
