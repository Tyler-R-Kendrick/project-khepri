using System;
using System.Collections.Generic;
using System.Linq;

namespace ZavaStorefrontLegacy.Models
{
    public sealed class OrderReceipt
    {
        public int OrderId { get; set; }
        public DateTime OrderedAtUtc { get; set; }
        public IList<CartItem> Items { get; set; }
        public int ItemCount { get; set; }
        public decimal Total { get; set; }

        public static OrderReceipt FromItems(int orderId, DateTime orderedAtUtc, IList<CartItem> items)
        {
            var copiedItems = items.Select(item => new CartItem
            {
                Product = item.Product,
                Quantity = item.Quantity
            }).ToList();

            return new OrderReceipt
            {
                OrderId = orderId,
                OrderedAtUtc = orderedAtUtc,
                Items = copiedItems,
                ItemCount = copiedItems.Sum(item => item.Quantity),
                Total = copiedItems.Sum(item => item.Subtotal)
            };
        }
    }
}
