<%@ Page Title="Shopping Cart" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Cart.aspx.cs" Inherits="Cart" %>
<%@ Import Namespace="ZavaStorefrontLegacy.Models" %>
<asp:Content ID="Title" ContentPlaceHolderID="TitleContent" runat="server">Shopping Cart</asp:Content>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Shopping Cart</h1>
    <asp:Panel ID="CartErrorPanel" runat="server" CssClass="legacy-error" Visible="false">
        <strong>Cart operation failed.</strong>
        <asp:Literal ID="CartErrorLiteral" runat="server" />
    </asp:Panel>
    <asp:Panel ID="EmptyCartPanel" runat="server" CssClass="empty-box">
        <h2>Your cart is empty</h2>
        <p>Start shopping to add items to your cart.</p>
        <a class="legacy-link-button" href="Default.aspx">Continue Shopping</a>
    </asp:Panel>
    <asp:Panel ID="CartPanel" runat="server">
        <table class="cart-layout" cellpadding="0" cellspacing="0">
            <tr>
                <td class="cart-main">
                    <table class="cart-table" cellpadding="0" cellspacing="0">
                        <tr>
                            <th>Product</th>
                            <th>Price</th>
                            <th>Quantity</th>
                            <th>Subtotal</th>
                            <th>&nbsp;</th>
                        </tr>
                        <asp:Repeater ID="CartRepeater" runat="server" OnItemCommand="CartRepeater_ItemCommand">
                            <ItemTemplate>
                                <tr>
                                    <td class="cart-product">
                                        <img src='<%# Eval("Product.ImageUrl") %>' alt='<%# Eval("Product.Name") %>' onerror="zavaLegacyImageFallback(this);" />
                                        <div class="cart-product-name"><%# Eval("Product.Name") %></div>
                                        <div class="cart-product-description"><%# Eval("Product.Description") %></div>
                                    </td>
                                    <td><%# Eval("Product.Price", "{0:C}") %></td>
                                    <td>
                                        <asp:TextBox ID="QuantityTextBox" runat="server" CssClass="quantity-box" Text='<%# Eval("Quantity") %>' />
                                        <asp:Button ID="UpdateButton" runat="server" CssClass="legacy-button" Text="Update" CommandName="UpdateQuantity" CommandArgument='<%# Eval("Product.Id") %>' />
                                    </td>
                                    <td><%# ((CartItem)Container.DataItem).Subtotal.ToString("C") %></td>
                                    <td>
                                        <asp:Button ID="RemoveButton" runat="server" CssClass="legacy-button danger" Text="Remove" CommandName="RemoveFromCart" CommandArgument='<%# Eval("Product.Id") %>' />
                                    </td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </table>
                </td>
                <td class="summary-cell">
                    <div class="summary-box">
                        <h2>Order Summary</h2>
                        <table class="summary-table">
                            <tr>
                                <td>Items:</td>
                                <td class="numeric"><asp:Literal ID="ItemsLiteral" runat="server" /></td>
                            </tr>
                            <tr>
                                <td>Total:</td>
                                <td class="numeric total"><asp:Literal ID="TotalLiteral" runat="server" /></td>
                            </tr>
                        </table>
                        <asp:Button ID="CheckoutButton" runat="server" CssClass="legacy-button checkout" Text="Checkout" OnClick="CheckoutButton_Click" />
                        <a class="legacy-link-button secondary" href="Default.aspx">Continue Shopping</a>
                    </div>
                </td>
            </tr>
        </table>
    </asp:Panel>
</asp:Content>
