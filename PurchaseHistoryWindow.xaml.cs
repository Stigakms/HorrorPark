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
    public partial class PurchaseHistoryWindow : Window
    {
        public PurchaseHistoryWindow(int userId)
        {
            InitializeComponent();
            LoadHistory(userId);
        }
        private void LoadHistory(int userId)
        {
            try
            {
                using (var conn = new SqliteConnection(DatabaseHelper.GetConnectionString()))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"
                            SELECT o.OrderDate, p.Name, p.Category, p.Price, o.Quantity,
                                   (p.Price * o.Quantity) as Total
                            FROM Orders o
                            JOIN Products p ON o.ProductId = p.Id
                            WHERE o.UserId = @u
                            ORDER BY o.OrderDate DESC";
                        cmd.Parameters.AddWithValue("@u", userId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            var list = new List<dynamic>();
                            while (reader.Read())
                            {
                                list.Add(new
                                {
                                    OrderDate = reader["OrderDate"].ToString(),
                                    Name = reader["Name"].ToString(),
                                    Category = reader["Category"].ToString(),
                                    Price = reader["Price"].ToString(),
                                    Quantity = reader["Quantity"].ToString(),
                                    Total = reader["Total"].ToString()
                                });
                            }
                            dgHistory.ItemsSource = list;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
    }
}
