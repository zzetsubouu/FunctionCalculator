using System;
using System.Windows.Forms;

namespace FunctionCalculator
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // ОШИБКА: Неполная инициализация
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // ОШИБКА: Неправильное создание формы
            Form form = new Form1();
            Application.Run(form);

            // ОШИБКА: Лишний код после Run
            Console.WriteLine("Приложение запущено"); // Бесполезный код в WinForms
        }
    }
}