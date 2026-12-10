# Declaración de Riesgos — DeFi Arb App

**Última actualización**: [FECHA]

> Leer antes de usar. Nada de esto es asesoramiento financiero. **Podés perder todo el capital invertido.**

## 1. Riesgo de mercado

Los criptoactivos son extremadamente volátiles. Precios, spreads y liquidez cambian en segundos. Una ejecución puede fallar por **slippage** (el precio se mueve antes de minar la transacción).

## 2. Riesgo de smart contracts

Aunque un contrato esté auditado, puede tener bugs o ser explotado (reentrancia, oráculos manipulables, errores de redondeo, claves comprometidas). Verificá siempre el código on-chain (`eth_getCode`) y empezá en **testnet** con montos mínimos. Ver [Checklist de auditoría](./audit-checklist-uniswap-pancakeswap.md).

## 3. Riesgo de ejecución del arbitraje

- **Flash loans**: si la operación no devuelve el préstamo + fee, la transacción revierte y solo perdés el gas.
- **Gas y RPC**: gas alto, RPC caído o nonce mal calculado pueden dejar operaciones a medias.
- **Front-running / MEV**: otros bots pueden ver tu transacción pendiente y adelantarse.

## 4. Riesgo de tokens propios (REYNA / Reynas)

- **REYNA** es un token de utilidad/advertising: **no promete retorno, revalorización ni dividendos**.
- **Reynas** (concepto) sería un token referenciado a fiat con reservas 1:1 en fideicomiso; aun así, hay riesgo de depeg, de contraparte del fideicomiso y regulatorio. Nunca está garantizado.

## 5. Riesgo de publicidad y patrocinados

Los proyectos patrocinados son de terceros y de alto riesgo. Hacé tu propia investigación (DYOR). Reportalos desde la app si detectás algo raro.

## 6. Riesgo de seguridad y custodia

- La app es **no custodial**: la clave privada está cifrada en tu dispositivo bajo tu contraseña maestra. **Si la perdés, nadie puede recuperarla.**
- Protegé tu dispositivo (bloqueo, antivirus, no instalar software dudoso). El vault de contratos usa cifrado post-cuántico híbrido (ML-KEM-768 + AES-256-GCM, FIPS 203), pero la seguridad real depende de tu contraseña.

## 7. Riesgo regulatorio y fiscal

La regulación cripto cambia seguido (CNV/PSAV y BCRA en Argentina; MiCA en la UE). Declará tus tenencias y ganancias según corresponda (ARCA: Bienes Personales, Ganancias). Consultá a un contador.

## 8. Aclaraciones de alcance (multi-cadena, CPU/CLI, volumen real)

- **Multi-cadena**: los contratos (`FlashArbitrage`, `SmartMaster`, `ReynaToken`, `P2PEscrow`, `SantoReceptacle`) son Solidity EVM estándar (`^0.8.24`) y se despliegan en **varias cadenas EVM** (BSC, Ethereum, Base, Arbitrum, Polygon, etc.), no solo BSC. Router, factory, pools y `chainId` se configuran en `settings.json`; BSC testnet (chainId 97) es la default para pruebas.
- **Ejecución por comandos (CLI puro, CPU)**: el motor de trading y el CLI `trader` corren como proceso local en **CPU** (sin GPU); la GPU solo se usa para la interfaz gráfica (Avalonia) cuando hay pantalla. El launcher admite **más de un tipo de CLI** a la vez: la consola `trader` (estilo Ollama: `list/pull/run/ps/stop/rm`) y la app gráfica de escritorio/móvil.
- **Volumen de trading real, nunca artificial**: el hardware (CPU o GPU) jamas se usa para "dar volumen". El volumen proviene únicamente de operaciones reales de usuarios. **No hacemos wash trading ni volumen simulado**: eso es manipulación de mercado y es ilegal en la mayoría de las jurisdicciones (CNV/UIF en Argentina, SEC/CFTC en EE.UU., MiFID/MAR en la UE).
- **Entorno de alta demanda y valor**: el valor del ecosistema viene de ingresos **reales** de publicidad, arbitraje real sobre diferencias de precio existentes y los tokens (REYNA/SANT). No hay promesas de retorno ni revalorización garantizada.

## 9. Esto NO es un prototipo funcional al 100% (estado PRE-ALFA)

- Todo el proyecto es **borrador pionero (coming soon)**: debe **probarse primero en testnet** (BSC testnet, chainId 97, con el [faucet oficial](https://www.bnbchain.org/en/testnet-faucet)) y con montos mínimos.
- **Es pre-alfa: es normal que falle.** Bugs, RPC caídos, reverts y señales incorrectas van a aparecer; reportalos (issue en el repo con logs, sin claves ni datos sensibles). No uses fondos reales hasta que haya auditoría externa + dictamen legal + pruebas en testnet.
- Antes de cualquier despliegue en mainnet se requiere **auditoría externa de los contratos** y **dictamen legal** (PSAV/CNV, Ley 27.739, RG 1058/2025 en Argentina; MiCA en la UE).
- **Operá solo con el dinero que estés dispuesto a perder.** Nada de acá es asesoramiento financiero.
- **RAM = capa de datos rápida y volátil**: el motor local (y el CLI `trader`) guardan en memoria (RAM) el historial reciente de precios, las señales y los caches para transferir datos rápido entre ticks; al cerrar el proceso se pierde. La RAM nunca es persistente: en disco solo van settings, manifests y secretos **cifrados** (AES-256-GCM + ML-KEM-768 bajo tu contraseña maestra); la clave privada solo existe en memoria, jamas en texto plano en disco.

## 10. Reconocimiento

Al usar la app declarás que leíste y entendiste estos riesgos y que invertís solo lo que podés perder.
