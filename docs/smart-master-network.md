# Red Smart Master: arbitraje autónomo con flash loans, pagado con tokens de publicidad

Estado: **borrador de diseño conceptual** (coming soon). Sujeto a auditoría externa y dictamen legal antes de cualquier despliegue. Nada de este documento es consejo financiero ni una promesa de ganancias.

## 1. La idea central

Una **red de contratos "master"** en BNB Smart Chain que arbitra por vos **sin poner capital propio**: el capital de cada operación es un **flash loan** (préstamo dentro de una misma transacción, sin colateral), y todas las comisiones del protocolo se pagan con el **token de publicidad** de la app (REYNA). El flujo es atómico: si al final de la transacción no se devolvió el préstamo + la comisión del prestamista, **todo revierte** y no pasa nada.

```
App (scanner + AutoExecute con Nethereum)
        │  eth_call estima ganancia ──► si minProfit > umbral, firma y envía
        ▼
┌─────────────────┐     flash loan      ┌──────────────────────┐
│  SmartMaster    │ ──────────────────► │ PancakeSwap V3 pool  │  (fee = tier del pool: 0.01%-1%)
│  (contrato      │                     │  o Aave V3 Pool      │  (premium 0.05% fijo)
│   maestro)      │ ◄────────────────── │  (sin colateral,     │
└────────┬────────┘  devuelve capital   │   una sola tx)       │
         │                               └──────────────────────┘
         │ swap multi-hop (Router V2, fee 0.25% por salto en pools V2)
         ▼
   verifica ganancia >= minProfit ── NO ──► revert total (no pasa nada)
         │ SÍ
         ▼
   devuelve préstamo + premium ─► cobra comisión en REYNA ─► reparte ganancia
   (reinvertir 50% / cashback 20% / reserva 30%)
```

## 1.1. Roles de la red (on-chain en SmartMaster.sol + registro local en la app)

| Rol | Quién es | Permiso on-chain |
|---|---|---|
| **Advertiser (publicista)** | Vos: ponés la publicidad en la app y fondeás la tesorería con esos ingresos | `ADVERTISER_ROLE`: `fundTreasuryREYNA`, `fundGas`; cashback de anunciante off-chain (10% del fee) |
| **Lender (prestamista)** | Aave V3 Pool, pools V3 de PancakeSwap (y los que se agreguen) | Registrados con `registerLender` (`LENDER_ROLE`); su fee/premium se les paga a ellos (LPs/protocolo), no a nosotros |
| **Executor (ejecutivista)** | El bot que ejecuta los arbitrajes | `EXECUTOR_ROLE`: `startArbPancakeV3`, `startArbAaveV3`, `publishSignalAttestation` |
| **Administrator (administrador)** | Owner / multisig recomendado | `ADMIN_ROLE`: params, pausa, roles, destinos, `setSustainabilityMode` |
| **Seller (vendedor)** | Vendedores verificados P2P / Santuario | `SELLER_ROLE` (P2PEscrow.sol): KYC de vendedor + garantía patrimonial 1 año |

**Redes que faltan agregar on-chain (roadmap):** Aave V3 en Ethereum/Arbitrum/Base/Polygon, PancakeSwap V3 en otras chains EVM, Venus (flash loans en BNB Chain), Biswap/Thena, Uniswap V3 (Ethereum/Base/Arbitrum), Curve/Ellipsis (multi-stable), P2PEscrow y Santuario desplegados con rol vendedor. En la app se listan con `trader roles`.

**Modo sostenibilidad y autonomía (default ON):** `sustainabilityMode=true` en el contrato hace que `withdraw`/`withdrawBNB` reviertan: **0% de fees a bolsillos privados**. La ganancia neta se reparte 50% re-inversión en tesorería, 20% cashback a usuarios verificados, 30% reserva/buyback-burn de REYNA; la comisión del protocolo se cobra en REYNA desde la tesorería; y el gas se paga con **BNB propio** fondeado por ingresos de publicidad (`fundGas`), así la red es autónoma y no depende de fondeo externo.

## 2. Arquitectura de la red de contratos

| Contrato | Rol en la red |
| --- | --- |
| `contracts/SmartMaster.sol` | Contrato maestro: pide el flash loan, ejecuta la ruta multi-hop, devuelve el préstamo, cobra comisión en REYNA y reparte la ganancia. Tiene límites (`maxAmountPerArb`), `minProfit` por operación, pausa de emergencia y retiro solo por el owner. |
| `contracts/FlashArbitrage.sol` | Versión simple ya existente: flash loan de pool V3 + doble swap en pairs V2. El SmartMaster lo generaliza a rutas multi-hop y dos fuentes de flash loan. |
| `contracts/ReynaToken.sol` | **Token de publicidad (REYNA)**: con él se pagan las comisiones del protocolo (`protocolFeeBps` + `reynaFeePerArb`), el cashback a usuarios con email verificado y la tesorería del token (recompra/quema con parte de los ingresos por publicidad). |
| `contracts/P2PEscrow.sol` | Escrow P2P: los pagos grandes entre usuarios se hacen con REYNA vía escrow, la app nunca custodia. |
| `contracts/SantoReceptacle.sol` | SANT respaldado 1:1 en metales: fondo de valor del ecosistema, separado de la red de arbitraje. |
| `contracts/dex/DexRegistry.sol` | Registro on-chain de **todos los DEX** de la chain (router/factory/quoter/fee/tipo/activo). SmartMaster resuelve desde ahí los routers para arbitraje multi-DEX. |
| `contracts/networks/ChainRegistry.sol` | Registro **hub multi-chain**: cada red EVM (chainId, wrapped native, contratos desplegados, lenders) + attestation cross-chain de señales. |

Fuentes de flash loan (elegibles por operación, verificadas con fuentes):

- **Aave V3** (`flashLoanSimple`): premium fijo de **0.05%** sobre el monto prestado, cobrado al final de la misma transacción; el total se reparte entre LPs y la tesorería del protocolo, y puede cambiar por voto de gobernanza ([Aave V3 Docs, Flash Loans](https://aave.com/docs/aave-v3/guides/flash-loans)).
- **PancakeSwap V3** (`pool.flash`): la comisión es el **fee tier del propio pool** (0.01%, 0.05%, 0.25% o 1% según el pool en chains EVM) ([PancakeSwap fees](https://dexsheet.com/pancakeswap/fees/)). Los swaps en pools V2 cuestan **0.25%** fijo por salto (0.17% LPs, 0.0225% tesorería, 0.0575% buyback de CAKE).

## 2.1. Multi-DEX y multi-chain: todo en los exchangers DeFi

La red no depende de un solo exchanger. Hay dos registros on-chain (ver detalle en [docs/multi-dex-multi-chain.md](multi-dex-multi-chain.md)):

- **`DexRegistry`** (uno por chain): registra cada DEX (PancakeSwap V2/V3, Biswap, ApeSwap en BSC; Uniswap/SushiSwap en Ethereum; QuickSwap/SushiSwap en Polygon; Uniswap/SushiSwap en Arbitrum; Uniswap/Aerodrome en Base) con su router/factory/fee. `SmartMaster.setDexRegistry(...)` lo vincula, y `startArbMultiDexPancakeV3` / `startArbMultiDexAaveV3` ejecutan arbitraje **entre dos DEX distintos cualesquiera** (pata A en `dexA`, pata B en `dexB`), resolviendo los routers on-chain con `getV2Router`. Evento `ArbExecutedMultiDex(dexA, dexB, ...)`.
- **`ChainRegistry`** (hub, desplegado una vez): registra cada red EVM (BSC 56/97, Ethereum 1, Polygon 137, Arbitrum 42161, Base 8453) con wrapped native, contratos desplegados (SmartMaster/DexRegistry/REYNA/SANT) y lenders, más `attestSignal(chainId, hash, meta)` para el track record cross-chain.
- **Tokens DEX-ready**: REYNA y SANT son BEP-20/ERC-20 planos (sin blacklist ni impuesto), listables como par en cualquiera de esos DEX.
- Catálogos off-chain: `config/dexs.example.json` y `config/networks.example.json`; en la CLI: `trader dexs [chainId]` y `trader networks`; en settings: `DexRegistryAddress`, `ChainRegistryAddress`, `DexCatalogPath`, `NetworkCatalogPath`.

## 3. Flujo paso a paso de una operación

1. **Escaneo off-chain**: la app recorre los pares configurados, estima la ganancia con `eth_call` (simulación) y solo firma si la ganancia estimada supera el umbral.
2. **Flash loan**: `SmartMaster.startArbPancakeV3()` o `startArbAaveV3()` piden el préstamo al provider elegido; el provider transfiere los tokens y llama al callback del master **en la misma transacción**.
3. **Ejecución multi-hop**: dentro del callback, el master aprueba el Router V2 y ejecuta `swapExactTokensForTokens` con la ruta (ej. WBNB → USDT → CAKE → WBNB).
4. **Verificación atómica**: si `amountOut < amountOwed + minProfit`, el contrato revierte con `NotProfitable` y **toda la transacción se deshace** (no se perdió nada salvo el gas).
5. **Devolución**: el master transfiere `amountOwed` (préstamo + premium/fee) al provider. Si el saldo no alcanza, revierte (`LoanNotRepaid`).
6. **Comisión en REYNA**: la tesorería del master paga `reynaFeePerArb + protocolFeeBps` de la ganancia en **REYNA** al `feeCollector` (parte de esos ingresos alimentan la tesorería del token: recompra/quema).
7. **Reparto de la ganancia** (en el token operado): 50% se re-invierte como reserva del master, 20% va al pool de **cashback** para usuarios con email verificado, 30% queda como reserva/buyback. Todo emitiendo eventos (`ArbExecuted`) para un track record verificable on-chain.

## 4. De dónde sale el dinero (honestidad sobre "todo pagado con tokens de publicidad")

- **El capital de arbitraje no sale de la app ni del usuario**: sale del flash loan. Por eso no hay "fondos de fondeo" externos que devolver de antemano: el prestamista se paga a sí mismo dentro de la misma transacción.
- **Los ingresos por publicidad de la app** (AdMob, Amazon APS, rewarded opt-in) se destinan off-chain a: (a) fondear la **tesorería en REYNA** del SmartMaster (`fundTreasuryREYNA`), que es la que paga las comisiones del protocolo; (b) comprar **BNB** para la reserva de gas (`fundGas`); (c) la tesorería del token REYNA (recompra/quema) y el cashback.
- **Matiz honesto 1**: el **gas on-chain siempre se paga en BNB** (token nativo de BSC); no existe mecanismo para pagar gas en REYNA. Por eso la red mantiene una reserva de BNB fondeada con ingresos por publicidad.
- **Matiz honesto 2**: el flash loan **no es gratis**: Aave cobra 0.05% y PancakeSwap V3 cobra el tier del pool (0.01%-1%). Esa comisión hay que superarla con la ganancia del arbitraje; por eso existe `minProfit` y el revert atómico.
- **Matiz honesto 3**: sin una **semilla inicial** (REYNA en la tesorería + BNB para gas + límites configurados) la red no puede operar; el arbitraje no crea dinero de la nada, captura diferencias de precio entre pools que ya existen.

### 4.1 ¿Quién pone la publicidad? (el lado de la demanda, verificado)

El proyecto (vos, como **publisher/editor**) no elige quién se anuncia: los anuncios los ponen los **anunciantes que compran inventario en cada red**, en una subasta por impresiones/clics (eCPM/CPC). Según la red, la demanda es distinta:

- **AdMob (Google)**: advertisers de Google Ads en general (apps, e-commerce, servicios). El pago al editor es en **fiat (USD)**, mensual (alrededor del día 21) una vez superado el umbral de pago (p. ej. USD 100), con método de pago verificado (transferencia bancaria, PayPal, etc.) y verificación de cuenta + PIN ([AdMob Help, pasos para cobrar](https://support.google.com/admob/answer/3001017), [umbrales de pago](https://support.google.com/admob/answer/2772208)).
- **Amazon APS**: advertisers del ecosistema Amazon (marcas, apps). Pago en fiat vía la cuenta de Amazon Publisher Services, con su propio umbral.
- **Redes crypto nativas** (Coinzilla, A-ADS, Bitmedia, Cointraffic, AdsGram, Adsun): la demanda son **proyectos cripto** (exchanges, wallets, DeFi, juegos) que no pueden o no quieren anunciarse en Google Ads (restricciones de Google para cripto). En 2026 siguen operando y pagando: CPM de referencia desde ~USD 0.04 (A-ADS) hasta ~USD 40 según red y formato; algunos pagan en BTC o USDC, otros en fiat; comisiones típicas ~20% (A-ADS) ([adbench.io, CPM/CPC 2026 de 14 redes](https://adbench.io/crypto-cpm-cpc-rates/), [adbench.io, marketplaces comparados](https://adbench.io/crypto-ad-network-marketplaces-compared/), [Adsun, comparativa 2026](https://adsun.io/crypto-ad-network-comparison-2026)).

**Matices honestos**: los ingresos por publicidad son **variables** (dependen de la demanda de anunciantes, la geografía del usuario, el consentimiento de privacidad ATT/GDPR y la tasa de llenado "fill rate"); varias redes **restringen contenido paranormal/oculto**, por eso los listings del Santuario son contenido de usuarios y los anuncios servidos deben cumplir las políticas de cada red; el cashback se calcula sobre los ingresos **reales** de publicidad (`CashbackBps`, 20% por defecto) solo para usuarios con email verificado, nunca sobre ingresos inventados.

**Faucets de testnet** (para probar la red sin arriesgar fondos reales; hoy la app soporta BSC testnet pero todavía no tiene lista de faucets integrada, queda como feature del roadmap): faucet oficial de BNB Chain para tBNB (0.3 BNB cada 24 h, requiere ~0.002 BNB en mainnet) ([BNB Chain testnet faucet](https://www.bnbchain.org/en/testnet-faucet), [BSC Develop, Faucet](https://docs.bnbchain.org/bnb-smart-chain/developers/faucet/)) y faucet de PancakeSwap para tokens de testnet.

### 4.2 ¿Quién es el publicista y quién corre la campaña en web3?

- **El publicista (anunciante) es un tercero, no la app**: típicamente proyectos cripto (exchanges, wallets, protocolos DeFi, iGaming) que no pueden anunciarse en las grandes redes porque Google Ads solo admite exchanges y billeteras certificadas en regiones habilitadas, con certificación obligatoria (política de "Cryptocurrencies and related products", actualizada en 2026) ([Google Ads Policy, criptomonedas](https://support.google.com/adspolicy/answer/14009787?hl=es-419), [actualización ago/2026](https://support.google.com/adspolicy/answer/17264747?hl=en)); por eso existen las redes web3 ([cryptoinfrastructure.io, "when Google and Meta say no"](https://cryptoinfrastructure.io/crypto-ad-networks/)).
- **La red es la que corre la campaña**: el anunciante crea la campaña en el dashboard de la red (Coinzilla, A-ADS, Bitmedia, Cointraffic, Adsun, Blockchain-Ads, etc.), deposita (fiat o cripto: BTC/USDT/TON según la red), sube creatividades, define objetivo, segmentación (geo, dispositivo, y en redes web3 algunas ofrecen *wallet targeting* on-chain) y presupuesto por CPM/CPC; la red hace la subasta, sirve el anuncio ganador en las propiedades de los editores vía tag/SDK y rinde cuentas al anunciante ([Blockchain-Ads, crear campaña](https://www.blockchain-ads.com/help-articles/create-a-campaign), [Cointraffic FAQ, primera campaña](https://faq.cointraffic.com/en/articles/3062475-how-to-create-your-first-crypto-ad-campaign), [Adgora, guía 2026](https://adgora.net/blog/crypto-advertising-guide-2026/)). Formatos típicos: banner, nativo, pop-under y push ([Coinzilla, formatos](https://coinzilla.com/blog/crypto-ad-formats-explained/)). Algunas son self-serve anónimas (A-ADS) y otras premium con revisión (Coinzilla) ([adbench.io, A-ADS vs Coinzilla 2026](https://adbench.io/a-ads-vs-coinzilla/)).
- **En la app, la red de ads es opcional y conectable**: AdMob está integrado en Android (`Jc.AdMob.Avalonia.Android`); Amazon APS y las redes crypto quedan como **red opcional configurable** (coming soon) en Configuración. La app es solo una propiedad de editor con su unidad de anuncio/placement ID: no corre la campaña, no elige al anunciante ni fija el precio; eso lo hace la red. Reglas de brand safety de la app: nunca auto-click en anuncios, nunca disfrazar anuncios de captcha, mostrar los anuncios solo dentro de su contenedor etiquetado y reportar creatividades engañosas a la red.
- **Riesgo real**: en redes poco moderadas pueden aparecer anuncios de estafas; por eso la app no permite interacción automática con el anuncio y el cashback se calcula sobre ingresos liquidados reales, no sobre impresiones inventadas.

## 5. Parámetros de riesgo del contrato maestro

- `maxAmountPerArb`: monto máximo por operación (limita exposición por ruta).
- `minProfit` por operación: si la ganancia no lo alcanza, revert atómico.
- `paused`: circuit breaker; `setPaused(true)` detiene nuevas operaciones al instante.
- `onlyOwner` en todas las funciones administrativas y de retiro (`withdraw`, `withdrawBNB`).
- Verificación estricta de callbacks: `msg.sender` debe ser exactamente el provider configurado (`BadProvider`).
- Reentrancy: el contrato no hace llamadas externas antes de actualizar su estado en `_runArb` (checks-effects-interactions) y los callbacks solo aceptan llamadas del provider.

## 6. Riesgos reales (sin endulzar)

- **Bots MEV / sandwich**: en BSC los searchers ven transacciones pendientes; una operación de arbitraje puede ser front-run y dejarte con `minProfit` incumplido (revert) o peor resultado. Mitigación: usar Flashbots-like private relay si la chain lo soporta, slippage mínimo, rutas cortas.
- **Riesgo de smart contract**: un bug puede drenar la tesorería del master (REYNA/BNB/reservas). Mitigación: auditoría externa obligatoria, límites, pausa, retiro solo owner, pruebas (ver `src/DefiArbApp.Tests` para la lógica off-chain).
- **Riesgo de mercado**: los diferenciales de precio entre pools se cierran rápido; la ganancia neta suele ser pequeña después de comisiones (0.05% Aave + 0.25% por salto V2) y gas.
- **Regulación**: en Argentina, operar cripto como prestador de servicios sobre activos virtuales puede encuadrar en la Ley 27.739 (PSAV ante CNV, RG 1058/2025) y normativa UIF; en la UE aplica MiCA. Requiere dictamen legal. REYNA **no es una inversión**: no promete retorno.
- **Multi-cadena y ejecución**: los contratos son EVM estándar y se despliegan en varias cadenas (BSC por defecto; también Ethereum, Base, Arbitrum, Polygon) cambiando router/factory/chainId en `settings.json`. La red puede ejecutarse desde el **CLI puro (CPU)** del trader (`trader run ...`, estilo Ollama, sin GPU) o desde la app gráfica; la GPU solo sirve a la interfaz. El volumen de trading proviene solo de operaciones reales: nunca se genera volumen artificial (wash trading es ilegal). Ver `docs/legal/risk-disclosure.md` §8-9: probá primero en testnet, auditoría externa obligatoria, y operá solo con dinero que estés dispuesto a perder.
- **La app nunca custodia**: las claves privadas del master viven en el vault cifrado (AES-256-GCM + ML-KEM-768 híbrido) de la app; la app firma y envía, pero los fondos del master solo se mueven por el propio contrato.

## 7. Integración con la app (roadmap)

1. Scanner de pares + estimación con `eth_call` (ya existe para `FlashArbitrage`).
2. Nuevos ajustes: dirección de `SmartMaster`, provider (PancakeV3/AaveV3), `maxAmountPerArb`, `minProfit`, `AutoExecute`.
3. Firma con Nethereum desde el vault cifrado; track record leyendo eventos `ArbExecuted` con `eth_getLogs`.
4. Cashback: el 20% de ganancia dirigido al `cashbackPool` se distribuye a usuarios con email verificado (código de 9 dígitos) según `CashbackService.ComputeCashback`.
5. Auditoría externa del contrato publicado en el repo con hash on-chain (`publishAuditAttestation` de `SantoReceptacle.sol` como mecanismo de publicación).

## 8. Fuentes

- Aave V3, "Flash Loans" (premium 0.05%, `FLASHLOAN_PREMIUM_TOTAL`): https://aave.com/docs/aave-v3/guides/flash-loans
- PancakeSwap fees (V2 0.25% fijo; V3 tiers 0.01%/0.05%/0.25%/1%; reparto v2 0.17/0.0225/0.0575): https://dexsheet.com/pancakeswap/fees/
- PancakeSwap V3 `flash()`: la comisión es el fee del pool (ver documentación oficial de PancakeSwap V3).
- Argentina: Ley 27.739 y RG CNV 1058/2025 (PSAV), normativa UIF; UE: MiCA (ART/EMT).
