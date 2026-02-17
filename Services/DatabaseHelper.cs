using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;

namespace HorrorPark.Services
{
    
    public static class DatabaseHelper
    {
        private static readonly string DbPath = "Horror_Park.db";   
    
        public static void InitializeDatabase()
        {
            using var connection = new SqliteConnection($"Data Source={DbPath}");
            connection.Open();

            using var createUsers = connection.CreateCommand();
            createUsers.CommandText = @"
                CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Login TEXT UNIQUE NOT NULL,
                    Password TEXT NOT NULL,
                    Role TEXT NOT NULL CHECK(Role IN ('Admin', 'Manager', 'User'))
                )";
            createUsers.ExecuteNonQuery();

            using var createProducts = connection.CreateCommand();
            createProducts.CommandText = @"
                CREATE TABLE IF NOT EXISTS Products (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Description TEXT,
                    Price DECIMAL(10,2) NOT NULL,
                    Category TEXT NOT NULL,
                    Status TEXT NOT NULL DEFAULT 'Active' CHECK(Status IN ('Active', 'Maintenance'))
                )";
            createProducts.ExecuteNonQuery();

            using var createCart = connection.CreateCommand();
            createCart.CommandText = @"
                CREATE TABLE IF NOT EXISTS Cart (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    UserId INTEGER NOT NULL,
                    ProductId INTEGER NOT NULL,
                    Quantity INTEGER DEFAULT 1,
                    FOREIGN KEY(UserId) REFERENCES Users(Id),
                    FOREIGN KEY(ProductId) REFERENCES Products(Id),
                    UNIQUE(UserId, ProductId)
                )"; 
            createCart.ExecuteNonQuery();
            var createOrders = connection.CreateCommand();
            createOrders.CommandText = @"
                CREATE TABLE IF NOT EXISTS Orders (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    UserId INTEGER NOT NULL,
                    ProductId INTEGER NOT NULL,
                    Quantity INTEGER NOT NULL,
                    OrderDate TEXT NOT NULL DEFAULT (DATETIME('now', 'localtime')),
                    FOREIGN KEY(UserId) REFERENCES Users(Id),
                    FOREIGN KEY(ProductId) REFERENCES Products(Id)
                )";
            createOrders.ExecuteNonQuery();

            using var checkAdmin = connection.CreateCommand();
            checkAdmin.CommandText = "SELECT COUNT(*) FROM Users WHERE login = 'admin'";
            if ((long)checkAdmin.ExecuteScalar() == 0)
            {
                var addAdmin = connection.CreateCommand();
                addAdmin.CommandText = @"
                    INSERT INTO Users (Login, Password, Role) 
                    VALUES ('admin', 'admin123', 'Admin')";
                addAdmin.ExecuteNonQuery();
            }
            using var checkProducts = connection.CreateCommand();
            checkProducts.CommandText = "SELECT COUNT(*) FROM Products";
            if ((long)checkProducts.ExecuteScalar() == 0)
            {
                var products = new[]
                {
                    ("Заброшенный особняк", "Экскурсия по проклятому дому с призраками", 1500.00m, "Экстрим", "Active"),
                    ("Лабиринт кошмаров", "Темный лабиринт с актерами-монстрами", 1200.00m, "Страх", "Maintenance"), // ← На ремонте!
                    ("Подвал маньяка", "Интерактивный квест убегания", 2000.00m, "Квест", "Active"),
                    ("Кладбище зомби", "Ночная прогулка среди восставших мертвецов", 1800.00m, "Шок", "Active"),
                    ("Психушка 1942", "Иммерсивный спектакль в стенах старой больницы", 2500.00m, "Иммерсив", "Active")
                };
                
                foreach (var (name, desc, price, cat, stat) in products)
                {
                    var cmd = connection.CreateCommand();
                    cmd.CommandText = @"
                    INSERT INTO Products (Name, Description, Price, Category, Status) 
                    VALUES (@name, @desc, @price, @cat, @stat)";
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@desc", desc);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.Parameters.AddWithValue("@cat", cat);
                    cmd.Parameters.AddWithValue("stat", stat);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public static string GetConnectionString() => $"Data Source={DbPath}";

    }
}
