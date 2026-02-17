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
    public partial class ProductEditorWindow : Window
    {
        private readonly int? _productId = null;
        public ProductEditorWindow()
        {
            InitializeComponent();
        }
        public ProductEditorWindow(Product product) : this()
        {
            _productId = product.Id;
            txtTitle.Text = "Редактировать товар";
            txtName.Text = product.Name;
            txtDesc.Text = product.Description;
            txtPrice.Text = product.Price;
            txtCategory.Text = product.Category;
        }
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtPrice.Text))
            {
                MessageBox.Show("Заполни название и цену");
                return;
            }

            try
            {
                using var conn = new SqliteConnection(DatabaseHelper.GetConnectionString());
                conn.Open();

                if (_productId.HasValue) // Редактирование
                {
                    using var cmd = conn.CreateCommand();
                    cmd.CommandText = @"
                        UPDATE Products 
                        SET Name=@n, Description=@d, Price=@p, Category=@c 
                        WHERE Id=@id";
                    cmd.Parameters.AddWithValue("@n", txtName.Text);
                    cmd.Parameters.AddWithValue("@d", txtDesc.Text);
                    cmd.Parameters.AddWithValue("@p", txtPrice.Text);
                    cmd.Parameters.AddWithValue("@c", txtCategory.Text);
                    cmd.Parameters.AddWithValue("@id", _productId.Value);
                    cmd.ExecuteNonQuery();
                }
                else // Добавление
                {
                    using var cmd = conn.CreateCommand();
                    cmd.CommandText = @"
                        INSERT INTO Products (Name, Description, Price, Category) 
                        VALUES (@n, @d, @p, @c)";
                    cmd.Parameters.AddWithValue("@n", txtName.Text);
                    cmd.Parameters.AddWithValue("@d", txtDesc.Text);
                    cmd.Parameters.AddWithValue("@p", txtPrice.Text);
                    cmd.Parameters.AddWithValue("@c", txtCategory.Text);
                    cmd.ExecuteNonQuery();
                }

                DialogResult = true; // Указывает, что сохранение прошло успешно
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
