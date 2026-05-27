# Zava WebForms Conversion Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Convert Microsoft's Zava Storefront sample into a legacy ASP.NET WebForms application configured for IIS Express and SQL Express while preserving every source feature.

**Architecture:** Keep the target intentionally legacy: .NET Framework 4.0 Web Site, master page, code-behind pages, App_Code classes, ADO.NET repositories, session cart state, and table-based visual layout. Product data lives in SQL Express via bootstrap SQL so the runtime can create and seed the database when SQL Express is available.

**Tech Stack:** ASP.NET WebForms, .NET Framework 4.0, System.Web, ADO.NET SqlClient, SQL Express, IIS Express applicationhost.config, MSBuild/aspnet_compiler, PowerShell validation scripts.

---

### Task 1: Parity Contract Tests

**Files:**
- Create: `examples/zava-storefront-webforms/tests/ZavaStorefrontLegacy.Tests/ZavaStorefrontLegacy.Tests.csproj`
- Create: `examples/zava-storefront-webforms/tests/ZavaStorefrontLegacy.Tests/Program.cs`

- [x] **Step 1: Write the failing test harness**

The harness asserts the source product catalog, cart add/increment/update/remove behavior, checkout clearing behavior, and SQL schema seed coverage.

- [x] **Step 2: Run test to verify it fails**

Run: `MSBuild.exe examples\zava-storefront-webforms\tests\ZavaStorefrontLegacy.Tests\ZavaStorefrontLegacy.Tests.csproj /t:Rebuild`

Expected: FAIL because production App_Code classes do not exist yet.

### Task 2: Legacy App_Code Domain

**Files:**
- Create: `examples/zava-storefront-webforms/App_Code/Models/Product.cs`
- Create: `examples/zava-storefront-webforms/App_Code/Models/CartItem.cs`
- Create: `examples/zava-storefront-webforms/App_Code/Models/OrderReceipt.cs`
- Create: `examples/zava-storefront-webforms/App_Code/Data/IProductRepository.cs`
- Create: `examples/zava-storefront-webforms/App_Code/Data/IOrderRepository.cs`
- Create: `examples/zava-storefront-webforms/App_Code/Data/ProductSeed.cs`
- Create: `examples/zava-storefront-webforms/App_Code/Data/SqlProductRepository.cs`
- Create: `examples/zava-storefront-webforms/App_Code/Data/SqlOrderRepository.cs`
- Create: `examples/zava-storefront-webforms/App_Code/Data/DatabaseInitializer.cs`
- Create: `examples/zava-storefront-webforms/App_Code/Services/CartService.cs`

- [ ] **Step 1: Implement minimal production code**

Use the exact 10 products in `examples/zava-storefront-source/src/Services/ProductService.cs`; expose cart operations over an `IDictionary<int,int>` so tests and WebForms Session can share the same logic.

- [ ] **Step 2: Run tests to green**

Run: `MSBuild.exe ... /t:Rebuild` then execute `bin\Debug\ZavaStorefrontLegacy.Tests.exe`.

### Task 3: WebForms Pages

**Files:**
- Create: `examples/zava-storefront-webforms/Site.master`
- Create: `examples/zava-storefront-webforms/Site.master.cs`
- Create: `examples/zava-storefront-webforms/Default.aspx`
- Create: `examples/zava-storefront-webforms/Default.aspx.cs`
- Create: `examples/zava-storefront-webforms/Cart.aspx`
- Create: `examples/zava-storefront-webforms/Cart.aspx.cs`
- Create: `examples/zava-storefront-webforms/CheckoutSuccess.aspx`
- Create: `examples/zava-storefront-webforms/CheckoutSuccess.aspx.cs`
- Create: `examples/zava-storefront-webforms/Privacy.aspx`
- Create: `examples/zava-storefront-webforms/Privacy.aspx.cs`
- Create: `examples/zava-storefront-webforms/Global.asax`
- Create: `examples/zava-storefront-webforms/Global.asax.cs`
- Create: `examples/zava-storefront-webforms/Web.config`
- Create: `examples/zava-storefront-webforms/Content/site.css`
- Create: `examples/zava-storefront-webforms/Scripts/legacy.js`

- [ ] **Step 1: Implement legacy UI**

Use a master page, server controls, GridView/Repeater, WebForms events, and old visual styling while keeping Home, cart, privacy, checkout success, cart badge, and footer navigation functional.

- [ ] **Step 2: Compile Web Site**

Run: `aspnet_compiler.exe -v / -p examples\zava-storefront-webforms <temp-output>`.

### Task 4: SQL Express and IIS Express Wiring

**Files:**
- Create: `examples/zava-storefront-webforms/App_Data/schema.sql`
- Create: `examples/zava-storefront-webforms/.iisexpress/applicationhost.config`
- Create: `examples/zava-storefront-webforms/Scripts/run-iisexpress.ps1`
- Create: `examples/zava-storefront-webforms/Scripts/initialize-sql-express.ps1`

- [ ] **Step 1: Create SQL schema and app bootstrap**

Create `Products`, `Orders`, and `OrderItems`. Seed exactly the source catalog. Default the connection string to `Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=ZavaStorefrontLegacy;Integrated Security=True`.

- [ ] **Step 2: Configure IIS Express**

Point site `ZavaStorefrontLegacy` at the WebForms directory on `http://localhost:5108/`.

### Task 5: Link and Feature Validation

**Files:**
- Create: `examples/zava-storefront-webforms/Scripts/validate-links.ps1`
- Create: `examples/zava-storefront-webforms/docs/feature-parity.md`
- Create: `examples/zava-storefront-webforms/docs/browser-validation.md`

- [ ] **Step 1: Browser validate every link and form path**

Validate `/`, `/Default.aspx`, `/Cart.aspx`, `/Privacy.aspx`, `/CheckoutSuccess.aspx`, all product Buy postbacks, quantity update, remove, checkout, continue shopping links, cart badge link, and footer privacy link.

- [ ] **Step 2: Document results truthfully**

Record exact commands, successes, and any environment blockers such as missing IIS Express or SQL Express binaries.
