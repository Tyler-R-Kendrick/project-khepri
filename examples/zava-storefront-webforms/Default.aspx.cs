using System;
using System.Web.UI.WebControls;
using ZavaStorefrontLegacy.Services;
using ZavaStorefrontLegacy.Web;

public partial class _Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindProducts();
        }
    }

    protected void ProductRepeater_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName != "Buy")
        {
            return;
        }

        int productId;
        if (!Int32.TryParse(Convert.ToString(e.CommandArgument), out productId))
        {
            return;
        }

        var cartService = new CartService(RepositoryFactory.CreateProductRepository());
        cartService.AddToCart(SessionCart.GetState(Session), productId);
        Response.Redirect("~/Default.aspx", false);
    }

    private void BindProducts()
    {
        try
        {
            ProductRepeater.DataSource = RepositoryFactory.CreateProductRepository().GetAllProducts();
            ProductRepeater.DataBind();
            ProductsPanel.Visible = true;
            DataErrorPanel.Visible = false;
        }
        catch (Exception ex)
        {
            ProductsPanel.Visible = false;
            DataErrorPanel.Visible = true;
            DataErrorLiteral.Text = " " + Server.HtmlEncode(ex.Message);
        }
    }
}
