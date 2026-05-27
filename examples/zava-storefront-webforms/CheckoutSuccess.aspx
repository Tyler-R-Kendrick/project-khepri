<%@ Page Title="Order Successful" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="CheckoutSuccess.aspx.cs" Inherits="CheckoutSuccess" %>
<asp:Content ID="Title" ContentPlaceHolderID="TitleContent" runat="server">Order Successful</asp:Content>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <div class="success-panel">
        <div class="legacy-checkmark">OK</div>
        <h1>Order Successful!</h1>
        <p>Thank you for your purchase. Your order has been successfully processed.</p>
        <asp:Panel ID="ReceiptPanel" runat="server" CssClass="receipt-panel" Visible="false">
            <table>
                <tr>
                    <td>Order:</td>
                    <td><asp:Literal ID="OrderIdLiteral" runat="server" /></td>
                </tr>
                <tr>
                    <td>Items:</td>
                    <td><asp:Literal ID="ReceiptItemsLiteral" runat="server" /></td>
                </tr>
                <tr>
                    <td>Total:</td>
                    <td><asp:Literal ID="ReceiptTotalLiteral" runat="server" /></td>
                </tr>
            </table>
        </asp:Panel>
        <a class="legacy-link-button" href="Default.aspx">Continue Shopping</a>
    </div>
</asp:Content>
