using System;
using System.Windows.Forms;
using Vector3DLibrary;

namespace Vector3DWinFormsApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                string operation = cmbOperation.SelectedItem?.ToString() ?? string.Empty;

                // Ввод и проверка первого вектора
                var v1 = Vector3D.CreateFromString(txtVector1.Text.Trim());

                // Нужно ли второй вектор
                bool needSecondVector = operation is "Сложение" or "Вычитание" or "Скалярное произведение" or "Векторное произведение";
                Vector3D? v2 = null;
                if (needSecondVector)
                {
                    v2 = Vector3D.CreateFromString(txtVector2.Text.Trim());
                }

                // Нужно ли число
                bool needScalar = operation is "Умножение на число" or "Деление на число";
                double scalar = 0;
                if (needScalar)
                {
                    if (!double.TryParse(txtScalar.Text.Trim(),
                        System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture, out scalar))
                        throw new ArgumentException("Введите корректное число в поле 'Скаляр'.");
                }

                // Выполняем выбранную операцию
                switch (operation)
                {
                    case "Сложение":
                        txtResult.Text = $"Результат: {v1 + v2}";
                        break;

                    case "Вычитание":
                        txtResult.Text = $"Результат: {v1 - v2}";
                        break;

                    case "Умножение на число":
                        txtResult.Text = $"Результат: {v1 * scalar}";
                        break;

                    case "Деление на число":
                        txtResult.Text = $"Результат: {v1 / scalar}";
                        break;

                    case "Длина вектора":
                        txtResult.Text = $"Длина: {v1.Length():F6}";
                        break;

                    case "Нормализация":
                        txtResult.Text = $"Нормализованный вектор: {v1.Normalize()}";
                        break;

                    case "Скалярное произведение":
                        txtResult.Text = $"Скалярное произведение: {Vector3D.Dot(v1, v2):F6}";
                        break;

                    case "Векторное произведение":
                        txtResult.Text = $"Векторное произведение: {Vector3D.Cross(v1, v2)}";
                        break;

                    default:
                        txtResult.Text = "Неизвестная операция.";
                        break;
                }
            }
            catch (NullVectorException ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (ZeroVectorException ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (VectorDivisionByZeroException ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show($"Ошибка ввода: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Непредвиденная ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtVector1.Clear();
            txtVector2.Clear();
            txtScalar.Clear();
            txtResult.Clear();
            cmbOperation.SelectedIndex = 0;
        }

        private void txtScalar_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
