using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace BikeDrive
{
    public static class ProductRepository
    {
        public static List<ProductItem> GetProducts()
        {
            var products = new List<ProductItem>();
            const string sql =
                "SELECT p.ID, p.Article, p.Title, c.Title AS Category, p.Description, " +
                "m.Title AS Manufacturer, s.Title AS Supplier, p.Price, u.Title AS Unit, " +
                "p.StockQuantity, p.Discount, p.Photo " +
                "FROM Product p " +
                "JOIN Category c ON c.ID = p.CategoryID " +
                "JOIN Manufacturer m ON m.ID = p.ManufacturerID " +
                "JOIN Supplier s ON s.ID = p.SupplierID " +
                "JOIN Unit u ON u.ID = p.UnitID " +
                "ORDER BY p.ID";
            using (SqlConnection connection = Database.CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var product = new ProductItem();
                        product.Id = Convert.ToInt32(reader["ID"]);
                        product.Article = ReadString(reader, "Article");
                        product.Title = ReadString(reader, "Title");
                        product.Category = ReadString(reader, "Category");
                        product.Description = ReadString(reader, "Description") ?? "";
                        product.Manufacturer = ReadString(reader, "Manufacturer");
                        product.Supplier = ReadString(reader, "Supplier");
                        product.Price = Convert.ToDecimal(reader["Price"]);
                        product.Unit = ReadString(reader, "Unit");
                        product.StockQuantity = Convert.ToInt32(reader["StockQuantity"]);
                        product.Discount = Convert.ToDecimal(reader["Discount"]);
                        product.Photo = ReadString(reader, "Photo");
                        products.Add(product);
                    }
                }
            }
            return products;
        }
        private static string ReadString(SqlDataReader reader, string column)
        {
            object value = reader[column];
            if (value == DBNull.Value)
            {
                return null;
            }
            return Convert.ToString(value);
        }
        public static List<LookupItem> GetCategories()
        {
            return GetLookup("SELECT ID, Title FROM Category ORDER BY Title");
        }
        public static List<LookupItem> GetSuppliers()
        {
            return GetLookup("SELECT ID, Title FROM Supplier ORDER BY Title");
        }
        public static List<string> GetManufacturerTitles()
        {
            return GetTitles("SELECT Title FROM Manufacturer ORDER BY Title");
        }
        public static List<string> GetUnitTitles()
        {
            return GetTitles("SELECT Title FROM Unit ORDER BY Title");
        }
        private static List<LookupItem> GetLookup(string sql)
        {
            var items = new List<LookupItem>();
            using (SqlConnection connection = Database.CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var item = new LookupItem();
                        item.Id = Convert.ToInt32(reader["ID"]);
                        item.Title = Convert.ToString(reader["Title"]);
                        items.Add(item);
                    }
                }
            }
            return items;
        }
        private static List<string> GetTitles(string sql)
        {
            var titles = new List<string>();
            using (SqlConnection connection = Database.CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        titles.Add(Convert.ToString(reader["Title"]));
                    }
                }
            }
            return titles;
        }
        public static ProductEditData GetProductForEdit(int productId)
        {
            const string sql =
                "SELECT p.ID, p.Article, p.Title, p.CategoryID, p.Description, m.Title AS Manufacturer, " +
                "p.SupplierID, p.Price, u.Title AS Unit, p.StockQuantity, p.Discount, p.Photo " +
                "FROM Product p " +
                "JOIN Manufacturer m ON m.ID = p.ManufacturerID " +
                "JOIN Unit u ON u.ID = p.UnitID " +
                "WHERE p.ID = @Id";
            using (SqlConnection connection = Database.CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Id", productId);
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }
                    var data = new ProductEditData();
                    data.Id = Convert.ToInt32(reader["ID"]);
                    data.Article = ReadString(reader, "Article");
                    data.Title = ReadString(reader, "Title");
                    data.CategoryId = Convert.ToInt32(reader["CategoryID"]);
                    data.Description = ReadString(reader, "Description") ?? "";
                    data.Manufacturer = ReadString(reader, "Manufacturer");
                    data.SupplierId = Convert.ToInt32(reader["SupplierID"]);
                    data.Price = Convert.ToDecimal(reader["Price"]);
                    data.Unit = ReadString(reader, "Unit");
                    data.StockQuantity = Convert.ToInt32(reader["StockQuantity"]);
                    data.Discount = Convert.ToDecimal(reader["Discount"]);
                    data.Photo = ReadString(reader, "Photo");
                    return data;
                }
            }
        }
        public static int SaveProduct(ProductEditData data)
        {
            using (SqlConnection connection = Database.CreateConnection())
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        int manufacturerId = GetOrCreateLookupId(connection, transaction, "Manufacturer", data.Manufacturer);
                        int unitId = GetOrCreateLookupId(connection, transaction, "Unit", data.Unit);
                        int productId = data.Id;
                        if (data.Id == 0)
                        {
                            const string insertSql =
                                "INSERT INTO Product (Article, Title, UnitID, Price, SupplierID, ManufacturerID, " +
                                "CategoryID, Discount, StockQuantity, Description, Photo) " +
                                "OUTPUT INSERTED.ID " +
                                "VALUES (@Article, @Title, @UnitID, @Price, @SupplierID, @ManufacturerID, " +
                                "@CategoryID, @Discount, @StockQuantity, @Description, @Photo)";
                            using (var command = new SqlCommand(insertSql, connection, transaction))
                            {
                                FillProductParameters(command, data, unitId, manufacturerId);
                                productId = Convert.ToInt32(command.ExecuteScalar());
                            }
                        }
                        else
                        {
                            const string updateSql =
                                "UPDATE Product SET Article = @Article, Title = @Title, UnitID = @UnitID, " +
                                "Price = @Price, SupplierID = @SupplierID, ManufacturerID = @ManufacturerID, " +
                                "CategoryID = @CategoryID, Discount = @Discount, StockQuantity = @StockQuantity, " +
                                "Description = @Description, Photo = @Photo WHERE ID = @Id";
                            using (var command = new SqlCommand(updateSql, connection, transaction))
                            {
                                FillProductParameters(command, data, unitId, manufacturerId);
                                command.Parameters.AddWithValue("@Id", data.Id);
                                command.ExecuteNonQuery();
                            }
                        }
                        transaction.Commit();
                        return productId;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
        private static void FillProductParameters(SqlCommand command, ProductEditData data, int unitId, int manufacturerId)
        {
            command.Parameters.AddWithValue("@Article", data.Article);
            command.Parameters.AddWithValue("@Title", data.Title);
            command.Parameters.AddWithValue("@UnitID", unitId);
            command.Parameters.AddWithValue("@SupplierID", data.SupplierId);
            command.Parameters.AddWithValue("@ManufacturerID", manufacturerId);
            command.Parameters.AddWithValue("@CategoryID", data.CategoryId);
            command.Parameters.AddWithValue("@StockQuantity", data.StockQuantity);
            AddDecimal(command, "@Price", data.Price, 10, 2);
            AddDecimal(command, "@Discount", data.Discount, 5, 2);
            object description = string.IsNullOrWhiteSpace(data.Description) ? (object)DBNull.Value : data.Description;
            object photo = string.IsNullOrWhiteSpace(data.Photo) ? (object)DBNull.Value : data.Photo;
            command.Parameters.AddWithValue("@Description", description);
            command.Parameters.AddWithValue("@Photo", photo);
        }
        private static void AddDecimal(SqlCommand command, string name, decimal value, byte precision, byte scale)
        {
            SqlParameter parameter = command.Parameters.Add(name, SqlDbType.Decimal);
            parameter.Precision = precision;
            parameter.Scale = scale;
            parameter.Value = value;
        }
        private static int GetOrCreateLookupId(SqlConnection connection, SqlTransaction transaction, string table, string title)
        {
            using (var select = new SqlCommand("SELECT ID FROM " + table + " WHERE Title = @Title", connection, transaction))
            {
                select.Parameters.AddWithValue("@Title", title);
                object existingId = select.ExecuteScalar();
                if (existingId != null)
                {
                    return Convert.ToInt32(existingId);
                }
            }
            using (var insert = new SqlCommand(
                "INSERT INTO " + table + " (Title) OUTPUT INSERTED.ID VALUES (@Title)", connection, transaction))
            {
                insert.Parameters.AddWithValue("@Title", title);
                return Convert.ToInt32(insert.ExecuteScalar());
            }
        }
        public static bool ArticleExists(string article, int excludeProductId)
        {
            return ExecuteCount(
                "SELECT COUNT(*) FROM Product WHERE Article = @Article AND ID <> @Id",
                new SqlParameter("@Article", article),
                new SqlParameter("@Id", excludeProductId)) > 0;
        }
        public static bool IsProductInOrders(int productId)
        {
            return ExecuteCount(
                "SELECT COUNT(*) FROM OrderItem WHERE ProductID = @Id",
                new SqlParameter("@Id", productId)) > 0;
        }
        public static int CountProductsWithPhoto(string photo, int excludeProductId)
        {
            return ExecuteCount(
                "SELECT COUNT(*) FROM Product WHERE Photo = @Photo AND ID <> @Id",
                new SqlParameter("@Photo", photo),
                new SqlParameter("@Id", excludeProductId));
        }
        public static void DeleteProduct(int productId)
        {
            using (SqlConnection connection = Database.CreateConnection())
            using (var command = new SqlCommand("DELETE FROM Product WHERE ID = @Id", connection))
            {
                command.Parameters.AddWithValue("@Id", productId);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }
        private static int ExecuteCount(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection connection = Database.CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddRange(parameters);
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }
    }
}
