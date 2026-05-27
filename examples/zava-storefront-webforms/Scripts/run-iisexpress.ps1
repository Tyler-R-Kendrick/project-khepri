param(
    [int]$Port = 5108
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
$iisCandidates = @(
    (Join-Path ${env:ProgramFiles} 'IIS Express\iisexpress.exe'),
    (Join-Path ${env:ProgramFiles(x86)} 'IIS Express\iisexpress.exe')
) | Where-Object { $_ -and (Test-Path $_) }

$iis = $iisCandidates | Select-Object -First 1
if (-not $iis) {
    $command = Get-Command iisexpress.exe -ErrorAction SilentlyContinue
    if ($command) {
        $iis = $command.Source
    }
}

if (-not $iis) {
    throw 'IIS Express is not installed or is not on PATH. Install IIS Express, then rerun this script.'
}

Write-Host "Starting Zava Storefront Legacy on http://localhost:$Port/"
$arguments = @(
    "/path:`"$root`"",
    "/port:$Port",
    '/clr:v4.0',
    '/systray:false'
)
& $iis $arguments
