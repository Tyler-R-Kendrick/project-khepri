using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ZavaStorefrontLegacy.Data;
using ZavaStorefrontLegacy.Models;
using ZavaStorefrontLegacy.Services;

namespace ZavaStorefrontLegacy.Tests
{
    internal static class Program
    {
        private static int Main()
        {
            var tests = new List<Action>
            {
                ProductSeedMatchesMicrosoftSourceCatalog,
                CartAddsDuplicatesUpdatesRemovesAndTotalsLikeSource,
                CheckoutClearsCartAndCreatesReceipt,
                SqlSchemaSeedsEveryProductAndUsesSqlExpressDatabaseName
            };

            var failures = 0;
            foreach (var test in tests)
            {
                try
                {
                    test();
                    Console.WriteLine("PASS " + test.Method.Name);
                }
                catch (Exception ex)
                {
                    failures++;
                    Console.WriteLine("FAIL " + test.Method.Name + ": " + ex.Message);
                }
            }

            Console.WriteLine("Tests run: " + tests.Count + ", Failures: " + failures);
            return failures == 0 ? 0 : 1;
        }

        private static void ProductSeedMatchesMicrosoftSourceCatalog()
        {
            var products = ProductSeed.All().ToList();

            AssertEqual(10, products.Count, "product count");
            AssertProduct(products[0], 1, "Wireless Noise-Canceling Headphones", 199.99m, "https://picsum.photos/id/1010/200/200");
            AssertProduct(products[1], 2, "Smart Fitness Watch", 149.95m, "https://picsum.photos/id/1025/200/200");
            AssertProduct(products[2], 3, "4K Action Camera", 129.50m, "https://picsum.photos/id/1003/200/200");
            AssertProduct(products[3], 4, "Bluetooth Speaker", 89.99m, "https://picsum.photos/id/103/200/200");
            AssertProduct(products[4], 5, "Laptop Stand", 39.95m, "https://picsum.photos/id/1050/200/200");
            AssertProduct(products[5], 6, "Mechanical Keyboard", 99.00m, "https://picsum.photos/id/1070/200/200");
            AssertProduct(products[6], 7, "Ergonomic Office Chair", 249.00m, "https://picsum.photos/id/1080/200/200");
            AssertProduct(products[7], 8, "USB-C Hub Docking Station", 59.99m, "https://picsum.photos/id/109/200/200");
            AssertProduct(products[8], 9, "Smart LED Light Bulb", 24.99m, "https://picsum.photos/id/110/200/200");
            AssertProduct(products[9], 10, "Electric Standing Desk", 499.00m, "https://picsum.photos/id/111/200/200");
        }

        private static void CartAddsDuplicatesUpdatesRemovesAndTotalsLikeSource()
        {
            var service = new CartService(new InMemoryProductRepository(ProductSeed.All()));
            var state = new Dictionary<int, int>();

            service.AddToCart(state, 1);
            service.AddToCart(state, 1);
            service.AddToCart(state, 4);

            AssertEqual(3, service.GetCartItemCount(state), "cart item count after duplicate add");
            AssertEqual(489.97m, service.GetCartTotal(state), "cart total after add");

            service.UpdateQuantity(state, 1, 4);
            AssertEqual(5, service.GetCartItemCount(state), "cart item count after update");
            AssertEqual(889.95m, service.GetCartTotal(state), "cart total after update");

            service.UpdateQuantity(state, 4, 0);
            AssertEqual(4, service.GetCartItemCount(state), "cart item count after zero update removes");
            AssertEqual(799.96m, service.GetCartTotal(state), "cart total after zero update removes");

            service.RemoveFromCart(state, 1);
            AssertEqual(0, service.GetCartItemCount(state), "cart item count after remove");
            AssertEqual(0m, service.GetCartTotal(state), "cart total after remove");

            service.AddToCart(state, 999);
            AssertEqual(0, service.GetCartItemCount(state), "missing product add is ignored");
        }

        private static void CheckoutClearsCartAndCreatesReceipt()
        {
            var products = new InMemoryProductRepository(ProductSeed.All());
            var orders = new InMemoryOrderRepository();
            var service = new CartService(products);
            var state = new Dictionary<int, int>();

            service.AddToCart(state, 2);
            service.AddToCart(state, 8);
            var receipt = service.Checkout(state, orders);

            AssertEqual(2, receipt.ItemCount, "receipt item count");
            AssertEqual(209.94m, receipt.Total, "receipt total");
            AssertEqual(0, service.GetCartItemCount(state), "cart clears after checkout");
            AssertEqual(1, orders.Receipts.Count, "receipt persisted");
        }

        private static void SqlSchemaSeedsEveryProductAndUsesSqlExpressDatabaseName()
        {
            var schemaPath = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "App_Data", "schema.sql"));
            var schema = File.ReadAllText(schemaPath);

            AssertContains(schema, "CREATE DATABASE [ZavaStorefrontLegacy]");
            AssertContains(schema, "CREATE TABLE [dbo].[Products]");
            AssertContains(schema, "CREATE TABLE [dbo].[Orders]");
            AssertContains(schema, "CREATE TABLE [dbo].[OrderItems]");

            foreach (var product in ProductSeed.All())
            {
                AssertContains(schema, product.Name.Replace("'", "''"));
            }
        }

        private static void AssertProduct(Product product, int id, string name, decimal price, string imageUrl)
        {
            AssertEqual(id, product.Id, name + " id");
            AssertEqual(name, product.Name, name + " name");
            AssertEqual(price, product.Price, name + " price");
            AssertEqual(imageUrl, product.ImageUrl, name + " image");
            if (String.IsNullOrWhiteSpace(product.Description))
            {
                throw new InvalidOperationException(name + " description is empty");
            }
        }

        private static void AssertContains(string text, string expected)
        {
            if (text.IndexOf(expected, StringComparison.Ordinal) < 0)
            {
                throw new InvalidOperationException("Expected to find '" + expected + "'");
            }
        }

        private static void AssertEqual<T>(T expected, T actual, string label)
        {
            if (!EqualityComparer<T>.Default.Equals(expected, actual))
            {
                throw new InvalidOperationException(label + ": expected " + expected + ", got " + actual);
            }
        }
    }

    internal sealed class InMemoryProductRepository : IProductRepository
    {
        private readonly List<Product> products;

        public InMemoryProductRepository(IEnumerable<Product> products)
        {
            this.products = products.ToList();
        }

        public IList<Product> GetAllProducts()
        {
            return products.ToList();
        }

        public Product GetProductById(int id)
        {
            return products.FirstOrDefault(product => product.Id == id);
        }
    }

    internal sealed class InMemoryOrderRepository : IOrderRepository
    {
        public readonly List<OrderReceipt> Receipts = new List<OrderReceipt>();

        public OrderReceipt SaveOrder(IList<CartItem> items)
        {
            var receipt = OrderReceipt.FromItems(Receipts.Count + 1, DateTime.UtcNow, items);
            Receipts.Add(receipt);
            return receipt;
        }
    }
}
