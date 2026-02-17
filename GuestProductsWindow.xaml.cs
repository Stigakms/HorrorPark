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
    public partial class GuestProductsWindow : Window
    {
        public GuestProductsWindow()
        {
            InitializeComponent();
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
                        cmd.CommandText = "SELECT Name, Description, Price, Category FROM Products";
                        using (var reader = cmd.ExecuteReader())
                        {
                            var list = new List<Product>();
                            while (reader.Read())
                            {
                                var product = new Product();
                                product.Name = reader["Name"].ToString();
                                product.Description = reader["Description"].ToString();
                                product.Price = reader["Price"].ToString();
                                product.Category = reader["Category"].ToString();
                                list.Add(product);
                            }
                            dgProducts.ItemsSource = list;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
            }
        }
    }
}
