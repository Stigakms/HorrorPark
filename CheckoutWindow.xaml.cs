using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace HorrorPark
{
    public partial class CheckoutWindow : Window
    {
        public CheckoutWindow()
        {
            InitializeComponent();
        }
        // Разрешаем вводить ТОЛЬКО цифры
        private void NumberValidation(object sender, TextCompositionEventArgs e)
        {
            string text = e.Text;
            bool isNumber = true;

            // Проверяем каждый символ в строке
            for (int i = 0; i < text.Length; i++)
            {
                if (!Char.IsDigit(text[i]))
                {
                    isNumber = false;
                    break;
                }
            }

            e.Handled = !isNumber; // Если не цифра — блокируем ввод
        }

        private void BtnPay_Click(object sender, RoutedEventArgs e)
        {
            lblError.Text = ""; // Очищаем ошибку

            // Проверка номера карты
            if (txtCardNumber.Text.Length != 16)
            {
                lblError.Text = "Номер карты должен быть 16 цифр";
                return;
            }

            // Проверка месяца
            int month = 0;
            bool monthValid = int.TryParse(txtMonth.Text, out month);
            if (!monthValid || month < 1 || month > 12)
            {
                lblError.Text = "Месяц: от 01 до 12";
                return;
            }

            // Проверка года
            int year = 0;
            bool yearValid = int.TryParse(txtYear.Text, out year);
            if (!yearValid || year < 0 || year > 99)
            {
                lblError.Text = "Год: от 00 до 99";
                return;
            }

            // Проверка срока годности (сейчас февраль 2026)
            // Текущая дата: год = 26, месяц = 2
            bool isExpired = false;

            if (year < 26)
            {
                isExpired = true; // Год меньше 26 → точно просрочена
            }
            else if (year == 26)
            {
                if (month < 2) // Год 26, но месяц до февраля
                {
                    isExpired = true;
                }
            }
            // Если год > 26 → не просрочена

            if (isExpired)
            {
                lblError.Text = "Карта просрочена!";
                return;
            }

            // Проверка CVV
            if (txtCVV.Text.Length != 3)
            {
                lblError.Text = "CVV: ровно 3 цифры";
                return;
            }

            // Успешная оплата
            MessageBox.Show("✅ Оплата прошла!\nБилеты доступны в личном кабинете.", "Успех",
                MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
            this.Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
