# Shell Farming App

[![License: MIT](https://img.shields.io/badge/license-MIT-green.svg)](LICENSE)
[![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4.svg)](https://dotnet.microsoft.com/)
[![Plataformas](https://img.shields.io/badge/platforms-Desktop%20%7C%20Android%20%7C%20CLI%20%7C%20Web-2f8f5b.svg)](docs/ARCHITECTURE.md)
[![Privacidad](https://img.shields.io/badge/retiro-SIN%20KYC-7fd4a8.svg)](docs/LEGAL.md)

App **"piloto y copiloto"** para generar ingresos: ads, aporte de cómputo, IA de trading, bots de tesorería, token SHELL, yield, referidos, desafíos, hub, **holdear crypto** y **envíos sin costo** entre usuarios.

> **Honestidad primero:** el 100% de las ganancias es tuyo. El único fee es el de retiro (2%, mín 0.10 USD) que va a la tesorería. Nada de pirámides: el yield sale solo de ganancias reales de tesorería.

## Tabla de features

| Área | Qué hace | Dónde está | Regla clave |
| --- | --- | --- | --- |
| Retiro privado | Retiro a tu wallet self-custody por USDT-TRC20/BEP20/ERC20 o P2P | `Core/Wallet/WithdrawalService.cs`, `contracts/ShellFarmingRouter.sol` | **SIN KYC**, mín 5 USD, fee 2% (mín 0.10 USD) a tesorería, resto 100% tuyo |
| Envíos internos | Transferencias P2P entre usuarios de la app | `Core/Wallet/TransferService.cs`, `sendFree` en el router | **Fee 0**, asentadas en el ledger |
| Holdear crypto | BTC/ETH/USDT/SHELL en self-custody | `Core/Hold/CryptoHoldService.cs` | Sin KYC, tus llaves tus monedas |
| Ledger | Hash-chain SHA-256 encadenado (PrevHash/Hash) | `Core/Ledger/LedgerService.cs` | Verificable (`VerifyChain`), montos a 6 decimales |
| Ads | Ingresos por publicidad cuando la red lo permite | `Core/Ads/` (TikTok 0.020/0.020/0.030, Meta 0.025/0.025/0.035) | 100% al usuario; banner auto-cierre 5s/X, nunca popups |
| Compute | Aporte de cómputo del dispositivo | `Core/Mining/` (8 pools) | Solo con WiFi + cargando, tope 0.50 USD/día |
| Trading/IA | Bots y grulla con velas, soportes, medidor de miedo | `Core/Trading/`, `Core/AITrading/` (+ `MISTRAL_API_KEY` opcional) | **Solo tesorería**, BSC testnet 97, `autoExecute = false`, tope 20%/corrida |
| Token SHELL | ERC20, supply fijo 1,000,000, ref 0.50 USD | `contracts/ShellToken.sol`, `Core/Token/` | Compra solo con ganancias propias; VIP Bronze≥100/Silver≥500/Gold≥2000/VIP≥10000 |
| Yield | 12% APY | `Core/YieldFarming/YieldService.cs` | Solo con ganancias reales de tesorería, stake mín 1 USD |
| Referidos | Bono 10% | `Core/Referral/ReferralService.cs` | Lo paga la tesorería, tope 50 USD, 1 nivel |
| Desafíos | Desafíos semanales con puntos | `Core/Challenges/CommunityChallengeService.cs` | 10 puntos por cada USD ganado |
| Multi-usuario | Perfiles y dashboard | `Core/MultiUser/`, `Core/Dashboard/` | Todo trazado en el ledger |

## Proyectos

| Proyecto | Plataforma | Prioridad |
| --- | --- | --- |
| `src/ShellFarming.Api` | **Back end**: API REST (ASP.NET Core) + sirve la landing como sitio estático | 1 (PC/servidor) |
| `desktop/` | **Cliente de escritorio en Python (Tkinter, sin Avalonia)** que habla con la API | 1 |
| `src/ShellFarming.Win` | Windows nativa con WinForms (SIN Avalonia) | 1 |
| `src/ShellFarming.Desktop` | Avalonia multiplataforma (opcional, se quedó por si la querés) | 2 |
| `src/ShellFarming.Trader` | CLI: `retirar`, `holdear`, `enviar`, `ad`, `verificar` | 1 (PC) |
| `src/ShellFarming.Android` | Móvil portrait 48dp + tablet `layout-sw600dp` 56dp | 2 |
| `landing/` | Web responsive 1/2/3 columnas, instalable como PWA | 3 |
| `contracts/` | SHELL (ERC20) + router (`withdraw` sin KYC, `sendFree` sin costo) | BSC testnet 97 |

## Quickstart

```bash
git clone https://github.com/archangeliondiastreon-ux/cuddly-eureka
cd cuddly-eureka
./scripts/install.sh        # Linux/macOS  (install.ps1 en Windows)
dotnet run --project src/ShellFarming.Api      # back end + landing en http://localhost:5000
dotnet test src/ShellFarming.Tests             # tests de las reglas de oro
dotnet run --project src/ShellFarming.Trader   # CLI
dotnet run --project src/ShellFarming.Win      # app Windows nativa (WinForms, sin Avalonia)
python desktop/shellfarming_desktop.py         # cliente de escritorio en Python (Tkinter) -> API
```

Sin compilar nada, usá la landing desde el celular: `landing/index.html` (agregala a la pantalla de inicio).
Para hostearla gratis con URL propia, ver [docs/HOSTING.md](docs/HOSTING.md) (GitHub Pages en 30 segundos).

API de Mistral (opcional, para la IA): ver [docs/MISTRAL.md](docs/MISTRAL.md). La key va solo en la variable de entorno `MISTRAL_API_KEY`.

## Reglas de oro

1. **100% de las ganancias tuyas**; único fee: retiro 2% (mín 0.10 USD) a tesorería.
2. Retiro **privado SIN KYC** a tu wallet self-custody. Ver [docs/USDT.md](docs/USDT.md).
3. **Envíos internos sin costo** (fee 0) y **holdear crypto** sin KYC.
4. Ledger hash-chain SHA-256 verificable: cada movimiento queda asentado.
5. Bots/IA **solo tesorería**, BSC testnet 97, `autoExecute = false`, tope 20% por corrida.
6. Ads solo si la red lo permite; el banner se autocierra a los 5s o con la X; nunca popups.
7. **No hay divisa propia**: ver [docs/LEGAL.md](docs/LEGAL.md) (arts. 282/285 CP Argentina).

## Docs

- [INSTALL](docs/INSTALL.md) · [ARCHITECTURE](docs/ARCHITECTURE.md) · [LEGAL](docs/LEGAL.md) · [USDT](docs/USDT.md) · [MISTRAL](docs/MISTRAL.md) · [HOSTING](docs/HOSTING.md) · [OLLAMA](docs/OLLAMA.md) · [DEPLOY](docs/DEPLOY.md)
- [ESTANDARTE.md](ESTANDARTE.md) · [AGENTS.md](AGENTS.md)

## Licencia

[MIT](LICENSE)
