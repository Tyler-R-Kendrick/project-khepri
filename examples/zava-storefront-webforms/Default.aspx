<%@ Page Title="Products" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %>
<asp:Content ID="Title" ContentPlaceHolderID="TitleContent" runat="server">Products</asp:Content>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Our Products</h1>
    <asp:Panel ID="DataErrorPanel" runat="server" CssClass="legacy-error" Visible="false">
        <strong>Product catalog unavailable.</strong>
        <asp:Literal ID="DataErrorLiteral" runat="server" />
    </asp:Panel>
    <asp:Panel ID="ProductsPanel" runat="server">
        <asp:Repeater ID="ProductRepeater" runat="server" OnItemCommand="ProductRepeater_ItemCommand">
            <HeaderTemplate>
                <table class="product-grid" cellpadding="0" cellspacing="0">
            </HeaderTemplate>
            <ItemTemplate>
                <%# Container.ItemIndex % 2 == 0 ? "<tr>" : "" %>
                <td class="product-cell">
                    <table class="product-card" cellpadding="0" cellspacing="0">
                        <tr>
                            <td class="product-image-cell">
                                <img src='<%# Eval("ImageUrl") %>' alt='<%# Eval("Name") %>' onerror="zavaLegacyImageFallback(this);" />
                            </td>
                        </tr>
                        <tr>
                            <td class="product-copy">
                                <div class="product-title"><%# Eval("Name") %></div>
                                <div class="product-description"><%# Eval("Description") %></div>
                                <div class="product-price"><%# Eval("Price", "{0:C}") %></div>
                                <asp:Button ID="BuyButton" runat="server" Text="Buy" CssClass="legacy-button primary" CommandName="Buy" CommandArgument='<%# Eval("Id") %>' />
                            </td>
                        </tr>
                    </table>
                </td>
                <%# Container.ItemIndex % 2 == 1 ? "</tr>" : "" %>
            </ItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
    </asp:Panel>
</asp:Content>
