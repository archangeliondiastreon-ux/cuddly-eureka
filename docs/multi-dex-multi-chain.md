# Multi-DEX y multi-chain: tokens y red SmartMaster en todos los exchangers DeFi

Este documento explica cómo los **tokens** (REYNA y SANT) y la **red de contratos** (SmartMaster + registros) están pensados para operar en **todos los exchangers DeFi (DEX)** de las redes EVM soportadas, no solo en PancakeSwap.

> Invertir en criptoactivos es de alto riesgo. DYOR. Nada de acá es consejo financiero.

## 1. Los tokens son "DEX-ready" por diseño

| Token | Contrato | ¿Por qué se puede listar en cualquier DEX? |
| --- | --- | --- |
| **REYNA** (publicidad/utilidad) | `contracts/ReynaToken.sol` | BEP-20/ERC-20 plano: `transfer`/`approve`/`transferFrom` estándar, **sin blacklist, sin impuesto (fee-on-transfer), sin hooks, sin pausa de transferencias**. Cualquier DEX (PancakeSwap, Uniswap, SushiSwap, QuickSwap, Biswap, ApeSwap, Aerodrome...) puede crear el par REYNA/WBNB, REYNA/USDT, etc. como con cualquier token. |
| **SANT** (respaldado 1:1 en metales finos) | `contracts/SantoReceptacle.sol` | Igual que REYNA: BEP-20 plano (la pausa solo afecta `transfer`/`transferFrom` en emergencia, y es solo del owner; no hay restricciones de trading). Emisión solo contra depósito auditado (`mintBacked` con `attestationHash`) y prueba de reservas on-chain (`publishReservesAttestation`). Requiere dictamen legal + registro PSAV (Ley 27.739 / RG 1058/2025, AR) antes de desplegar; en la UE sería un ART/EMT bajo MiCA. |

Conclusión: para listar REYNA o SANT en un exchanger solo hace falta crear el par con liquidez en ese DEX; no hay que modificar el contrato del token.

## 2. Registro on-chain de DEX por red: `contracts/dex/DexRegistry.sol`

Se despliega **una vez por red EVM** (ej. en BSC mainnet, chainId 56; en testnet, chainId 97). Registra cada DEX con:

- `dexId` = `keccak256(id normalizado)`, ej. `keccak256("pancakeswap-v2")`
- `name`, `dexType` (`V2` | `V3` | `Solidly` | `Aggregator`), `router`, `factory`, `quoter`
- `feeBps` (V2: 25 = 0.25% PancakeSwap, 30 = 0.30% Uniswap/Sushi/QuickSwap) o `feeTier` (V3: 100/500/3000/10000)
- `active` (se puede desactivar un DEX sin borrarlo)

Roles propios: `ADMIN_ROLE` (multisig ideal) y `REGISTRAR_ROLE` (registra/activa DEX). Funciones clave:

- `registerDex(...)` / `registerMany(...)` (seed en lote desde `config/dexs.example.json`)
- `setDexActive(dexId, bool)`, `updateDexAddresses(...)` (solo admin)
- `getV2Router(dexId)`: devuelve el router **solo si el DEX es V2 y está activo**; si no, revierte (`NotV2OrInactive`). Es la que usa SmartMaster para ejecutar.
- `listDexIds()`, `count()`, `getDex(dexId)`, `chainId()` (= `block.chainid`)

## 3. Arbitraje multi-DEX en SmartMaster (`startArbMultiDex*`)

`contracts/SmartMaster.sol` ahora puede arbitrar **entre dos DEX distintos cualesquiera** registrados:

1. El admin fija el registro con `setDexRegistry(direccion)` (una vez por chain).
2. El ejecutivista (bot, `EXECUTOR_ROLE`) llama `startArbMultiDexPancakeV3(route)` o `startArbMultiDexAaveV3(route)` con un `MultiDexRoute`:
   - `dexA` / `dexB`: ids de los DEX de cada pata (resueltos on-chain vía `IDexRegistry(dexRegistry).getV2Router(...)`)
   - `pathA`: ruta en el DEX A (`asset -> ... -> mid`)
   - `pathB`: ruta en el DEX B (`mid -> ... -> asset`); se verifica que encadenen (`RoutesDontChain`)
3. Dentro del callback del flash loan, el master ejecuta la pata A en el router del DEX A, la pata B en el router del DEX B, exige `amountOut >= amountOwed + minProfit`, devuelve préstamo + premium al prestamista (Aave 0.05% o tier del pool V3, **siempre se paga al lender, nunca a nosotros**), cobra la comisión en REYNA y reparte la ganancia (50% reinversión / 20% cashback / 30% reserva), emitiendo `ArbExecutedMultiDex(dexA, dexB, ...)`.

Todo sigue siendo **atómico** (una sola tx; si no se devuelve el préstamo, revierte todo), **sin capital propio** (flash loan) y con **modo sostenibilidad ON**: `withdraw`/`withdrawBNB` revierten, 0% de fees a bolsillos privados. El gas on-chain siempre en el nativo de la red (BNB/ETH/MATIC), jamás en REYNA.

Ejemplo de ruta multi-DEX en BSC: flash loan de WBNB en un pool V3 de PancakeSwap -> pata A WBNB->USDT en **PancakeSwap V2** -> pata B USDT->WBNB en **Biswap** (o ApeSwap) -> devolver. La diferencia de precio entre los dos DEX es la ganancia.

## 4. Registro hub multi-chain: `contracts/networks/ChainRegistry.sol`

Se despliega **una sola vez** (hub, ej. BSC mainnet) y registra cada red EVM donde la red opera (`registerNetwork`):

- `chainId`, `name`, `wrappedNative` (WBNB/WETH/WMATIC...)
- contratos desplegados en esa chain: `smartMaster`, `dexRegistry`, `reynaToken`, `santToken` (se actualizan con `updateNetworkContracts`)
- lenders de flash loans por red (`registerLender(chainId, provider, kind, active)`): Aave V3 Pool, pools V3, etc.
- `attestSignal(chainId, signalHash, meta)`: ancla **cross-chain** el hash keccak256 de cada señal ejecutada (rol `ATTESTOR_ROLE`, el bot), para un track record verificable sin revelar datos privados.

Redes soportadas (ver `config/networks.example.json`): BSC testnet (97), BSC mainnet (56), Ethereum (1), Polygon (137), Arbitrum (42161) y Base (8453).

## 5. Catálogos off-chain (fuente de verdad para la app y el seed on-chain)

- `config/dexs.example.json`: todos los DEX por chain con router/factory/quoter/fee y lenders. La CLI lee esto con `trader dexs [chainId]`.
- `config/networks.example.json`: redes EVM, RPC, wrapped native y contratos desplegados (vacío = pendiente). La CLI lo muestra con `trader networks`.

Settings correspondientes (`settings.example.json` / `BotSettings`): `DexRegistryAddress`, `ChainRegistryAddress`, `DexCatalogPath`, `NetworkCatalogPath`.

## 6. DEX cubiertos (direcciones oficiales verificadas)

| Red | DEX | Tipo | Router | Factory |
| --- | --- | --- | --- | --- |
| BSC testnet (97) | PancakeSwap V2 | V2 | `0xD99D1c33F9fC3444f8101754aBC46c52416550D8` | `0x6725F303b657a9451d8BA641348b6761A6CC7a17` |
| BSC testnet (97) | PancakeSwap V3 | V3 | `0x13f4EA83D0bd40E75C8222255bc855a974568Dd4` | `0x0BFbCF9fa4f9C56B0F40a671Ad40E0805A091865` |
| BSC (56) | PancakeSwap V2 | V2 | `0x10ED43C718714eb63d5aA57B78B54704E256024E` | `0xcA143Ce32Fe78f1f7019d7d551a6402fC5350c73` |
| BSC (56) | PancakeSwap V3 | V3 | `0x13f4EA83D0bd40E75C8222255bc855a974568Dd4` | `0x0BFbCF9fa4f9C56B0F40a671Ad40E0805A091865` |
| BSC (56) | Biswap V2 | V2 | `0x3a6d8cA21D1CF76F653A67577FA0D27453350dD8` | `0x858E3312ed3A876947EA49d572A7C42DE08af7EE` |
| BSC (56) | ApeSwap V2 | V2 | `0xcF0feBd3f17CEf5b47b0cD257aCf6025c5BFf3b7` | `0x0841BD0B734E4F5853f0dD8d7Ea041c241fb0Da6` |
| BSC (56) | Biswap Smart Router | Aggregator | `0x0eB6949e725A295Ecb3BEacFc3766610BC970BEF` | (factory Biswap) |
| Ethereum (1) | Uniswap V2 | V2 | `0x7a250d5630B4cF539739dF2C5dAcb4c659F2488D` | `0x5C69bEe701ef814a2B6a3EDD4B1652AD9cc5aA6f` |
| Ethereum (1) | SushiSwap V2 | V2 | `0xd9e1cE17f2641f24aE83637ab66a2cca9C378B9F` | `0xC0AEe478e3658e2610c5F7A4A2E1777cE9e4f2Ac` |
| Ethereum (1) | Uniswap V3 | V3 | `0xE592427A0AEce92De3Edee1F18E0157C05861564` | `0x1F98431c8aD98523631AE4a59f267346ea31F984` |
| Polygon (137) | QuickSwap V2 | V2 | `0xa5E0829CaCEd8fFDD4De3c43696c57F7D7A678ff` | `0x5757371414417b8C6CAad45bAeF941aBc7d3Ab32` |
| Polygon (137) | SushiSwap V2 | V2 | `0x1b02dA8Cb0d097eB8D57A175b88c7D8b47997506` | `0xc35DADB65012eC5796536bD9864eD8773aBc74C4` |
| Polygon (137) | QuickSwap V3 (Algebra) | V3 | `0xf5b509bB0909a69B1c207E495f687a596C168E12` | `0x411b0fAcC3489691f28ad58c47006AF5E3Ab3A28` |
| Arbitrum (42161) | Uniswap V3 | V3 | `0xE592427A0AEce92De3Edee1F18E0157C05861564` | `0x1F98431c8aD98523631AE4a59f267346ea31F984` |
| Arbitrum (42161) | SushiSwap V2 | V2 | `0x1b02dA8Cb0d097eB8D57A175b88c7D8b47997506` | `0xc35DADB65012eC5796536bD9864eD8773aBc74C4` |
| Base (8453) | Uniswap V3 | V3 | `0x2626664c2603336E57B271c5C0b26F421741e481` | `0x33128a8fC17869897dcE68Ed026d694621f6FDfD` |
| Base (8453) | Aerodrome | Solidly | `0xcF77a3Ba9A5CA399B7c97C74d54e5B1Beb874E43` | `0x420DD381b31aEf6683db6B902084cB0FFECe40Da` |

Lenders de flash loans por red (premium se paga al prestamista, nunca a la red): Aave V3 Pool — Ethereum `0x87870Bca3F3fD6335C3F4ce8392D69350B4fA4E2`, BSC `0x794a61358D6845594F94dc1DB02A252b5b4814aD`, Polygon `0x794a61358D6845594F94dc1DB02A252b5b4814aD`, Arbitrum `0xa97684ead0e402dC232d5A977953DF7ECDaB3D28`, Base `0xA238Dd80C259a72e81d7e4664a9801593F98d1c5` (premium 0.05%); pools V3 de PancakeSwap (fee = tier del pool).

## 7. Fuentes

- PancakeSwap V2 addresses: [developer.pancakeswap.finance/contracts/v2/addresses](https://developer.pancakeswap.finance/contracts/v2/addresses)
- PancakeSwap V3 addresses: [developer.pancakeswap.finance/contracts/v3/addresses](https://developer.pancakeswap.finance/contracts/v3/addresses)
- PancakeSwap fees (V2 0.25%, V3 tiers): [dexsheet.com/pancakeswap/fees](https://dexsheet.com/pancakeswap/fees/)
- Aave V3 flash loans (premium 0.05%): [aave.com/docs/aave-v3/guides/flash-loans](https://aave.com/docs/aave-v3/guides/flash-loans)
- Biswap smart contracts: [docs.biswap.org/biswap/general-information/biswap-smart-contracts](https://docs.biswap.org/biswap/general-information/biswap-smart-contracts)
- ApeSwap factory/router (auditado): [Fairyproof ApeSwap audit](https://www.fairyproof.com/doc/104.ApeSwapFinance-Audit-Report-102521.pdf)
- QuickSwap contracts: [docs.quickswap.exchange/overview/contracts-and-addresses](https://docs.quickswap.exchange/overview/contracts-and-addresses)
- Aerodrome (Base) router/factory: [aerodrome-finance contracts (Router.sol)](https://github.com/aerodrome-finance/contracts/blob/main/contracts/Router.sol) y [BaseScan 0xcF77a3...874E43](https://basescan.org/address/0xCf77a3Ba9A5CA399B7c97C74d54e5B1Beb874E43)
- Uniswap V3 deployments: [developers.uniswap.org/deployments](https://developers.uniswap.org/deployments) y [github.com/Uniswap/v3-periphery deploys.md](https://github.com/Uniswap/v3-periphery/blob/main/deploys.md)

Verificá siempre las direcciones en la documentación oficial de cada protocolo antes de operar en mainnet.
