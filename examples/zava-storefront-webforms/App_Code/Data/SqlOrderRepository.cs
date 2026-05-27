using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using ZavaStorefrontLegacy.Models;

namespace ZavaStorefrontLegacy.Data
{
    public sealed class SqlOrderRepository : IOrderRepository
    {
        private readonly string connectionString;

        public SqlOrderRepository()
            : this(ConfigurationManager.ConnectionStrings["ZavaStorefront"].ConnectionString)
        {
        }

        public SqlOrderRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public OrderReceipt SaveOrder(IList<CartItem> items)
        {
            var receipt = OrderReceipt.FromItems(0, DateTime.UtcNow, items);

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        var orderId = InsertOrder(connection, transaction, receipt);
                        foreach (var item in items)
                        {
                            InsertOrderItem(connection, transaction, orderId, item);
                        }

                        transaction.Commit();
                        receipt.OrderId = orderId;
                        return receipt;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        private static int InsertOrder(SqlConnection connection, SqlTransaction transaction, OrderReceipt receipt)
        {
            using (var command = new SqlCommand(
                "INSERT INTO dbo.Orders (OrderedAtUtc, ItemCount, Total) VALUES (@OrderedAtUtc, @ItemCount, @Total); SELECT CAST(SCOPE_IDENTITY() AS int);",
                connection,
                transaction))
            {
                command.Parameters.AddWithValue("@OrderedAtUtc", receipt.OrderedAtUtc);
                command.Parameters.AddWithValue("@ItemCount", receipt.ItemCount);
                command.Parameters.AddWithValue("@Total", receipt.Total);
                return (int)command.ExecuteScalar();
            }
        }

        private static void InsertOrderItem(SqlConnection connection, SqlTransaction transaction, int orderId, CartItem item)
        {
            using (var command = new SqlCommand(
                "INSERT INTO dbo.OrderItems (OrderId, ProductId, ProductName, UnitPrice, Quantity, Subtotal) VALUES (@OrderId, @ProductId, @ProductName, @UnitPrice, @Quantity, @Subtotal)",
                connection,
                transaction))
            {
                command.Parameters.AddWithValue("@OrderId", orderId);
                command.Parameters.AddWithValue("@ProductId", item.Product.Id);
                command.Parameters.AddWithValue("@ProductName", item.Product.Name);
                command.Parameters.AddWithValue("@UnitPrice", item.Product.Price);
                command.Parameters.AddWithValue("@Quantity", item.Quantity);
                command.Parameters.AddWithValue("@Subtotal", item.Subtotal);
                command.ExecuteNonQuery();
            }
        }
    }
}
