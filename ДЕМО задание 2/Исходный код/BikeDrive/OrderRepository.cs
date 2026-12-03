using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace BikeDrive
{
    public static class OrderRepository
    {
        public static List<OrderListItem> GetOrders()
        {
            Dictionary<int, string> itemsTexts = GetItemsTexts();
            var orders = new List<OrderListItem>();
            const string sql =
                "SELECT o.ID, o.OrderDate, o.DeliveryDate, s.Title AS StatusTitle, pp.Address " +
                "FROM CustomerOrder o " +
                "JOIN OrderStatus s ON s.ID = o.OrderStatusID " +
                "JOIN PickupPoint pp ON pp.ID = o.PickupPointID " +
                "ORDER BY o.ID";
            using (SqlConnection connection = Database.CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var order = new OrderListItem();
                        order.Id = Convert.ToInt32(reader["ID"]);
                        order.StatusTitle = Convert.ToString(reader["StatusTitle"]);
                        order.PickupAddress = Convert.ToString(reader["Address"]);
                        order.OrderDate = Convert.ToDateTime(reader["OrderDate"]);
                        order.DeliveryDate = Convert.ToDateTime(reader["DeliveryDate"]);
                        string itemsText;
                        itemsTexts.TryGetValue(order.Id, out itemsText);
                        order.ItemsText = itemsText ?? "";
                        orders.Add(order);
                    }
                }
            }
            return orders;
        }
        private static Dictionary<int, string> GetItemsTexts()
        {
            var parts = new Dictionary<int, List<string>>();
            const string sql =
                "SELECT oi.OrderID, p.Article, oi.Quantity " +
                "FROM OrderItem oi " +
                "JOIN Product p ON p.ID = oi.ProductID " +
                "ORDER BY oi.OrderID, oi.ProductID";
            using (SqlConnection connection = Database.CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int orderId = Convert.ToInt32(reader["OrderID"]);
                        if (!parts.ContainsKey(orderId))
                        {
                            parts[orderId] = new List<string>();
                        }
                        parts[orderId].Add(Convert.ToString(reader["Article"]));
                        parts[orderId].Add(Convert.ToString(reader["Quantity"]));
                    }
                }
            }
            var result = new Dictionary<int, string>();
            foreach (KeyValuePair<int, List<string>> pair in parts)
            {
                result[pair.Key] = string.Join(", ", pair.Value);
            }
            return result;
        }
        public static OrderEditData GetOrderForEdit(int orderId)
        {
            const string sql =
                "SELECT ID, OrderDate, DeliveryDate, PickupPointID, UserID, ReceiveCode, OrderStatusID " +
                "FROM CustomerOrder WHERE ID = @Id";
            using (SqlConnection connection = Database.CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Id", orderId);
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }
                    var data = new OrderEditData();
                    data.Id = Convert.ToInt32(reader["ID"]);
                    data.OrderDate = Convert.ToDateTime(reader["OrderDate"]);
                    data.DeliveryDate = Convert.ToDateTime(reader["DeliveryDate"]);
                    data.PickupPointId = Convert.ToInt32(reader["PickupPointID"]);
                    data.UserId = Convert.ToInt32(reader["UserID"]);
                    data.ReceiveCode = Convert.ToInt32(reader["ReceiveCode"]);
                    data.OrderStatusId = Convert.ToInt32(reader["OrderStatusID"]);
                    string itemsText;
                    GetItemsTexts().TryGetValue(orderId, out itemsText);
                    data.ItemsText = itemsText ?? "";
                    return data;
                }
            }
        }
        public static void SaveOrder(OrderEditData data, List<OrderLine> lines)
        {
            using (SqlConnection connection = Database.CreateConnection())
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        int orderId = data.Id;
                        if (data.Id == 0)
                        {
                            const string insertSql =
                                "INSERT INTO CustomerOrder (OrderDate, DeliveryDate, PickupPointID, UserID, ReceiveCode, OrderStatusID) " +
                                "OUTPUT INSERTED.ID " +
                                "VALUES (@OrderDate, @DeliveryDate, @PickupPointID, @UserID, @ReceiveCode, @OrderStatusID)";
                            using (var command = new SqlCommand(insertSql, connection, transaction))
                            {
                                FillOrderParameters(command, data);
                                orderId = Convert.ToInt32(command.ExecuteScalar());
                            }
                        }
                        else
                        {
                            const string updateSql =
                                "UPDATE CustomerOrder SET OrderDate = @OrderDate, DeliveryDate = @DeliveryDate, " +
                                "PickupPointID = @PickupPointID, UserID = @UserID, ReceiveCode = @ReceiveCode, " +
                                "OrderStatusID = @OrderStatusID WHERE ID = @Id";
                            using (var command = new SqlCommand(updateSql, connection, transaction))
                            {
                                FillOrderParameters(command, data);
                                command.Parameters.AddWithValue("@Id", data.Id);
                                command.ExecuteNonQuery();
                            }
                        }
                        using (var delete = new SqlCommand("DELETE FROM OrderItem WHERE OrderID = @OrderID", connection, transaction))
                        {
                            delete.Parameters.AddWithValue("@OrderID", orderId);
                            delete.ExecuteNonQuery();
                        }
                        foreach (OrderLine line in lines)
                        {
                            const string itemSql = "INSERT INTO OrderItem (OrderID, ProductID, Quantity) VALUES (@OrderID, @ProductID, @Quantity)";
                            using (var insert = new SqlCommand(itemSql, connection, transaction))
                            {
                                insert.Parameters.AddWithValue("@OrderID", orderId);
                                insert.Parameters.AddWithValue("@ProductID", line.ProductId);
                                insert.Parameters.AddWithValue("@Quantity", line.Quantity);
                                insert.ExecuteNonQuery();
                            }
                        }
                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
        private static void FillOrderParameters(SqlCommand command, OrderEditData data)
        {
            command.Parameters.Add("@OrderDate", SqlDbType.Date).Value = data.OrderDate.Date;
            command.Parameters.Add("@DeliveryDate", SqlDbType.Date).Value = data.DeliveryDate.Date;
            command.Parameters.AddWithValue("@PickupPointID", data.PickupPointId);
            command.Parameters.AddWithValue("@UserID", data.UserId);
            command.Parameters.AddWithValue("@ReceiveCode", data.ReceiveCode);
            command.Parameters.AddWithValue("@OrderStatusID", data.OrderStatusId);
        }
        public static void DeleteOrder(int orderId)
        {
            using (SqlConnection connection = Database.CreateConnection())
            using (var command = new SqlCommand("DELETE FROM CustomerOrder WHERE ID = @Id", connection))
            {
                command.Parameters.AddWithValue("@Id", orderId);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }
        public static int GetNextReceiveCode()
        {
            using (SqlConnection connection = Database.CreateConnection())
            using (var command = new SqlCommand("SELECT ISNULL(MAX(ReceiveCode), 900) + 1 FROM CustomerOrder", connection))
            {
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }
        public static List<LookupItem> GetOrderStatuses()
        {
            return GetLookup("SELECT ID, Title FROM OrderStatus ORDER BY ID");
        }
        public static List<LookupItem> GetPickupPoints()
        {
            return GetLookup("SELECT ID, Address AS Title FROM PickupPoint ORDER BY ID");
        }
        public static List<LookupItem> GetUsers()
        {
            return GetLookup("SELECT ID, FullName AS Title FROM AppUser ORDER BY FullName");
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
        public static Dictionary<string, int> GetProductIdsByArticle()
        {
            var result = new Dictionary<string, int>();
            using (SqlConnection connection = Database.CreateConnection())
            using (var command = new SqlCommand("SELECT ID, Article FROM Product", connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string article = Convert.ToString(reader["Article"]);
                        result[NormalizeArticle(article)] = Convert.ToInt32(reader["ID"]);
                    }
                }
            }
            return result;
        }
        public static string NormalizeArticle(string article)
        {
            var builder = new StringBuilder();
            foreach (char symbol in article.Trim().ToUpperInvariant())
            {
                builder.Append(ToLatinLookalike(symbol));
            }
            return builder.ToString();
        }
        private static char ToLatinLookalike(char symbol)
        {
            switch (symbol)
            {
                case '\u0410': return 'A';
                case '\u0412': return 'B';
                case '\u0415': return 'E';
                case '\u041A': return 'K';
                case '\u041C': return 'M';
                case '\u041D': return 'H';
                case '\u041E': return 'O';
                case '\u0420': return 'P';
                case '\u0421': return 'C';
                case '\u0422': return 'T';
                case '\u0425': return 'X';
                default: return symbol;
            }
        }
    }
}
