using System;
using System.Collections.Generic;
using System.Data;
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
    public partial class ProductsWindow : Window
    {
        private readonly int _userId;

        public ProductsWindow(int userId)
        {
            InitializeComponent();
            _userId = userId;
            LoadProducts();
        }

        private void LoadProducts()
        {
            try
            {
                using (var conn = new SqliteConnection(DatabaseHelper.GetConnectionString()))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "SELECT Id, Name, Description, Price, Category, Status FROM Products";
                        using (var reader = cmd.ExecuteReader())
                        {
                            var list = new List<Product>();
                            while (reader.Read())
                            {
                                var product = new Product();
                                product.Id = Convert.ToInt32(reader["Id"]);
                                product.Name = reader["Name"].ToString();
                                product.Description = reader["Description"].ToString();
                                product.Price = reader["Price"].ToString();
                                product.Category = reader["Category"].ToString();
                                product.Status = reader["Status"].ToString();
                                list.Add(product);
                            }
                            dgProducts.ItemsSource = list; // ← Привязка к списку объектов
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
            }
        }

        private void BtnAddToCart_Click(object sender, RoutedEventArgs e)
        {
            if (dgProducts.SelectedItem == null)
            {
                MessageBox.Show("Выбери товар");
                return;
            }

            // Получаем выбранный объект
            Product selectedProduct = (Product)dgProducts.SelectedItem;
            if (selectedProduct.Status == "Maintenance")
            {
                MessageBox.Show("Ужас временно недоступен (на ремонте)", "Недоступно",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            int productId = selectedProduct.Id;

            try
            {
                using (var conn = new SqliteConnection(DatabaseHelper.GetConnectionString()))
                {
                    conn.Open();
                    using (var checkCmd = conn.CreateCommand())
                    {
                        checkCmd.CommandText = "SELECT Quantity FROM Cart WHERE UserId=@u AND ProductId=@p";
                        checkCmd.Parameters.AddWithValue("@u", _userId);
                        checkCmd.Parameters.AddWithValue("@p", productId);
                        var qty = checkCmd.ExecuteScalar();

                        if (qty != null)
                        {
                            using (var updCmd = conn.CreateCommand())
                            {
                                updCmd.CommandText = "UPDATE Cart SET Quantity=Quantity+1 WHERE UserId=@u AND ProductId=@p";
                                updCmd.Parameters.AddWithValue("@u", _userId);
                                updCmd.Parameters.AddWithValue("@p", productId);
                                updCmd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            using (var insCmd = conn.CreateCommand())
                            {
                                insCmd.CommandText = "INSERT INTO Cart (UserId, ProductId, Quantity) VALUES (@u, @p, 1)";
                                insCmd.Parameters.AddWithValue("@u", _userId);
                                insCmd.Parameters.AddWithValue("@p", productId);
                                insCmd.ExecuteNonQuery();
                            }
                        }
                    }
                    MessageBox.Show("Добавлено в корзину");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
    }
}