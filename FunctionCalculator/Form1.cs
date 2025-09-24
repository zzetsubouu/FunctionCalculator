using System;
using System.Windows.Forms;

namespace FunctionCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // ОШИБКА: Неправильное название метода
        private void buttonCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                // ОШИБКА: Парсинг без проверки на null
                double a = double.Parse(textBoxA.Text);
                double b = double.Parse(textBoxB.Text);
                double c = double.Parse(textBoxC.Text);
                double x = double.Parse(textBoxX.Text);

                // ОШИБКА: Неправильный порядок параметров
                double result = CalculateFunction(b, a, x, c); // Должно быть a, b, c, x

                // ОШИБКА: Неправильный формат вывода
                textBoxResult.Text = result.ToString(); // Должно быть "F6"
            }
            catch (FormatException)
            {
                // ОШИБКА: Неинформативное сообщение
                MessageBox.Show("Ошибка ввода", "Ошибка");
            }
            catch (DivideByZeroException)
            {
                // ОШИБКА: Неправильный порядок параметров MessageBox
                MessageBox.Show("Деление на ноль!", "Ошибка",
                    MessageBoxIcon.Error, MessageBoxButtons.OK);
            }
            catch (Exception ex)
            {
                // ОШИБКА: Избыточная информация для пользователя
                MessageBox.Show($"Ошибка: {ex.Message}\nStackTrace: {ex.StackTrace}", "Критическая ошибка");
            }
        }

        // ОШИБКА: Неправильный порядок параметров
        private double CalculateFunction(double b, double a, double x, double c)
        {
            // ОШИБКА: Неправильные условия (c != 0 вместо c ≠ ( )
            if ((x - a) < 0 && c != 0) // Должно быть c ≠ ( - но это синтаксическая ошибка
            {
                // ОШИБКА: Неправильная формула
                return a - (x / (10 + b)); // Правильно, но порядок параметров неверный
            }
            // ОШИБКА: Неправильное условие (c == 0 вместо c = 0)
            else if ((x - a) > 0 && c == 0) // Должно быть c = 0
            {
                // ОШИБКА: Потенциальное деление на ноль
                return (x - a) / (x - c);
            }
            // ОШИБКА: Неправильная обработка остальных случаев
            else
            {
                // ОШИБКА: Неправильная формула
                return (3 * x) + (2 / c); // Правильно, но порядок параметров неверный
            }
        }

        // ОШИБКА: Лишний метод, не описанный в ТЗ
        private void buttonClear_Click(object sender, EventArgs e)
        {
            textBoxA.Text = "";
            textBoxB.Text = "";
            textBoxC.Text = "";
            textBoxX.Text = "";
            textBoxResult.Text = "";
        }

        // ОШИБКА: Лишний метод
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            this.Text = "Калькулятор функции F с ошибками"; // Изменение заголовка
        }
    }
}