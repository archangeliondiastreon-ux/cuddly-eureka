# Checklist de auditoría antes de interactuar con contratos en Uniswap / PancakeSwap

**Última actualización**: [FECHA]

> Usá esto para auditar CUALQUIER contrato de estos DEX (o forks como el nuestro) antes de depositar fondos. No reemplaza una auditoría profesional externa.

## 1. Verificación on-chain

- [ ] El contrato está **verificado en el explorador** (source code match) y la dirección coincide (`eth_getCode` != "0x").
- [ ] El deployer y el owner son direcciones conocidas (multisig, no una EOA anónima).
- [ ] No hay funciones de "mint" arbitraria, "blacklist" oculto ni cambio de owner sin timelock.

## 2. Funciones críticas (arbitraje / flash loans, como FlashArbitrage.sol)

- [ ] El callback de flash loan (`flash()` / `uniswapV3FlashCallback` / `pancakeV3FlashCallback`) **valida que msg.sender sea el pool** (`require(msg.sender == pool)`).
- [ ] El repago del préstamo + fee ocurre **dentro de la misma transacción** (atomicidad) y se verifica con `require(balance >= deuda)`.
- [ ] Hay parámetro `minProfit` y la operación **revierte entera** si no se cumple.
- [ ] `withdraw` / `withdrawToken` tienen `onlyOwner` y emiten eventos.

## 3. Seguridad general del contrato

- [ ] Protección contra **reentrancia** (ReentrancyGuard o checks-effects-interactions) en funciones que mandan ETH/tokens.
- [ ] **Oráculos**: si usa precios, que sean TWAP (time-weighted) o de fuente descentralizada, nunca precio spot de un solo pool manipulable.
- [ ] **Slippage**: parámetros `amountOutMin` / deadline en cada swap.
- [ ] Manejo de decimales correcto (tokens con 6 vs 18 decimales, fee-on-transfer).
- [ ] Eventos por cada cambio de estado (Transfer, Swap, Flash, Withdraw) para track record on-chain.
- [ ] Sin `tx.origin` para autorización; sin división entera que redondee a cero.
- [ ] Compilador fijo (pragma exacto), Solidity reciente, sin código muerto peligroso.

## 4. Despliegue y operación

- [ ] Desplegado primero en **testnet** (BSC testnet chainId 97, Sepolia, etc.) y probado con montos mínimos.
- [ ] Claves de deploy/owner en **multisig con timelock** (ej. Gnosis Safe), no en una wallet caliente.
- [ ] Plan de pausa (circuit breaker) y de emergencia documentado.
- [ ] Monitoreo: alertas de eventos grandes, de gas anómalo y de desvío de precios.

## 5. Auditoría externa y pruebas

- [ ] Auditoría por al menos una firma externa antes de mainnet con fondos reales.
- [ ] Tests: unitarios (Hardhat/Foundry), fuzzing (Echidna) e invariantes (ej. "el contrato nunca queda debiendo a un pool V3").
- [ ] Bug bounty público con alcance y pagos definidos.

## 6. Legal / compliance del operador

- [ ] Registro PSAV ante la CNV si operás en Argentina (Ley 27.739 / RG 1058/2025).
- [ ] Términos, riesgos y privacidad publicados (ver [Terms](./terms-of-service.md), [Riesgos](./risk-disclosure.md), [Privacidad](./privacy-policy.md)).
- [ ] KYC/AML para operaciones P2P de montos grandes y límites de retiro.
- [ ] Si ofrecés un token fiat-referenciado: licencia/dictamen correspondiente (EMT bajo MiCA en UE; análisis BCRA/CNV en AR) y reservas 1:1 verificables (Proof of Reserves on-chain).

## 7. Publicidad

- [ ] Los anuncios patrocinados llevan etiqueta "Patrocinado" y disclaimer de riesgo visibles.
- [ ] Nunca se prometen retornos garantizados (reglas de publicidad financiera y de cripto).
- [ ] Los anuncios rewarded son opt-in y etiquetados (política de AdMob).
