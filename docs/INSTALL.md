# Instalación

Requisitos: .NET 8 SDK (PC) y, para Android, .NET MAUI/Android workload.

## Linux / macOS

```bash
git clone <repo-url> shell-farming-app
cd shell-farming-app
./scripts/install.sh        # restaura y compila Core + Api + Trader + Desktop
dotnet run --project src/ShellFarming.Api      # BACK END + landing servidos juntos (http://localhost:5000)
dotnet run --project src/ShellFarming.Trader   # CLI
dotnet run --project src/ShellFarming.Win      # app Windows nativa (WinForms, sin Avalonia)
python desktop/shellfarming_desktop.py         # cliente escritorio en Python (Tkinter), sin Avalonia
```

## Windows (PowerShell)

```powershell
git clone <repo-url> shell-farming-app
cd shell-farming-app
.\scripts\install.ps1
dotnet run --project src\ShellFarming.Trader
dotnet run --project src\ShellFarming.Win
```

## Android

Abrir `ShellFarming.sln` en Visual Studio / Rider con el workload Android, o:

```bash
dotnet build src/ShellFarming.Android/ShellFarming.Android.csproj
```

Layouts: `Resources/layout/activity_main.xml` (móvil, 48dp) y `Resources/layout-sw600dp/activity_main.xml` (tablet, 56dp).

## Landing (demo web estática)

Abrir `landing/index.html` en cualquier navegador, o servir la carpeta:

```bash
cd landing && python3 -m http.server 8080
```

## Contratos (BSC testnet 97)

`contracts/ShellToken.sol` (SHELL, supply fijo 1,000,000) y `contracts/ShellFarmingRouter.sol` (`withdraw` sin KYC y `sendFree` sin costo). Desplegar con Remix/Hardhat en testnet; en la app los bots corren con `autoExecute = false`.
