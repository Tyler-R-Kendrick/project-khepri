using System.Collections.Generic;
using System.Web.SessionState;

namespace ZavaStorefrontLegacy.Web
{
    public static class SessionCart
    {
        private const string CartSessionKey = "ShoppingCart";

        public static IDictionary<int, int> GetState(HttpSessionState session)
        {
            var cart = session[CartSessionKey] as Dictionary<int, int>;
            if (cart == null)
            {
                cart = new Dictionary<int, int>();
                session[CartSessionKey] = cart;
            }

            return cart;
        }
    }
}
