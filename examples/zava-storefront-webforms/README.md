# Zava Storefront Legacy WebForms

This folder is a legacy ASP.NET WebForms conversion of Microsoft's Zava Storefront sample.

- Source repository: `https://github.com/microsoft/TechWorkshop-L300-GitHub-Copilot-and-platform.git`
- Source checkout: `examples/zava-storefront-source`
- Source commit used: `6fac6328551ca9756388d0983340c8ede3c9be07`
- Target style: .NET Framework 4.0 Web Site, WebForms master page/code-behind, ADO.NET repositories, SQL Express catalog, IIS Express site config, session cart state, and deliberately older visual styling.

## Features Preserved

- Product listing with the 10 products from `src/Services/ProductService.cs`
- Add to cart
- Duplicate add increments quantity
- Cart badge/count
- Empty cart view
- Cart line item display with image, description, price, quantity, subtotal
- Quantity update
- Remove from cart
- Checkout clears cart and shows success page
- Continue shopping links
- Privacy page and footer privacy link

## Prerequisites

- .NET Framework 4.x runtime/build tools
- IIS Express
- SQL Server Express LocalDB available as `(LocalDB)\MSSQLLocalDB`
- `sqlcmd.exe` if you want to initialize the schema manually

The app also runs `DatabaseInitializer.EnsureDatabase()` on application start, so a configured SQL Server Express LocalDB instance can create and seed `ZavaStorefrontLegacy` automatically.

## Run

```powershell
cd examples\zava-storefront-webforms
.\Scripts\initialize-sql-express.ps1
.\Scripts\run-iisexpress.ps1
```

Open `http://localhost:5108/`.

## Validate

```powershell
cd ..\..
& 'C:\Program Files (x86)\Microsoft Visual Studio\2019\BuildTools\MSBuild\Current\Bin\MSBuild.exe' `
  'examples\zava-storefront-webforms\tests\ZavaStorefrontLegacy.Tests\ZavaStorefrontLegacy.Tests.csproj' `
  /t:Rebuild /p:Configuration=Debug /v:minimal

& 'examples\zava-storefront-webforms\tests\ZavaStorefrontLegacy.Tests\bin\Debug\ZavaStorefrontLegacy.Tests.exe'

$out = Join-Path $env:TEMP 'zava-webforms-precompiled'
if (Test-Path $out) { Remove-Item -Recurse -Force $out }
& 'C:\Windows\Microsoft.NET\Framework\v4.0.30319\aspnet_compiler.exe' `
  -v / -p 'examples\zava-storefront-webforms' $out
```

After IIS Express is running:

```powershell
.\examples\zava-storefront-webforms\Scripts\validate-links.ps1
```

For browser-level feature parity:

```powershell
$toolRoot = Join-Path $env:TEMP 'zava-playwright-tooling'
npm.cmd install --prefix $toolRoot playwright@1.60.0 --no-audit --no-fund
$env:PLAYWRIGHT_IMPORT = 'file:///' + ((Join-Path $toolRoot 'node_modules\playwright\index.mjs') -replace '\\','/')
node .\examples\zava-storefront-webforms\Scripts\validate-browser-playwright.mjs
```

See `docs/feature-parity.md` and `docs/browser-validation.md` for the detailed status.
