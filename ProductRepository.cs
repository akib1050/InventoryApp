using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace InventoryApp
{
    /// <summary>All SQLite access lives here. One short-lived connection per call.</summary>
    public sealed class ProductRepository
    {
        private readonly string _connectionString;

        public ProductRepository(string dbPath)
        {
            _connectionString = new SqliteConnectionStringBuilder { DataSource = dbPath }.ToString();
            EnsureSchema();
        }

        private SqliteConnection Open()
        {
            var connection = new SqliteConnection(_connectionString);
            connection.Open();
            return connection;
        }

        private void EnsureSchema()
        {
            using var connection = Open();
            using var command = connection.CreateCommand();
            command.CommandText =
                @"CREATE TABLE IF NOT EXISTS Products (
                      Id       INTEGER PRIMARY KEY AUTOINCREMENT,
                      Name     TEXT    NOT NULL,
                      Category TEXT    NOT NULL DEFAULT '',
                      Price    REAL    NOT NULL DEFAULT 0,
                      Quantity INTEGER NOT NULL DEFAULT 0
                  );";
            command.ExecuteNonQuery();

            command.CommandText = "SELECT COUNT(*) FROM Products;";
            if (Convert.ToInt64(command.ExecuteScalar()) > 0)
                return;

            // First run: a few rows so the grid is not empty.
            Insert(new Product { Name = "USB-C Cable", Category = "Accessories", Price = 9.99m, Quantity = 40 });
            Insert(new Product { Name = "Wireless Mouse", Category = "Peripherals", Price = 24.50m, Quantity = 12 });
            Insert(new Product { Name = "Mechanical Keyboard", Category = "Peripherals", Price = 79.00m, Quantity = 3 });
            Insert(new Product { Name = "27\" Monitor", Category = "Displays", Price = 219.00m, Quantity = 6 });
        }

        /// <summary>Returns all products, or those whose name/category contains <paramref name="search"/>.</summary>
        public List<Product> GetAll(string? search = null)
        {
            var products = new List<Product>();
            using var connection = Open();
            using var command = connection.CreateCommand();

            command.CommandText = "SELECT Id, Name, Category, Price, Quantity FROM Products";
            if (!string.IsNullOrWhiteSpace(search))
            {
                command.CommandText += " WHERE Name LIKE $q OR Category LIKE $q";
                command.Parameters.AddWithValue("$q", "%" + search.Trim() + "%");
            }
            command.CommandText += " ORDER BY Name;";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                products.Add(new Product
                {
                    Id = reader.GetInt64(0),
                    Name = reader.GetString(1),
                    Category = reader.GetString(2),
                    Price = (decimal)reader.GetDouble(3),
                    Quantity = reader.GetInt32(4)
                });
            }
            return products;
        }

        public void Insert(Product product)
        {
            using var connection = Open();
            using var command = connection.CreateCommand();
            command.CommandText =
                "INSERT INTO Products (Name, Category, Price, Quantity) VALUES ($name, $category, $price, $quantity);";
            AddParameters(command, product);
            command.ExecuteNonQuery();
        }

        public void Update(Product product)
        {
            using var connection = Open();
            using var command = connection.CreateCommand();
            command.CommandText =
                "UPDATE Products SET Name = $name, Category = $category, Price = $price, Quantity = $quantity WHERE Id = $id;";
            AddParameters(command, product);
            command.Parameters.AddWithValue("$id", product.Id);
            command.ExecuteNonQuery();
        }

        public void Delete(long id)
        {
            using var connection = Open();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Products WHERE Id = $id;";
            command.Parameters.AddWithValue("$id", id);
            command.ExecuteNonQuery();
        }

        private static void AddParameters(SqliteCommand command, Product product)
        {
            command.Parameters.AddWithValue("$name", product.Name);
            command.Parameters.AddWithValue("$category", product.Category);
            command.Parameters.AddWithValue("$price", (double)product.Price);
            command.Parameters.AddWithValue("$quantity", product.Quantity);
        }
    }
}
