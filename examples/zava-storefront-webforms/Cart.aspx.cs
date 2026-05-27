using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using ZavaStorefrontLegacy.Models;
using ZavaStorefrontLegacy.Services;
using ZavaStorefrontLegacy.Web;

public partial class Cart : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindCart();
        }
    }

    protected void CartRepeater_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        int productId;
        if (!Int32.TryParse(Convert.ToString(e.CommandArgument), out productId))
        {
            return;
        }

        var cartService = new CartService(RepositoryFactory.CreateProductRepository());
        var state = SessionCart.GetState(Session);

        if (e.CommandName == "RemoveFromCart")
        {
            cartService.RemoveFromCart(state, productId);
            Response.Redirect("~/Cart.aspx", false);
            return;
        }

        if (e.CommandName == "UpdateQuantity")
        {
            var quantityBox = e.Item.FindControl("QuantityTextBox") as TextBox;
            int quantity;
            if (quantityBox != null && Int32.TryParse(quantityBox.Text, out quantity))
            {
                cartService.UpdateQuantity(state, productId, quantity);
            }

            Response.Redirect("~/Cart.aspx", false);
        }
    }

    protected void CheckoutButton_Click(object sender, EventArgs e)
    {
        try
        {
            var cartService = new CartService(RepositoryFactory.CreateProductRepository());
            var receipt = cartService.Checkout(SessionCart.GetState(Session), RepositoryFactory.CreateOrderRepository());
            Session["LastOrderReceipt"] = receipt;
            Response.Redirect("~/CheckoutSuccess.aspx", false);
        }
        catch (Exception ex)
        {
            CartErrorPanel.Visible = true;
            CartErrorLiteral.Text = " " + Server.HtmlEncode(ex.Message);
            BindCart();
        }
    }

    private void BindCart()
    {
        try
        {
            var cartService = new CartService(RepositoryFactory.CreateProductRepository());
            IList<CartItem> cart = cartService.GetCart(SessionCart.GetState(Session));
            CartRepeater.DataSource = cart;
            CartRepeater.DataBind();

            var itemCount = cartService.GetCartItemCount(SessionCart.GetState(Session));
            EmptyCartPanel.Visible = itemCount == 0;
            CartPanel.Visible = itemCount > 0;
            ItemsLiteral.Text = itemCount.ToString();
            TotalLiteral.Text = cartService.GetCartTotal(SessionCart.GetState(Session)).ToString("C");
        }
        catch (Exception ex)
        {
            EmptyCartPanel.Visible = false;
            CartPanel.Visible = false;
            CartErrorPanel.Visible = true;
            CartErrorLiteral.Text = " " + Server.HtmlEncode(ex.Message);
        }
    }
}
