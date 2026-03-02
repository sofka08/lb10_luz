using System;
using System.Windows.Forms;

namespace lb10_luz
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // кнопка перевода
        private void btnConvert_Click(object sender, EventArgs e)
        {
            // 1. проверяем, введено ли число
            if (double.TryParse(txtTemp.Text, out double input))
            {
                // 2. если выбран переключатель "Цельсии"
                if (rbCelsius.Checked)
                {
                    // перевод ИЗ Цельсия В Фаренгейты
                    double result = (input * 9 / 5) + 32;
                    lblResult.Text = $"Результат: {input}°C  – это  {result:F2}°F";
                }
                // 3. если выбран переключатель "Фаренгейты"
                else if (rbFahrenheit.Checked)
                {
                    // перевод ИЗ Фаренгейта В Цельсии
                    double result = (input - 32) * 5 / 9;
                    lblResult.Text = $"Результат: {input}°F  – это  {result:F2}°C";
                }
            }
            else
            {
                MessageBox.Show("Ошибка! Введите число цифрами.");
            }
        }
    }
}
