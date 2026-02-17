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
using HorrorPark.Models;
using Microsoft.Data.Sqlite;

namespace HorrorPark
{
    public partial class UserEditorWindow : Window
    {
        private readonly int? _userId = null;
        public UserEditorWindow(User user = null)
        {
            InitializeComponent();
            if (user != null)
            {
                _userId = user.Id;
                txtTitle.Text = "Редактировать пользователя";
                txtLogin.Text = user.Login;
                // Пароль не подгружаем (безопасность)
                if (user.Role == "User") cmbRole.SelectedIndex = 0;
                else if (user.Role == "Manager") cmbRole.SelectedIndex = 1;
                else cmbRole.SelectedIndex = 2;
            }
        }
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLogin.Text))
            {
                MessageBox.Show("Заполни логин");
                return;
            }
            if (_userId == null && string.IsNullOrWhiteSpace(txtPassword.Password))
            {
                MessageBox.Show("Заполни пароль для нового пользователя");
                return;
            }

            try
            {
                using var conn = new SqliteConnection(DatabaseHelper.GetConnectionString());
                conn.Open();

                string role = (cmbRole.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "User";
                if (_userId.HasValue) // Редактирование
                {
                    using var cmd = conn.CreateCommand();
                    if (string.IsNullOrWhiteSpace(txtPassword.Password))
                    {
                        // Без смены пароля
                        cmd.CommandText = "UPDATE Users SET Login=@l, Role=@r WHERE Id=@id";
                        cmd.Parameters.AddWithValue("@l", txtLogin.Text);
                        cmd.Parameters.AddWithValue("@r", role);
                        cmd.Parameters.AddWithValue("@id", _userId.Value);
                    }
                    else
                    {
                        // Со сменой пароля
                        cmd.CommandText = "UPDATE Users SET Login=@l, Password=@p, Role=@r WHERE Id=@id";
                        cmd.Parameters.AddWithValue("@l", txtLogin.Text);
                        cmd.Parameters.AddWithValue("@p", txtPassword.Password);
                        cmd.Parameters.AddWithValue("@r", role);
                        cmd.Parameters.AddWithValue("@id", _userId.Value);
                    }
                    cmd.ExecuteNonQuery();
                }
                else // Добавление
                {
                    using var cmd = conn.CreateCommand();
                    cmd.CommandText = "INSERT INTO Users (Login, Password, Role) VALUES (@l, @p, @r)";
                    cmd.Parameters.AddWithValue("@l", txtLogin.Text);
                    cmd.Parameters.AddWithValue("@p", txtPassword.Password);
                    cmd.Parameters.AddWithValue("@r", role);
                    cmd.ExecuteNonQuery();
                }

                DialogResult = true;
                Close();
            }
            catch (System.Exception ex)
            { 
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
