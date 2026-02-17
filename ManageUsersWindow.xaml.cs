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
    public partial class ManageUsersWindow : Window
    {
        public ManageUsersWindow()
        {
            InitializeComponent();
            LoadUsers();
        }
        private void LoadUsers()
        {
            try
            {
                using var conn = new SqliteConnection(DatabaseHelper.GetConnectionString());
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT Id, Login, Role FROM Users";
                    using (var reader = cmd.ExecuteReader())
                    {
                        var list = new List<User>();
                        while (reader.Read())
                        {
                            list.Add(new User
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Login = reader["Login"].ToString(),
                                Role = reader["Role"].ToString()
                            });
                        }
                        dgUsers.ItemsSource = list;
                    }
                }
            }
            catch (System.Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
        }
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            OpenEditor(null);
        }
        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgUsers.SelectedItem is User u) OpenEditor(u);
            else MessageBox.Show("Выбери пользователя");
        }
        private void OpenEditor(User user)
        {
            var editor = new UserEditorWindow(user);
            if (editor.ShowDialog() == true) LoadUsers();
        }
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgUsers.SelectedItem is not User u)
            {
                MessageBox.Show("Выбери пользователя");
                return;
            }
            if (MessageBox.Show($"Удалить пользователя '{u.Login}'?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try
                {
                    using var conn = new SqliteConnection(DatabaseHelper.GetConnectionString());
                    conn.Open();

                    // Сначала удаляем корзину пользователя (иначе ошибка внешнего ключа)
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "DELETE FROM Cart WHERE UserId=@id";
                        cmd.Parameters.AddWithValue("@id", u.Id);
                        cmd.ExecuteNonQuery();
                    }

                    // Теперь удаляем пользователя
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "DELETE FROM Users WHERE Id=@id";
                        cmd.Parameters.AddWithValue("@id", u.Id);
                        cmd.ExecuteNonQuery();
                    }

                    LoadUsers();
                    MessageBox.Show("Пользователь удалён");
                }
                catch (System.Exception ex) 
                { 
                    MessageBox.Show($"Ошибка: {ex.Message}");
                }
            }
        }
        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }

}

