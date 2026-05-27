using ZavaStorefrontLegacy.Data;

namespace ZavaStorefrontLegacy.Web
{
    public static class RepositoryFactory
    {
        public static IProductRepository CreateProductRepository()
        {
            return new SqlProductRepository();
        }

        public static IOrderRepository CreateOrderRepository()
        {
            return new SqlOrderRepository();
        }
    }
}
