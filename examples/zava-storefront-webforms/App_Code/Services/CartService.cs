using System.Collections.Generic;
using System.Linq;
using ZavaStorefrontLegacy.Data;
using ZavaStorefrontLegacy.Models;

namespace ZavaStorefrontLegacy.Services
{
    public sealed class CartService
    {
        private readonly IProductRepository productRepository;

        public CartService(IProductRepository productRepository)
        {
            this.productRepository = productRepository;
        }

        public IList<CartItem> GetCart(IDictionary<int, int> state)
        {
            var cart = new List<CartItem>();
            foreach (var pair in state.OrderBy(item => item.Key))
            {
                var product = productRepository.GetProductById(pair.Key);
                if (product != null && pair.Value > 0)
                {
                    cart.Add(new CartItem
                    {
                        Product = product,
                        Quantity = pair.Value
                    });
                }
            }

            return cart;
        }

        public void AddToCart(IDictionary<int, int> state, int productId)
        {
            if (productRepository.GetProductById(productId) == null)
            {
                return;
            }

            state[productId] = state.ContainsKey(productId) ? state[productId] + 1 : 1;
        }

        public void UpdateQuantity(IDictionary<int, int> state, int productId, int quantity)
        {
            if (!state.ContainsKey(productId))
            {
                return;
            }

            if (quantity <= 0)
            {
                state.Remove(productId);
                return;
            }

            state[productId] = quantity;
        }

        public void RemoveFromCart(IDictionary<int, int> state, int productId)
        {
            if (state.ContainsKey(productId))
            {
                state.Remove(productId);
            }
        }

        public OrderReceipt Checkout(IDictionary<int, int> state, IOrderRepository orderRepository)
        {
            var cart = GetCart(state);
            var receipt = orderRepository.SaveOrder(cart);
            ClearCart(state);
            return receipt;
        }

        public void ClearCart(IDictionary<int, int> state)
        {
            state.Clear();
        }

        public int GetCartItemCount(IDictionary<int, int> state)
        {
            return state.Values.Sum();
        }

        public decimal GetCartTotal(IDictionary<int, int> state)
        {
            return GetCart(state).Sum(item => item.Subtotal);
        }
    }
}
