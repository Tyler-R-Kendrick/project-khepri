$ErrorActionPreference = 'Stop'
$logPath = Join-Path $PSScriptRoot 'install-prerequisites-elevated.log'
Start-Transcript -Path $logPath -Force | Out-Null

function Test-Admin {
    $identity = [Security.Principal.WindowsIdentity]::GetCurrent()
    $principal = New-Object Security.Principal.WindowsPrincipal($identity)
    return $principal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
}

if (-not (Test-Admin)) {
    Write-Error 'Run this script from an elevated PowerShell session.'
    Stop-Transcript | Out-Null
    exit 1
}

try {
    choco install iisexpress sqllocaldb sqlserver-odbcdriver sqlserver-cmdlineutils -y --no-progress --accept-license

    $machinePath = [Environment]::GetEnvironmentVariable('Path', 'Machine')
    $processPath = [Environment]::GetEnvironmentVariable('Path', 'Process')
    [Environment]::SetEnvironmentVariable('Path', $machinePath + ';' + $processPath, 'Process')

    $iisExpress = @(
        (Join-Path ${env:ProgramFiles} 'IIS Express\iisexpress.exe'),
        (Join-Path ${env:ProgramFiles(x86)} 'IIS Express\iisexpress.exe')
    ) | Where-Object { $_ -and (Test-Path $_) } | Select-Object -First 1
    if (-not $iisExpress) {
        throw 'IIS Express installed but iisexpress.exe was not found in the default install paths.'
    }

    Get-Command sqlcmd.exe,sqllocaldb.exe -ErrorAction Stop | Select-Object Name,Source | Format-Table -AutoSize
    Write-Host "IIS Express: $iisExpress"
    Write-Host 'Zava Storefront legacy prerequisites installed.'
    Stop-Transcript | Out-Null
    exit 0
}
catch {
    Write-Error $_.Exception.Message
    Stop-Transcript | Out-Null
    exit 1
}
