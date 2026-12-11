# Arquitectura

```
shell-farming-app/
├── contracts/                 # SHELL (ERC20, supply fijo 1,000,000) + router
│   ├── ShellToken.sol
│   └── ShellFarmingRouter.sol # withdraw (sin KYC) + sendFree (fee 0)
├── src/
│   ├── ShellFarming.Core/     # toda la lógica de negocio (C#, net8.0)
│   │   ├── Wallet/            # WalletService, WithdrawalService (sin KYC), TransferService (fee 0)
│   │   ├── Hold/              # CryptoHoldService (BTC/ETH/USDT/SHELL self-custody)
│   │   ├── Ledger/            # hash-chain SHA-256, VerifyChain(), 6 decimales
│   │   ├── Ads/               # AdNetwork, AdRevenueService, AdCampaignService, CommunityAgreementService
│   │   ├── Mining/            # ComputePoolRegistry (8 pools), ComputeContributionService
│   │   ├── Trading/           # TradingBotService (tesorería, testnet 97, autoExecute=false)
│   │   ├── AITrading/         # AISkillRegistry, AITradingService
│   │   ├── Dex/               # PriceFeedService, ChartService, ArbitrageBarService
│   │   ├── Token/ YieldFarming/ Referral/ Community/ Challenges/ MultiUser/
│   │   ├── Dashboard/ Gamification/ ListingHub/ Captcha/ Meta/ Motor/
│   │   └── Services/ShellFarmingService.cs  # orquestador piloto y copiloto
│   ├── ShellFarming.Api/      # BACK END: ASP.NET Core minimal API + sirve la landing (wwwroot=/landing)
│   ├── ShellFarming.Win/      # Windows NATIVA con WinForms, SIN Avalonia (prioridad 1 en Windows)
│   ├── desktop/               # cliente de escritorio en PYTHON (Tkinter, sin Avalonia) que llama a la API
│   ├── ShellFarming.Desktop/  # Avalonia multiplataforma (opcional)
│   ├── ShellFarming.Android/  # móvil 48dp + tablet sw600dp 56dp
│   └── ShellFarming.Trader/   # CLI: retirar / holdear / enviar / ad / verificar...
├── landing/                   # index.html + hub.html + style.css (1/2/3 columnas) + app.js + hub.js
├── docs/                      # USDT.md, LEGAL.md, INSTALL.md, ARCHITECTURE.md
└── scripts/                   # install.sh / install.ps1 / run.sh / run.ps1
```

## Prioridad de plataformas

PC (WinForms sin Avalonia + Trader CLI) > móvil (Android portrait, 48dp) > tablet (layout-sw600dp, 56dp) > landing responsive.

## Reglas inquebrantables

- 100% de las ganancias al usuario; retiro privado SIN KYC (mín 5 USD, fee 2% mín 0.10 USD a tesorería).
- Envíos internos P2P sin costo (fee 0). Holdear crypto en self-custody sin KYC.
- Ledger hash-chain SHA-256 verificable; milésima contada (6 decimales).
- Bots/IA solo tesorería, BSC testnet 97, autoExecute = false, tope 20% por corrida.
- Sin divisa propia (ver docs/LEGAL.md punto 12). Sin popups; banner auto-cierre 5s/X.
- Todo con try/catch: la app nunca se cae.
