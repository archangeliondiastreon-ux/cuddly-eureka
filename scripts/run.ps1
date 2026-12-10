# DeFi Arb App - lanzador de un solo comando (Windows PowerShell)
# Uso:
#   .\scripts\run.ps1            -> compila y lanza la app Desktop (Avalonia)
#   .\scripts\run.ps1 desktop    -> idem
#   .\scripts\run.ps1 trader     -> lanza el CLI master (trader help)
#   .\scripts\run.ps1 test       -> corre los tests
#   .\scripts\run.ps1 build      -> solo compila la solucion
param(
    [ValidateSet("desktop", "trader", "test", "build")]
    [string]$Mode = "desktop"
)

$Root = Split-Path -Parent $PSScriptRoot
Set-Location $Root

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    Write-Error "ERROR: no esta instalado el .NET SDK. Instalalo desde https://dotnet.microsoft.com (se requiere .NET 10)."
    exit 1
}

switch ($Mode) {
    "build"  { dotnet build DeFiArbApp.sln -v minimal }
    "test"   { dotnet test src/DefiArbApp.Tests/DefiArbApp.Tests.csproj }
    "trader" { dotnet run --project src/DefiArbApp.Trader -c Debug -- help }
    default  {
        dotnet build DeFiArbApp.sln -v minimal
        dotnet run --project src/DefiArbApp.Desktop -c Debug --no-build
    }
}
