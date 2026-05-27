param(
    [string]$BaseUrl = 'http://localhost:5108/'
)

$ErrorActionPreference = 'Stop'
$visited = New-Object System.Collections.Generic.List[string]

function Assert-Page {
    param(
        [string]$Path,
        [string]$ExpectedText
    )

    $url = [Uri]::new([Uri]$BaseUrl, $Path)
    $response = Invoke-WebRequest -Uri $url -UseBasicParsing
    if ($response.StatusCode -ne 200) {
        throw "$url returned HTTP $($response.StatusCode)"
    }

    if ($ExpectedText -and $response.Content -notlike "*$ExpectedText*") {
        throw "$url did not contain expected text: $ExpectedText"
    }

    $visited.Add($url.AbsoluteUri)
    return $response
}

Assert-Page '/' 'Our Products' | Out-Null
Assert-Page '/Default.aspx' 'Our Products' | Out-Null
Assert-Page '/Cart.aspx' 'Shopping Cart' | Out-Null
Assert-Page '/Privacy.aspx' 'Privacy Policy' | Out-Null
Assert-Page '/CheckoutSuccess.aspx' 'Order Successful' | Out-Null

Write-Host 'Validated HTTP links:'
$visited | ForEach-Object { Write-Host " - $_" }
Write-Host 'Use a browser automation run for postback/form parity: Buy, Update, Remove, Checkout, and Continue Shopping.'
