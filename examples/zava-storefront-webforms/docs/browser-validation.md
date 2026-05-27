# Browser Validation

Date: 2026-05-26

## Intended Browser Checklist

When IIS Express and SQL Express are installed, validate these paths in a real browser at `http://localhost:5108/`:

| Item | Expected result |
| --- | --- |
| `/` | Product catalog shows 10 products |
| `/Default.aspx` | Product catalog shows 10 products |
| Header `Home` link | Navigates to product catalog |
| Header `Cart` link | Navigates to cart |
| Header `Privacy` link | Navigates to privacy page |
| Footer `Privacy` link | Navigates to privacy page |
| `/Cart.aspx` with empty session | Shows empty cart message and Continue Shopping link |
| Empty cart Continue Shopping | Navigates to product catalog |
| Product Buy button | Adds item and returns to catalog |
| Same Product Buy button twice | Cart count increments to 2 |
| Cart line item quantity update | Quantity and total update |
| Quantity update to `0` | Item is removed |
| Cart Remove button | Item is removed |
| Checkout button | Clears cart and navigates to success |
| `/CheckoutSuccess.aspx` | Shows order success page |
| Success Continue Shopping | Navigates to product catalog |

## Local Execution

The application was browser-validated on this host after installing IIS Express, SQL Server Express LocalDB, SQL command-line tools, and ODBC drivers from an elevated PowerShell session.

Commands and outcomes:

```powershell
choco install iisexpress -y --no-progress
```

Initial outcome before elevation: failed with access denied writing `C:\ProgramData\chocolatey\lib-bad`.

Elevated outcome: IIS Express installed successfully.

```powershell
choco install sqllocaldb -y --no-progress
```

Elevated outcome: SQL Server Express LocalDB installed successfully.

```powershell
.\examples\zava-storefront-webforms\Scripts\initialize-sql-express.ps1
```

Outcome after elevated install: `ZavaStorefrontLegacy` schema and 10 product seed rows created on `(LocalDB)\MSSQLLocalDB`.

```powershell
.\examples\zava-storefront-webforms\Scripts\run-iisexpress.ps1
```

Outcome after elevated install: IIS Express started on `http://localhost:5108/`.

```powershell
.\examples\zava-storefront-webforms\Scripts\validate-links.ps1
```

Outcome after IIS Express start: validated `/`, `/Default.aspx`, `/Cart.aspx`, `/Privacy.aspx`, and `/CheckoutSuccess.aspx`.

```powershell
$toolRoot = Join-Path $env:TEMP 'zava-playwright-tooling'
npm.cmd install --prefix $toolRoot playwright@1.60.0 --no-audit --no-fund
$env:PLAYWRIGHT_IMPORT = 'file:///' + ((Join-Path $toolRoot 'node_modules\playwright\index.mjs') -replace '\\','/')
node .\examples\zava-storefront-webforms\Scripts\validate-browser-playwright.mjs
```

Outcome: browser flow passed with screenshots saved under `output/playwright/zava-webforms`.

## Completed Validation

```powershell
& 'C:\Program Files (x86)\Microsoft Visual Studio\2019\BuildTools\MSBuild\Current\Bin\MSBuild.exe' `
  'examples\zava-storefront-webforms\tests\ZavaStorefrontLegacy.Tests\ZavaStorefrontLegacy.Tests.csproj' `
  /t:Rebuild /p:Configuration=Debug /v:minimal
```

Result: build succeeded.

```powershell
& 'examples\zava-storefront-webforms\tests\ZavaStorefrontLegacy.Tests\bin\Debug\ZavaStorefrontLegacy.Tests.exe'
```

Result: 4 tests run, 0 failures.

```powershell
& 'C:\Windows\Microsoft.NET\Framework\v4.0.30319\aspnet_compiler.exe' `
  -v / -p 'examples\zava-storefront-webforms' $out
```

Result: Web Site precompilation succeeded.

## Current Status

Automated parity, WebForms compilation, SQL Server Express LocalDB initialization, IIS Express hosting, HTTP link validation, and browser flow validation passed.

Screenshots:

- `output/playwright/zava-webforms/01-home.png`
- `output/playwright/zava-webforms/02-cart.png`
- `output/playwright/zava-webforms/03-success.png`
