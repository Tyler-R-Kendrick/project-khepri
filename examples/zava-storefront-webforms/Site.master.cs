using System;
using ZavaStorefrontLegacy.Services;
using ZavaStorefrontLegacy.Web;

public partial class SiteMaster : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        var state = SessionCart.GetState(Session);
        var cartService = new CartService(RepositoryFactory.CreateProductRepository());
        var count = cartService.GetCartItemCount(state);
        CartCountLiteral.Text = count > 0 ? "(" + count + ")" : "(0)";

        var startupError = Application["SqlExpressStartupError"] as string;
        if (String.IsNullOrEmpty(startupError))
        {
            SqlStatusLiteral.Text = "SQL Express catalog: ZavaStorefrontLegacy";
        }
        else
        {
            SqlStatusLiteral.Text = "SQL Express unavailable: " + Server.HtmlEncode(startupError);
        }
    }
}
