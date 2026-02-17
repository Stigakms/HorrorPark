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
using HorrorPark.Models;
using HorrorPark.Services;
using Microsoft.Data.Sqlite;

namespace HorrorPark 
{ 
    public partial class ManageProductsWindow : Window
    {
        public ManageProductsWindow()
        {
            InitializeComponent();
            LoadProducts();
        }
        private void LoadProducts()
        {
            try
            {
                using var conn = new SqliteConnection(DatabaseHelper.GetConnectionString());
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT Id, Name, Description, Price, Category, Status FROM Products";
                    using (var reader = cmd.ExecuteReader())
                    {
                        var list = new List<Product>();
                        while (reader.Read())
                        {
                            list.Add(new Product
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Name = reader["Name"].ToString(),
                                Description = reader["Description"].ToString(),
                                Price = reader["Price"].ToString(),
                                Category = reader["Category"].ToString(),
                                Status = reader["Status"].ToString()
                            }); 
                        }
                        dgProducts.ItemsSource = list;
                    }
                }
            }
            catch (System.Exception ex) 
            { 
                MessageBox.Show($"Ошибка: {ex.Message}"); 
            }

        }
        private void BtnAdd_Click(object sender, RoutedEventArgs e) 
        {
            var editor = new ProductEditorWindow();
            if (editor.ShowDialog() == true) // Если сохранено
            {
                LoadProducts(); // Обновить список
                MessageBox.Show("Товар добавлен");
            }
        }
        private void BtnEdit_Click(object sender, RoutedEventArgs e) 
        {
            if (dgProducts.SelectedItem is not Product p)
            {
                MessageBox.Show("Выбери товар для редактирования");
                return;
            }

            var editor = new ProductEditorWindow(p);
            if (editor.ShowDialog() == true) // Если сохранено
            {
                LoadProducts(); // Обновить список
                MessageBox.Show("Товар обновлён");
            }
        }
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgProducts.SelectedItem is not Product p)
            {
                MessageBox.Show("Выбери товар");
                return;
            }
            if (MessageBox.Show($"Удалить '{p.Name}'?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try
                {
                    using var conn = new SqliteConnection(DatabaseHelper.GetConnectionString());
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "DELETE FROM Products WHERE Id=@id";
                        cmd.Parameters.AddWithValue("@id", p.Id);
                        cmd.ExecuteNonQuery();
                    }
                    LoadProducts();
                    MessageBox.Show("Удалено");
                }
                catch (System.Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
            }
        }
        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
