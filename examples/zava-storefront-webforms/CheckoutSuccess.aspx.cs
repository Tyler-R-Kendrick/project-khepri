using System;
using ZavaStorefrontLegacy.Models;

public partial class CheckoutSuccess : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        var receipt = Session["LastOrderReceipt"] as OrderReceipt;
        if (receipt == null)
        {
            ReceiptPanel.Visible = false;
            return;
        }

        ReceiptPanel.Visible = true;
        OrderIdLiteral.Text = receipt.OrderId.ToString();
        ReceiptItemsLiteral.Text = receipt.ItemCount.ToString();
        ReceiptTotalLiteral.Text = receipt.Total.ToString("C");
    }
}
