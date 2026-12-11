# Requiere .NET 8 SDK (Windows, con internet).
Set-Location $PSScriptRoot\..
dotnet restore ShellFarming.sln
dotnet build ShellFarming.sln -c Release
Write-Host "OK. Trader CLI: .\scripts\run.ps1   |   Landing: cd landing; python -m http.server 8080"
