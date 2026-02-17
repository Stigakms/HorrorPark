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
using Microsoft.Data.Sqlite;

namespace HorrorPark
{
    /// <summary>
    /// Логика взаимодействия для RegisterWindow.xaml
    /// </summary>
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
        }
        
        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            string login = txtRegLogin.Text.Trim();
            string pass = txtRegPassword.Password.Trim();
            string confirm = txtRegConfirm.Password.Trim();

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(pass))
            {
                lblRegError.Text = "Логин и пароль обязательны!";
                return;
            }
            if (pass != confirm)
            {
                lblRegError.Text = "Пароли не совпадают";
                return;
            }

            try
            {
                using var conn = new SqliteConnection(DatabaseHelper.GetConnectionString());
                conn.Open();

                using var checkCmd = conn.CreateCommand();
                checkCmd.CommandText = "SELECT COUNT(*) FROM Users WHERE Login=@login";
                checkCmd.Parameters.AddWithValue("@login", login);
                if ((long)checkCmd.ExecuteScalar() > 0)
                {
                    lblRegError.Text = "Логин уже существует";
                    return;
                }

                using var insertCmd = conn.CreateCommand();
                insertCmd.CommandText = "INSERT INTO Users (Login, Password, Role) VALUES (@login, @pass, 'User')";
                insertCmd.Parameters.AddWithValue("@login", login);
                insertCmd.Parameters.AddWithValue("@pass", pass);
                insertCmd.ExecuteNonQuery();

                MessageBox.Show("Регистрация успешна! Теперь войдите.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                this.DialogResult = true;
                this.Close();
            }
            catch (System.Exception ex)
            {
                lblRegError.Text = $"Ошибка: {ex.Message}";
            }
        }
    }
}
