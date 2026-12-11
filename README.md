# Shell Farming App

App "piloto y copiloto" para generar ingresos: ads, aporte de computo, IA, trading (solo tesoreria), token SHELL, yield, referidos, desafios, hub, **holdear crypto** y **envios sin costo**.

## Reglas de oro
- Honestidad primero: **100% de las ganancias son tuyas**.
- Retiro **privado SIN KYC**: solo tu direccion destino (wallet self-custody). Ver [docs/USDT.md](docs/USDT.md).
- Retiro min 5 USD; fee unico 2% (min 0.10 USD) a la tesoreria; el resto 100% para vos.
- **Envios entre usuarios de la app: SIN COSTO** (P2P interno, fee 0, asentado en el ledger).
- **Holdear crypto** (BTC/ETH/USDT/SHELL) en tu wallet self-custody, sin KYC.
- Ledger hash-chain SHA-256 verificable (comando `verificar`).
- Bots/IA solo con fondos de tesoreria, BSC testnet 97, `autoExecute = false`.
- Ads solo si la red lo permite; el banner siempre se autocierra a los 5s o con la X; nunca popups.

## Proyectos
- `src/ShellFarming.Core` - logica (piloto y copiloto).
- `src/ShellFarming.Desktop` - Avalonia (prioridad PC).
- `src/ShellFarming.Trader` - CLI (`retirar`, `holdear`, `enviar`).
- `src/ShellFarming.Android` - movil (portrait 48dp) y tablet (layout-sw600dp 56dp).
- `landing/` - web responsive 1/2/3 columnas.
- `contracts/` - SHELL (ERC20, supply fijo 1,000,000) y router.

## Docs
[INSTALL](docs/INSTALL.md) - [ARCHITECTURE](docs/ARCHITECTURE.md) - [LEGAL](docs/LEGAL.md) - [USDT](docs/USDT.md)
