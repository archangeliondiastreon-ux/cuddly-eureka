# Fondo de Convertibilidad — Diseño y Flujo (AgenciesHub, futuro)

El **ConvertibilityFund** es un pool multi-token que acepta depósitos en stables (USDT/USDC/BUSD/DAI) y nativos (WBNB/WETH), swappea ganancias de arbitraje a stables usando los DEX registrados en `DexRegistry`, y distribuye dividendos a inversionistas en REYNA (o SANT).

## Políticas de reparto

| Concepto | % | Destino |
|----------|---|---------|
| Dividendos | 50% (5000 bps) | Inversionistas pro-rata (en REYNA) |
| Reserva | 30% (3000 bps) | Buyback/quema de REYNA |
| Tesorería | 20% (2000 bps) | Gestión del fondo |

## Flujo

1. Inversionista deposita USDT -> `deposit(USDT, amount)` -> recibe shares 1:1 y tokens AIT (InvestorPool).
2. SmartMaster ejecuta arbitraje multi-DEX -> ganancia neta (ej. 0.5 WBNB) llega al fondo.
3. Agencia ejecutiva (MANAGER_ROLE) swappea WBNB->USDT via router V2 de DexRegistry: `swapToStable(WBNB, USDT, 0.5)`.
4. Fondo calcula dividendos: 50% del total -> `claimDividends()` paga REYNA pro-rata a cada inversionista.

## Seguridad

- Sin custodia: los fondos viven solo en el contrato.
- Sostenibilidad: sin retiros a privados.
- PSAV (Ley 27.739 / RG 1058/2025) si operás con argentinos; auditar antes de mainnet.

## Fuentes

- Aave V3 flash loans: https://aave.com/docs/aave-v3/guides/flash-loans
- PancakeSwap V2 addresses: https://developer.pancakeswap.finance/contracts/v2/addresses
- PSAV: https://www.boletinoficial.gov.ar/detalleAviso/primera/322539/20250314
