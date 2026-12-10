# trader - CLI del motor de trading local (estilo Ollama)

`trader` es la consola del **motor de trading 100% local** de DeFi Arb App: corre en tu
dispositivo como un proceso aparte (estilo `ollama run <modelo>`), tus claves y datos no
salen a la nube, y por defecto **todo es PAPER** (solo emite senales, no opera).

## Build y run

```
dotnet build src/DefiArbApp.Trader
dotnet run --project src/DefiArbApp.Trader -- list
```

## Comandos

```
trader list                                # estrategias instaladas y disponibles
trader pull arbitrage                      # instala la estrategia en ~/.defiarbapp/trader/models
trader run arbitrage --paper               # corre en PAPER y streamea senales (Ctrl+C frena)
trader run arbitrage --live                # LIVE: solo arbitraje + AutoExecute + contrato
trader ps                                  # estrategias corriendo ahora (con PID)
trader stop all                            # frena la corrida via flag
trader rm arbitrage                        # desinstala del store local
trader show arbitrage                      # manifest JSON de la estrategia
trader perf                                # CPU/nucleos/hilos, DOP, GC y JIT (multi-core)
trader partners                            # partners registrados + tu codigo de referido
trader partners mylink PancakeSwap         # tu link de referido para ese partner
trader vip                                 # planes VIP, tier actual, modo cero riesgo
trader privacy status                      # privacidad local-first (export|delete para datos locales)
trader news --vip 10                       # digest de noticias (lexicon simple, no IA; --vip = feeds extra del tier)
trader risk list                           # foro de riesgos (reddit de riesgos: scam, contratos, exchanges, legales)
trader risk add Scam "titulo" "cuerpo" https://evidencia   # publicar (Scam exige evidencia)
trader risk vote <id> up                   # votar (un voto por instalación)
trader community list                      # suscripciones a la red social de la comunidad
trader community sub discord               # suscribirse a un canal
trader ads status                          # política de ads: cooldown, banner, no invasiva

# Solicitar corridas de trading algoritmico (cola + proceso master)
trader request arbitrage --paper                          # encola una solicitud (PAPER por defecto)
trader request momentum --in 30 --max-minutes 60          # programa a futuro y con duración máxima
trader request grid --param pollIntervalMs=1000           # parámetros de la corrida
trader requests --pending                                 # estado de la cola
trader cancel <id>                                        # cancela una solicitud
trader serve --poll 2000                                  # proceso MASTER: ejecuta la cola con el motor
trader roles                                              # roles de la red (advertiser/lender/seller/executor/admin) + redes faltantes on-chain
trader roles set executor 0x...                           # registra la dirección de un rol
trader sponsors                                           # patrocinados: fees y cashback de anunciantes
trader sponsors pay <id> 100                              # registra pago de fee (acredita cashback al anunciante)
trader dexs                                               # catalogo de exchangers DeFi (DEX) de la red configurada
trader dexs 56                                            # catalogo de DEX de otra chain (ej. BSC mainnet)
trader networks                                           # redes EVM de la red SmartMaster (hub ChainRegistry + contratos por chain)
```

Sostenibilidad: `SustainabilityMode=true` (default) = sin fees a privados; en el contrato,
`sustainabilityMode` bloquea `withdraw`/`withdrawBNB` y los fees van a tesorería, cashback,
quema y reserva de gas en BNB (autonomía).

Las solicitudes viven en `~/.defiarbapp/trader/requests/<id>.json` (estado) y `<id>.log`
(senales con hash keccak, igual que en `run`). El `serve` ejecuta una a la vez (FIFO),
`--live` queda bloqueado salvo `MembershipService.CanRunLive` (ZeroRiskMode OFF +
AutoExecute + contrato desplegado + términos aceptados).

Al arrancar, el CLI aplica tuning de rendimiento (`PerformanceService.ApplyRuntimeTuning`):
todos los núcleos/hilos lógicos, ThreadPool amplio, GC de baja latencia y JIT warm-up.

Estrategias disponibles: `arbitrage`, `grid`, `dca`, `momentum`, `newsreview` (definidas en
`DefiArbApp.Core` como `StrategyKind` y evaluadas por `TradingEngineService`).

## newsreview: el experto maestro en noticias

`trader run newsreview --paper` lee los feeds RSS de `settings.json` (`NewsFeeds`), filtra
titulares recientes (`NewsMaxAgeMinutes`) que mencionen tus tokens (`NewsTokens` o
`MonitoredStables`) y emite señal BUY/SELL según sentimiento (lexicón EN/ES simple en
`NewsAnalystService`, **no es IA ni predice nada**: siempre se muestra fuente, score y hora).

Cada señal imprime su **hash keccak256** (`hash=0x...`). Ese hash se puede anclar on-chain con
`SmartMaster.publishSignalAttestation(hash, meta)` (solo owner, desde la app), así el track
record de señales queda verificable en la blockchain sin exponer datos privados
(evento `SignalAttested`).

## Arquitectura en RAM (datos rápidos en memoria)

El motor guarda en **RAM** el historial reciente de precios (`_prices`, últimas 60 velas), las
señales emitidas y los estados de las estrategias: es la capa de datos rápida para transferir
información entre ticks sin tocar disco (latencia de microsegundos). Es **volátil**: al cerrar
`trader` se pierde. En disco solo quedan `settings.json`, los manifests del store
(`~/.defiarbapp/trader/models`) y secretos cifrados; la clave privada solo vive en memoria.

## Estado pre-alfa

Esto es **pre-alfa**: es normal que falle (reverts, RPC caído, señales incorrectas). Reportá
bugs con logs; probá primero en BSC testnet (chainId 97) y operá solo con dinero que estés
dispuesto a perder (ver `docs/legal/risk-disclosure.md` §9).

## Seguridad (igual que en la app)

- Por defecto **PAPER**: `trader run <x>` sin flags solo emite senales por consola.
- `--live` se permite **solo** para `arbitrage`, con `AutoExecute=true` y `ContractAddress`
  configurado en `settings.json`; la ejecucion va via contrato propio
  (`FlashArbitrage`/`SmartMaster`, flash loan atomico), nunca con claves en el proceso.
- Las claves privadas jamas se escriben en disco sin cifrar: el vault usa
  AES-256-GCM + ML-KEM-768 (híbrido post-cuantico) bajo tu contrasena maestra.
- En acciones sensibles la app exige captcha (o anuncio rewarded opt-in etiquetado).

## Store local (estilo ~/.ollama)

- `~/.defiarbapp/trader/models/<estrategia>.json` - manifest de cada estrategia instalada (`pull`).
- `~/.defiarbapp/trader/running.json` - estado para `ps` entre procesos.
- `~/.defiarbapp/trader/stop.flag` - flag que `stop` escribe y `run` lee en cada tick.
