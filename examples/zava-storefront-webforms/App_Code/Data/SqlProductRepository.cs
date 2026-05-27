using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using ZavaStorefrontLegacy.Models;

namespace ZavaStorefrontLegacy.Data
{
    public sealed class SqlProductRepository : IProductRepository
    {
        private readonly string connectionString;

        public SqlProductRepository()
            : this(ConfigurationManager.ConnectionStrings["ZavaStorefront"].ConnectionString)
        {
        }

        public SqlProductRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public IList<Product> GetAllProducts()
        {
            var products = new List<Product>();
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("SELECT ProductId, Name, Description, Price, ImageUrl FROM dbo.Products ORDER BY ProductId", connection))
            {
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        products.Add(ReadProduct(reader));
                    }
                }
            }

            return products;
        }

        public Product GetProductById(int id)
        {
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("SELECT ProductId, Name, Description, Price, ImageUrl FROM dbo.Products WHERE ProductId = @ProductId", connection))
            {
                command.Parameters.AddWithValue("@ProductId", id);
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    return reader.Read() ? ReadProduct(reader) : null;
                }
            }
        }

        private static Product ReadProduct(SqlDataReader reader)
        {
            return new Product
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Description = reader.GetString(2),
                Price = reader.GetDecimal(3),
                ImageUrl = reader.GetString(4)
            };
        }
    }
}
