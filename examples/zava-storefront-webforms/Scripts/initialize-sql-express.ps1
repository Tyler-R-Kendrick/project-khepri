$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
$schema = Join-Path $root 'App_Data\schema.sql'

function Find-Tool {
    param(
        [string]$CommandName,
        [string[]]$DefaultPaths
    )

    $command = Get-Command $CommandName -ErrorAction SilentlyContinue
    if ($command) {
        return $command.Source
    }

    foreach ($path in $DefaultPaths) {
        if ($path -and (Test-Path $path)) {
            return $path
        }
    }

    return $null
}

$sqlLocalDb = Find-Tool 'sqllocaldb.exe' @(
    (Join-Path ${env:ProgramFiles} 'Microsoft SQL Server\160\Tools\Binn\SqlLocalDB.exe'),
    (Join-Path ${env:ProgramFiles(x86)} 'Microsoft SQL Server\160\Tools\Binn\SqlLocalDB.exe')
)
if (-not $sqlLocalDb) {
    throw 'sqllocaldb.exe is not installed or is not on PATH. Install SQL Server Express LocalDB, then rerun this script.'
}

$sqlcmd = Find-Tool 'sqlcmd.exe' @(
    (Join-Path ${env:ProgramFiles} 'Microsoft SQL Server\Client SDK\ODBC\170\Tools\Binn\SQLCMD.EXE'),
    (Join-Path ${env:ProgramFiles(x86)} 'Microsoft SQL Server\Client SDK\ODBC\170\Tools\Binn\SQLCMD.EXE')
)
if (-not $sqlcmd) {
    throw 'sqlcmd.exe is not installed or is not on PATH. Install SQL Server command-line tools or SQL Server Express tooling, then rerun this script.'
}

& $sqlLocalDb create MSSQLLocalDB 2>$null | Out-Null
& $sqlLocalDb start MSSQLLocalDB | Out-Null

& $sqlcmd -S '(LocalDB)\MSSQLLocalDB' -E -i $schema
if ($LASTEXITCODE -ne 0) {
    throw "sqlcmd failed with exit code $LASTEXITCODE"
}

Write-Host 'ZavaStorefrontLegacy schema and seed data are ready on SQL Server Express LocalDB instance (LocalDB)\MSSQLLocalDB.'
