namespace ZavaStorefrontLegacy.Models
{
    public sealed class CartItem
    {
        public Product Product { get; set; }
        public int Quantity { get; set; }

        public decimal Subtotal
        {
            get { return Product == null ? 0m : Product.Price * Quantity; }
        }
    }
}
