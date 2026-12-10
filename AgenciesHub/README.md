# AgenciesHub (proyecto futuro dentro del ecosistema DeFi Arb App)

Un "nuevo dormitorio" del ecosistema: una seccion de crypto para tu lugar, pensada para tus agencias.
Mapea actores reales a roles on-chain:

| Actor real | Rol | Contrato |
|------------|-----|----------|
| Aave / prestamistas (bancarista) | `LENDER_ROLE` (SmartMaster) | SmartMaster.registerLender (ellos cobran el premium, no la red) |
| Vos (publicista) | `ADVERTISER_ROLE` + owner del fondo | SmartMaster.fundTreasuryREYNA / fundGas; ConvertibilityFund |
| Agencias ejecutivas | `EXECUTOR_ROLE` + `MANAGER_ROLE` | AgencyExecutor, ConvertibilityFund |
| Inversionistas (fondos de convertibilidad) | Tenedores de AIT | InvestorPool |

## Estructura

```
AgenciesHub/
  README.md
  contracts/
    ConvertibilityFund.sol      Fondo multi-token, dividendos 50/30/20 en REYNA
    InvestorPool.sol            Pool + token AIT (1:1 por deposito)
    AgencyExecutor.sol          Ordenes de arbitraje de agencias, fee en REYNA
    interfaces/
      IConvertibilityFund.sol
      IInvestorPool.sol
  docs/
    convertibility-fund.md      Diseno y flujo del fondo
    roles-and-permissions.md    Mapeo actores -> roles
    integration-guide.md        Como se integra con DeFi Arb App
  src/
    Models/ConvertibilityFundConfig.cs
    Services/IConvertibilityService.cs, ConvertibilityService.cs
    Services/IAgencyExecutorService.cs, AgencyExecutorService.cs
  config/
    funds.example.json          Catalogo de fondos (BSC/Polygon)
    policies.example.json       Politicas 50/30/20 + DEX mapping
  tests/
    ConvertibilityFundTests.cs
    InvestorPoolTests.cs
```

## Reglas de oro (igual que el resto del ecosistema)

- No custodial, no KYC; 9 strikes + denuncia penal.
- Soberanía de la dignidad y la economía (ver `docs/soberania-dignidad-economia.md` del proyecto principal): art. 17 CN (propiedad inviolable, confiscación abolida), tener dólares no es delito, ejecución solo judicial, auto-custodia de claves.
- Sostenibilidad: sin retiros a bolsillos privados.
- Flash loans sin capital propio; el premium se paga al prestamista (Aave 0.05%), nunca a la red.
- Gas siempre en moneda nativa (BNB/ETH), nunca en REYNA.
- Si operas con argentinos: PSAV (Ley 27.739 / RG 1058/2025). Auditar contratos antes de mainnet.

## Proximos pasos

1. `dotnet build` y `dotnet test` del proyecto principal con estos archivos referenciados.
2. Desplegar contratos en BSC testnet (chainId 97) con solc/hardhat.
3. Conectar servicios y comandos CLI (`trader agencies ...`) en una version futura.
