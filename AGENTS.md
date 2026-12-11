# AGENTS.md

- Build: `dotnet build ShellFarming.sln -c Release` (requiere .NET 8 SDK en la maquina del usuario).
- Prioridad de plataformas: PC (Desktop Avalonia + Trader CLI) > movil (Android portrait 48dp) > tablet (layout-sw600dp 56dp) > landing responsive 1/2/3 columnas.
- Reglas inquebrantables: 100% ganancias al usuario; retiro privado sin KYC (min 5 USD, fee 2% min 0.10 USD a tesoreria); envios internos P2P SIN COSTO (fee 0); holdear crypto en self-custody sin KYC; ledger hash-chain verificable; bots solo tesoreria con autoExecute = false; ads solo si la red lo permite (TikTok 0.020/0.020/0.030, Meta 0.025/0.025/0.035 por Low/Medium/High); banner se autocierra a los 5s o con X, nunca popups; todo con try/catch.
- Docs: docs/INSTALL.md, docs/ARCHITECTURE.md, docs/LEGAL.md, docs/USDT.md.
