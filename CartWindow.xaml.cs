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
using Microsoft.Data.Sqlite;
using HorrorPark.Services;
using HorrorPark.Models;
using System.Data;

namespace HorrorPark
{
    public partial class CartWindow : Window
    {
        private readonly int _userId;
        public CartWindow(int userId)
        {
            InitializeComponent();
            _userId = userId;
            LoadCart();
        }
        private void LoadCart()
        {
            try
            {
                using var conn = new SqliteConnection(DatabaseHelper.GetConnectionString());
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        SELECT c.ProductId, p.Name, p.Price, c.Quantity 
                        FROM Cart c 
                        JOIN Products p ON c.ProductId = p.Id 
                        WHERE c.UserId = @userId";
                    cmd.Parameters.AddWithValue("@userId", _userId);
                    using var reader = cmd.ExecuteReader();
                    var items = new List<CartItem>();
                    while (reader.Read())
                    {
                        items.Add(new CartItem
                        {
                            ProductId = Convert.ToInt32(reader["ProductId"]),
                            Name = reader["Name"].ToString(),
                            Price = reader["Price"].ToString(),
                            Quantity = Convert.ToInt32(reader["Quantity"])
                        });
                    }
                    dgCart.ItemsSource = items;
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
        private void BtnRemove_Click(object sender, RoutedEventArgs e)
        {
            if (dgCart.Items.Count == 0)
            {
                MessageBox.Show("Корзина пуста", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (dgCart.SelectedItem is not CartItem item) 
            { 
                MessageBox.Show("Выбери строку"); 
                return; 
            }
            try
            {
                using var conn = new SqliteConnection(DatabaseHelper.GetConnectionString());
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "DELETE FROM Cart WHERE UserId=@u AND ProductId=@p";
                    cmd.Parameters.AddWithValue("@u", _userId);
                    cmd.Parameters.AddWithValue("@p", item.ProductId);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Удалено");
                LoadCart();
            }
            catch (System.Exception ex) 
            { 
                MessageBox.Show($"Ошибка: {ex.Message}"); 
            }
        }
        private void BtnCheckout_Click(object sender, RoutedEventArgs e)
        {
            if (dgCart.Items.Count == 0)
            {
                MessageBox.Show("Корзина пуста", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            var checkout = new CheckoutWindow();
            if (checkout.ShowDialog() == true) // Если оплата успешна
            {
                try
                {
                    using var conn = new SqliteConnection(DatabaseHelper.GetConnectionString());
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"
                            INSERT INTO Orders (UserId, ProductId, Quantity)
                            SELECT UserId, ProductId, Quantity 
                            FROM Cart 
                            WHERE UserId = @u";
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@u", _userId);
                        cmd.ExecuteNonQuery();

                        cmd.CommandText = "DELETE FROM Cart WHERE UserId = @u";
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@u", _userId);
                        cmd.ExecuteNonQuery();
                        LoadCart();
                        MessageBox.Show("Корзина очищена", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);

                    }
                }
                catch (Exception ex) 
                { 
                    MessageBox.Show($"Ошибка: {ex.Message}"); 
                }
            }
        }

    }
}
