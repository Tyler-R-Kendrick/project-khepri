# Feature Parity

Source app: ASP.NET Core MVC Zava Storefront from `microsoft/TechWorkshop-L300-GitHub-Copilot-and-platform`, commit `6fac6328551ca9756388d0983340c8ede3c9be07`.

Target app: ASP.NET WebForms Web Site in `examples/zava-storefront-webforms`.

## Parity Matrix

| Source feature | Source route/action | WebForms implementation | Evidence |
| --- | --- | --- | --- |
| Product listing | `HomeController.Index` / `/` | `Default.aspx` with `Repeater` and `SqlProductRepository` | Automated test `ProductSeedMatchesMicrosoftSourceCatalog`; `aspnet_compiler` passed; browser validated |
| Exact product catalog | `ProductService.GetAllProducts()` | `ProductSeed`, SQL schema seed, `dbo.Products` | Automated test checks all 10 names, IDs, prices, image URLs, and SQL seed text |
| Add to cart | `HomeController.AddToCart(productId)` | `Default.aspx` `ProductRepeater_ItemCommand` | Automated cart service test covers valid and missing product add; browser validated |
| Duplicate add increments | `CartService.AddToCart` | `CartService.AddToCart` over session dictionary | Automated test verifies duplicate product quantity and total; browser validated `Cart (2)` |
| Cart badge/count | `_Layout.cshtml` injects `CartService` | `Site.master` calculates count from `SessionCart` | Web Site compilation passed; browser validated |
| Empty cart | `Cart/Index.cshtml` empty branch | `Cart.aspx` `EmptyCartPanel` | Web Site compilation passed; browser validated |
| Cart item table | `CartController.Index` / `/Cart` | `Cart.aspx` `Repeater` | Automated cart totals cover item rows; Web Site compilation passed; browser validated |
| Update quantity | `CartController.UpdateQuantity` | `CartRepeater_ItemCommand` with `QuantityTextBox` | Automated test verifies update and zero-removal semantics; browser validated |
| Remove item | `CartController.RemoveFromCart` | `CartRepeater_ItemCommand` remove button | Automated test verifies remove semantics; browser validated |
| Checkout | `CartController.Checkout` | `CheckoutButton_Click` saves order and clears session cart | Automated test verifies receipt total, item count, persisted order, and empty cart; browser validated |
| Checkout success | `CartController.CheckoutSuccess` / `/Cart/CheckoutSuccess` | `CheckoutSuccess.aspx` | Web Site compilation passed; browser validated |
| Continue shopping | Views link back to `Home/Index` | Links to `Default.aspx` from cart and success page | Browser validated |
| Privacy link/page | `_Layout` footer privacy link and `Home.Privacy` | `Privacy.aspx`, nav link, footer link | Browser validated header and footer links |
| Legacy visual style | Bootstrap cards in source | Table layout, master page, beveled buttons, Tahoma/Georgia, status strip | Static CSS in `Content/site.css`; Web Site compilation passed |
| SQL Express storage | Source had no database | SQL Server Express LocalDB `Products`, `Orders`, `OrderItems`; ADO.NET repositories | Schema script and initializer implemented |
| IIS Express hosting | Source uses `dotnet run` | `.iisexpress/applicationhost.config` and `Scripts/run-iisexpress.ps1` | IIS Express installed and live on `http://localhost:5108/` |

## Notes

- The source README says 8 sample products, but the actual source `ProductService.cs` contains 10 products. This conversion follows the code, not the stale README count.
- Cart state remains session-based to match the source behavior. SQL Express is used for the product catalog and checkout order persistence.
- The checkout persistence is an implementation detail added to exercise SQL Express; it does not remove any source behavior.
