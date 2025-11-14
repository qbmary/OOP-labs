using System;
using System.Windows;
using System.Windows.Controls;
using Vector3DLibrary;

namespace Vector3DWpfApp
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Конструктор окна.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Разбирает текстовое поле и создаёт вектор.
        /// </summary>
        /// <param name="text">Строка с координатами вектора.</param>
        /// <returns>Экземпляр <see cref="Vector3D"/>.</returns>
        /// <exception cref="NullVectorException">Если строка некорректна.</exception>
        private Vector3D GetVectorFromText(string text)
        {
            try
            {
                return Vector3D.CreateFromString(text);
            }
            catch (Exception ex)
            {
                throw new NullVectorException($"Ошибка при разборе вектора: {ex.Message}");
            }
        }

        /// <summary>
        /// Разбирает текстовое поле с числом.
        /// </summary>
        /// <returns>Число типа <see cref="double"/>.</returns>
        /// <exception cref="ArgumentException">Если число введено неверно.</exception>
        private double GetScalarFromText()
        {
            if (double.TryParse(ScalarTextBox.Text, out double value))
                return value;

            throw new ArgumentException("Число введено неверно.");
        }

        /// <summary>
        /// Отображает результат или ошибку.
        /// </summary>
        /// <param name="message">Текст для отображения.</param>
        /// <param name="isError">Признак ошибки.</param>
        private void ShowResult(string message, bool isError = false)
        {
            ResultTextBlock.Text = message;
            ResultTextBlock.Foreground = isError ? System.Windows.Media.Brushes.Red : System.Windows.Media.Brushes.DarkBlue;
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Вычислить".
        /// </summary>
        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (OperationComboBox.SelectedItem is not ComboBoxItem selected)
                {
                    ShowResult("Выберите операцию.", true);
                    return;
                }

                string op = selected.Content.ToString() ?? "";

                switch (op)
                {
                    case "Сложение":
                        ShowResult((GetVectorFromText(Vector1TextBox.Text) + GetVectorFromText(Vector2TextBox.Text)).ToString());
                        break;

                    case "Вычитание":
                        ShowResult((GetVectorFromText(Vector1TextBox.Text) - GetVectorFromText(Vector2TextBox.Text)).ToString());
                        break;

                    case "Умножение на число":
                        ShowResult((GetVectorFromText(Vector1TextBox.Text) * GetScalarFromText()).ToString());
                        break;

                    case "Деление на число":
                        ShowResult((GetVectorFromText(Vector1TextBox.Text) / GetScalarFromText()).ToString());
                        break;

                    case "Длина вектора":
                        ShowResult($"Длина: {GetVectorFromText(Vector1TextBox.Text).Length():F3}");
                        break;

                    case "Нормализация":
                        ShowResult(GetVectorFromText(Vector1TextBox.Text).Normalize().ToString());
                        break;

                    case "Скалярное произведение":
                        ShowResult($"Результат: {Vector3D.Dot(GetVectorFromText(Vector1TextBox.Text), GetVectorFromText(Vector2TextBox.Text)):F3}");
                        break;

                    case "Векторное произведение":
                        ShowResult(Vector3D.Cross(GetVectorFromText(Vector1TextBox.Text), GetVectorFromText(Vector2TextBox.Text)).ToString());
                        break;

                    default:
                        ShowResult("Неизвестная операция.", true);
                        break;
                }
            }
            catch (NullVectorException ex)
            {
                ShowResult($"Ошибка: {ex.Message}", true);
            }
            catch (ZeroVectorException ex)
            {
                ShowResult($"Ошибка: {ex.Message}", true);
            }
            catch (VectorDivisionByZeroException ex)
            {
                ShowResult($"Ошибка: {ex.Message}", true);
            }
            catch (Exception ex)
            {
                ShowResult($"Непредвиденная ошибка: {ex.Message}", true);
            }
        }
    }
}
