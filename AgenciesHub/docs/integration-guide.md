# Guía de Integración: AgenciesHub con DeFi Arb App (futuro)

## Componentes que se integran

| DeFi Arb App | AgenciesHub | Integración |
|--------------|-------------|-------------|
| `SmartMaster.sol` | `ConvertibilityFund.sol` / `AgencyExecutor.sol` | Ganancias de `startArbMultiDex*` van al fondo; agencias ejecutan órdenes y pagan fee en REYNA. |
| `DexRegistry.sol` | `ConvertibilityFund.swapToStable` | Router V2 activo via `getV2Router(dexId)`. |
| `ChainRegistry.sol` | Fondos desplegados | Registrar fondo y contratos por chain con `updateNetworkContracts`. |
| `ReynaToken.sol` | Dividendos y fees | Dividendos en REYNA; fee de agencias en REYNA. |
| Settings/CLI | `AgenciesHub*` settings, `trader agencies ...` | Nuevos campos y comandos (a implementar). |

## Pasos

1. Desplegar `ConvertibilityFund`, `InvestorPool`, `AgencyExecutor` en BSC testnet (chainId 97).
2. `grantRole(ADVERTISER_ROLE, fondo)` y `grantRole(EXECUTOR_ROLE, agencia)` en SmartMaster.
3. Añadir settings: `ConvertibilityFundAddress`, `InvestorTokenAddress`, `AgencyExecutorAddress`.
4. Implementar servicios (`ConvertibilityService`, `AgencyExecutorService`) y comandos CLI `trader agencies fund|order|balance|report`.
5. Auditar contratos antes de mainnet.

## Flujo completo

Arbitraje (0.5 WBNB) -> fondo -> swap a USDT (1250) -> dividendos 50% = 625 USDT en REYNA pro-rata -> 30% reserva buyback/quema -> 20% tesorería.
