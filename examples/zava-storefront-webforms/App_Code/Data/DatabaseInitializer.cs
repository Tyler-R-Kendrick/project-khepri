using System.Configuration;
using System.Data.SqlClient;

namespace ZavaStorefrontLegacy.Data
{
    public static class DatabaseInitializer
    {
        public static void EnsureDatabase()
        {
            var configured = ConfigurationManager.ConnectionStrings["ZavaStorefront"].ConnectionString;
            EnsureDatabase(configured);
        }

        public static void EnsureDatabase(string connectionString)
        {
            var builder = new SqlConnectionStringBuilder(connectionString);
            var databaseName = builder.InitialCatalog;
            builder.InitialCatalog = "master";

            using (var connection = new SqlConnection(builder.ConnectionString))
            {
                connection.Open();
                ExecuteNonQuery(connection, "IF DB_ID(N'" + EscapeSqlLiteral(databaseName) + "') IS NULL CREATE DATABASE [" + EscapeSqlIdentifier(databaseName) + "]");
            }

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                ExecuteNonQuery(connection, ProductsTableSql());
                ExecuteNonQuery(connection, OrdersTableSql());
                ExecuteNonQuery(connection, OrderItemsTableSql());
                SeedProducts(connection);
            }
        }

        private static void SeedProducts(SqlConnection connection)
        {
            foreach (var product in ProductSeed.All())
            {
                using (var command = new SqlCommand(
                    "IF NOT EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId = @ProductId) " +
                    "INSERT INTO dbo.Products (ProductId, Name, Description, Price, ImageUrl) VALUES (@ProductId, @Name, @Description, @Price, @ImageUrl) " +
                    "ELSE UPDATE dbo.Products SET Name = @Name, Description = @Description, Price = @Price, ImageUrl = @ImageUrl WHERE ProductId = @ProductId",
                    connection))
                {
                    command.Parameters.AddWithValue("@ProductId", product.Id);
                    command.Parameters.AddWithValue("@Name", product.Name);
                    command.Parameters.AddWithValue("@Description", product.Description);
                    command.Parameters.AddWithValue("@Price", product.Price);
                    command.Parameters.AddWithValue("@ImageUrl", product.ImageUrl);
                    command.ExecuteNonQuery();
                }
            }
        }

        private static string ProductsTableSql()
        {
            return "IF OBJECT_ID(N'dbo.Products', N'U') IS NULL " +
                   "CREATE TABLE dbo.Products (" +
                   "ProductId int NOT NULL CONSTRAINT PK_Products PRIMARY KEY, " +
                   "Name nvarchar(200) NOT NULL, " +
                   "Description nvarchar(1000) NOT NULL, " +
                   "Price decimal(18,2) NOT NULL, " +
                   "ImageUrl nvarchar(500) NOT NULL)";
        }

        private static string OrdersTableSql()
        {
            return "IF OBJECT_ID(N'dbo.Orders', N'U') IS NULL " +
                   "CREATE TABLE dbo.Orders (" +
                   "OrderId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Orders PRIMARY KEY, " +
                   "OrderedAtUtc datetime NOT NULL, " +
                   "ItemCount int NOT NULL, " +
                   "Total decimal(18,2) NOT NULL)";
        }

        private static string OrderItemsTableSql()
        {
            return "IF OBJECT_ID(N'dbo.OrderItems', N'U') IS NULL " +
                   "CREATE TABLE dbo.OrderItems (" +
                   "OrderItemId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_OrderItems PRIMARY KEY, " +
                   "OrderId int NOT NULL, " +
                   "ProductId int NOT NULL, " +
                   "ProductName nvarchar(200) NOT NULL, " +
                   "UnitPrice decimal(18,2) NOT NULL, " +
                   "Quantity int NOT NULL, " +
                   "Subtotal decimal(18,2) NOT NULL, " +
                   "CONSTRAINT FK_OrderItems_Orders FOREIGN KEY (OrderId) REFERENCES dbo.Orders(OrderId))";
        }

        private static void ExecuteNonQuery(SqlConnection connection, string sql)
        {
            using (var command = new SqlCommand(sql, connection))
            {
                command.ExecuteNonQuery();
            }
        }

        private static string EscapeSqlLiteral(string value)
        {
            return value.Replace("'", "''");
        }

        private static string EscapeSqlIdentifier(string value)
        {
            return value.Replace("]", "]]");
        }
    }
}
