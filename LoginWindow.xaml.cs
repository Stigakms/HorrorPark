using Microsoft.Data.Sqlite;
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
using HorrorPark.Services;

namespace HorrorPark
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password =  txtPassword.Password.Trim();
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                lblError.Text = "Заполни поля";
                return;
            }
            try
            {
                using var conn = new SqliteConnection(DatabaseHelper.GetConnectionString());
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT Id, Role FROM Users WHERE Login=@login AND Password=@password";
                cmd.Parameters.AddWithValue("@login", login);
                cmd.Parameters.AddWithValue("@password", password);

                using var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    long userIdLong = reader.GetInt64(0);
                    int userId = (int)userIdLong;
                    
                    string role = reader.GetString(1);
                    MessageBox.Show($"Успешно! Роль: {role}", "OK");

                    var mainWindow = new MainWindow { CurrentUserId = userId, CurrentUserRole = role };
                    mainWindow.Show();
                    this.Close();
                }
                else lblError.Text = "Неверный логин/пароль";
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            var regWindow = new RegisterWindow();
            if (regWindow.ShowDialog() == true)
            {
                lblError.Text = "";
            }
        }
        private void BtnViewAsGuest_Click(object sender, RoutedEventArgs e)
        {
            new GuestProductsWindow().ShowDialog();
        }
    }
}

