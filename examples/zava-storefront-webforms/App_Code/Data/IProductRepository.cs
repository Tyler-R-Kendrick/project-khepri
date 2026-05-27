using System.Collections.Generic;
using ZavaStorefrontLegacy.Models;

namespace ZavaStorefrontLegacy.Data
{
    public interface IProductRepository
    {
        IList<Product> GetAllProducts();
        Product GetProductById(int id);
    }
}
