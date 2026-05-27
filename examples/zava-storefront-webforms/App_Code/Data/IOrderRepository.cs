using System.Collections.Generic;
using ZavaStorefrontLegacy.Models;

namespace ZavaStorefrontLegacy.Data
{
    public interface IOrderRepository
    {
        OrderReceipt SaveOrder(IList<CartItem> items);
    }
}
