# DeFi Arb App

App multiplataforma hecha con **Avalonia UI 12** (C# + AXAML): una misma base de código genera la app para **Windows, Linux y macOS** (proyecto Desktop), **Android** (APK, celular y tableta) e **iOS** (requiere macOS). Incluye el contrato inteligente con **flash loan** para arbitraje en PancakeSwap (BSC), el escáner de oportunidades, la ejecución firmada con Nethereum, **sign up opcional sin KYC** (email verificable por código, teléfono opcional, 2FA TOTP opcional con Google Authenticator), **cashback** con parte de los ingresos por publicidad, una **landing page** propia (con cashbacks y productos holísticos "coming soon"), una pantalla de **Comunidad**, una de **Incentivos** (patrocinados, AdMob, VIP, exchangers coming soon) y una de **TrackRecord** con el roadmap coming soon: **arbitraje P2P con escrow on-chain**, el **token de publicidad REYNA**, **pagos de grandes sumas con REYNA**, **arbitraje multi-stable** entre exchangers y PancakeSwap, y **captcha con anuncio (opt-in)**.

> ⚠️ **Aviso de riesgo**: los criptoactivos son volátiles y de alto riesgo. Nada de esta app es consejo financiero. El token REYNA no promete retorno ni revalorización. Probá primero en **testnet** con `AutoExecute` apagado. DYOR.

## Plataformas soportadas

| Plataforma | Proyecto head | Comando |
| --- | --- | --- |
| Windows / Linux / macOS | `DefiArbApp.Desktop` (`UsePlatformDetect()` detecta el SO solo) | `dotnet run --project src/DefiArbApp.Desktop` |
| Android (APK, celular y tableta) | `DefiArbApp.Android` (net10.0-android) | `dotnet run --project src/DefiArbApp.Android -f net10.0-android` |
| iOS / iPadOS | `DefiArbApp.iOS` (net10.0-ios, requiere macOS) | `dotnet run --project src/DefiArbApp.iOS -f net10.0-ios` |

- Documentación oficial: [Avalonia 12](https://avaloniaui.net/blog/avalonia-12/), [Avalonia mobile](https://avaloniaui.net/avalonia/mobile), [plataformas soportadas](https://docs.avaloniaui.net/docs/supported-platforms).

## Requisitos y build

- .NET 10 SDK. Android: JDK 17 + Android SDK API 35 + `dotnet workload install android` (min API 24 por el SDK Next-Gen de AdMob). iOS: macOS + Xcode + `dotnet workload install ios`.
- Desktop (Win/Linux/mac): `dotnet run --project src/DefiArbApp.Desktop`.
- Android: `dotnet run --project src/DefiArbApp.Android -f net10.0-android`; APK release: `dotnet publish src/DefiArbApp.Android -c Release -f net10.0-android -o ./apk`.
- iOS: `dotnet run --project src/DefiArbApp.iOS -f net10.0-ios`.
- Tests unitarios (xUnit): `dotnet test src/DefiArbApp.Tests` (TOTP RFC 6238, código de email de 9 dígitos, matemática del cashback).
- Los contratos se despliegan aparte (Remix/Hardhat) en BSC **testnet** primero.
- Seguridad: la clave privada se guarda cifrada **AES-256-GCM** con tu contraseña maestra; nunca en texto plano. Empezá en testnet con `AutoExecute` apagado.

## Master Service carrier (estilo servicios de Google en Android)

La UI de Avalonia es frágil, así que la lógica pesada vive en un **carrier master service** independiente
(`IMasterServiceHost`/`MasterServiceHost` en Core, cableado en `AppServices.Master`): hospeda el motor de
trading, el analista de noticias y el escáner como proceso de larga duración, con estado persistido en
`host-state.json` (solo datos no sensibles). La UI puede cerrarse o romperse y reabrirse sin perder señales:
- **Android**: `MasterForegroundService` (foreground service con notificación ongoing + `StartSticky`,
  permisos `FOREGROUND_SERVICE`/`FOREGROUND_SERVICE_DATA_SYNC`/`POST_NOTIFICATIONS` en el manifest); el motor
  arranca solo con la app. Honestidad: el battery saver puede matar el proceso; por eso `Sticky` + estado en disco.
- **Desktop**: el host arranca en `Program.Main`; cerrar la ventana solo la oculta (`ShutdownMode.OnExplicitShutdown`),
  el motor sigue corriendo; salida real solo con `App.ExitApp()`.
- Siempre arranca en **modo paper**; live solo desde la app con `AutoExecute` + contrato desplegado.

## Arranque preconfigurado (out-of-the-box, modo paper en testnet)

El código ya sale preconfigurado para **BSC testnet (chainId 97)** en modo seguro (paper):
RPC público (`bsc-testnet-rpc.publicnode.com`), router/factory oficiales de PancakeSwap V2 en
testnet (`0xD99D1c33F9fC3444f8101754aBC46c52416550D8` / `0x6725F303b657a9451d8BA641348b6761A6CC7a17`,
[fuente oficial](https://developer.pancakeswap.finance/contracts/v2/addresses)), WBNB testnet como
TokenA, `AutoExecute=false`, feeds de noticias por defecto y captcha activado. Plantilla completa en
`settings.example.json` (copiar a `~/.config/DefiArbApp/settings.json` o dejar que la app la cree).
Para mainnet (chainId 56) cambiar a router `0x10ED43C718714eb63d5aA57B78B54704E256024E` y factory
`0xcA143Ce32Fe78f1f7019d7d551a6402fC5350c73`. El CLI `trader` también se preconfigura solo: en el
primer arranque autoinstala las 5 estrategias en `~/.defiarbapp/trader/models`.

## Arquitectura

```
src/DefiArbApp.Core      lógica compartida (MVVM: Views + ViewModels + Services + Models)
src/DefiArbApp.Desktop   head Windows/Linux/macOS (un solo proyecto, UsePlatformDetect)
src/DefiArbApp.Android   head Android (AvaloniaMainActivity + Application con AdMob)
src/DefiArbApp.iOS       head iOS (AvaloniaAppDelegate, compila solo en macOS)
src/DefiArbApp.Trader    CLI estilo Ollama del motor local: list/pull/run/ps/stop/rm (paper por defecto; estrategias: arbitrage, grid, dca, momentum, newsreview)
contracts/FlashArbitrage.sol   contrato del arbitraje atomico
contracts/SmartMaster.sol      red maestra de arbitraje con flash loans + comisiones en REYNA (coming soon)
contracts/ReynaToken.sol       token BEP-20 de publicidad REYNA (coming soon)
contracts/P2PEscrow.sol        escrow on-chain para trading P2P (coming soon)
```

- **Core**: `CommunityToolkit.Mvvm` (MVVM), `Nethereum.Web3` (firmar y enviar transacciones EVM en BSC).
- **Android**: además `Jc.AdMob.Avalonia.Android` 5.0.0 para anuncios AdMob (banner, intersticial y rewarded).
- Cada head registra `AppServices.LinkOpener` (abrir URLs en el navegador del sistema) y, solo en Android, `AppServices.AdsService = new AdMobAdsService()`.

## Funcionalidades

### 1. Arbitraje con flash loan (contrato inteligente)

`contracts/FlashArbitrage.sol` implementa arbitraje **atómico** en PancakeSwap (BSC): pide un flash loan de un pool V3, hace swap en el pair V2 "caro" y luego en el "barato", devuelve préstamo + fee en la **misma transacción**, revierte si la ganancia es menor que `minProfit`, y solo el dueño puede retirar (`withdraw`/`withdrawBNB`). La app escanea los pares configurados, estima la ganancia con `eth_call` y, si `AutoExecute` está activo, firma y envía con Nethereum.

### 2. Comunidad

Pantalla con el repo de GitHub, Discord, Telegram, X y web del proyecto; los botones abren cada enlace en el navegador del sistema.

### 3. Incentivos y monetización

Pantalla con pestañas:

- **Patrocinados**: proyectos de terceros que pagan un **fee**; badge "Patrocinado" + disclaimer de riesgo; contrato verificado on-chain (`eth_getCode`) antes de mostrarse; botón **Reportar** que desactiva el aviso; ledger local `sponsored.json` con el total recaudado.
- **Anuncios**: banner **AdMob** en Android vía [`Jc.AdMob.Avalonia.Android`](https://www.nuget.org/packages/Jc.AdMob.Avalonia.Android/5.0.0) (App ID de prueba de Google por defecto; reemplazar en `AndroidManifest.xml` y en Configuración). En Desktop/iOS, placeholder para sponsors propios. Los usuarios Pro/VIP no ven anuncios. Otras opciones: **Amazon Ads (APS/TAM/UAM)**, monetización del lado publicador solo con aprobación y revisión de contenido ([docs APS](https://developer.amazon.com/docs/vega/0.21/amazon-publisher-services)); "Alibaba Ads" no tiene SDK móvil: para crypto se usan redes nativas (Coinzilla, A-ADS, Bitmedia, AdsGram, Adsun; comparativa en [Adsun](https://adsun.io/crypto-ad-network-comparison-2026)).
- **VIP**: planes Free/Premium/Prime/Deluxe/Pro/VIP con beneficios solo del **servicio** (sin anuncios, más pares, alertas, soporte, fees reducidos). **Nunca se prometen ganancias**. Pago on-chain coming soon. Incluye la wiki **Mathematic Mastery** (`docs/mathematic-mastery-wiki.md`): catálogo gamificado estilo Superpower Listing (Fandom) de "poderes matemáticos" desbloqueables por tier, donde cada poder es una etiqueta cosmética sobre un tema real de matemática, sin claims paranormales ni promesas de retorno.
- **Exchangers (coming soon)**: Binance, Bybit, OKX, Coinbase, Kraken con badge "Coming soon" y botón "Avisame cuando lance".
- **Reyna Ads (coming soon)**: resumen del token REYNA y del captcha con anuncio.

### 4. TrackRecord + roadmap coming soon

Nueva sección con:

- **Roadmap coming soon**: (a) **arbitraje P2P desde celular y tableta** con escrow on-chain; (b) **token de publicidad REYNA**; (c) **pagar envíos de grandes sumas con REYNA**; (d) **arbitraje multi-stable** (USDT/USDC/BUSD/DAI...) entre exchangers y PancakeSwap; (e) **captcha con anuncio**. Cada feature tiene botón "Avisame cuando esté listo".
- **Track record**: vacío hasta activarse; cuando se active, cada operación quedará registrada como **transacción verificable on-chain** (tx hash + chainId), leyendo los eventos de `P2PEscrow` y `ReynaToken` con `eth_getLogs`. Nunca se muestran datos inventados.
- **Ledger de ingresos por publicidad destinados a REYNA**: `reyna_ads.json` local con la parte configurada (`AdRevenueToTokenBps`, por defecto 30%); el envío on-chain a la tesorería es coming soon.

### 5. Contratos nuevos (coming soon)

- **`contracts/ReynaToken.sol`**: token BEP-20 "Reyna Ad Token" (REYNA), ERC20 estándar endurecido: suministro máximo fijo (`MAX_SUPPLY` = 1.000 millones), emisión solo por rol `minter` (tesorería, con `mint` y `mintReward` trazable), `burn`/`burnFrom` (buyback-quema), pausa de transferencias (circuit breaker `pause`/`unpause` solo-owner), aprobaciones gasless EIP-2612 (`permit`), roles (`setMinter`) y `transferOwnership`. Compatible con `IERC20` de `SmartMaster.sol`. **No es una inversión**: no promete retorno. Utilidad: tesorería con parte de los ingresos por publicidad, pagos P2P via escrow y recompensas por anuncios rewarded opt-in.
- **`contracts/P2PEscrow.sol`**: escrow on-chain para trading P2P. El vendedor crea y financia el escrow (`createAndFund`), el comprador lo acepta (`accept`), paga el fiat **off-chain** y confirma (`confirmFiatPaid`) para liberar los tokens; `cancel` antes de aceptar; `dispute` + `resolve` solo por el arbitrador (owner). La app **nunca custodia fondos**. Todos los pasos emiten eventos: track record verificable.
- **`docs/piperer-net-master-mindmap.md`**: **mapa mental de la Piperer Net Master**, la red de publicidad self-serve donde cualquiera se publicita **sin agencia** (publicista crea campaña, deposita fiat/cripto, sube creatividades, elige targeting y CPM/CPC; la red corre la subasta; los editores cobran por impresiones reales), con redes opcionales conectables (AdMob, Amazon APS, web3: Coinzilla/A-ADS/Bitmedia/Cointraffic/Adsun), Smart Master fondeado con esos ingresos, tokens REYNA/SANT, brand safety y marco legal (PSAV/CNV, MiCA).
- **Alcance y advertencias** (ver `docs/legal/risk-disclosure.md` §8-9): contratos EVM **multi-cadena** (BSC por defecto; también Ethereum/Base/Arbitrum/Polygon); ejecución desde **CLI puro en CPU** (`trader`, sin GPU) o app gráfica; el volumen de trading es solo de operaciones reales (nunca wash trading); **no es un prototipo funcional al 100%**: probar primero en testnet con auditoría externa; **operá solo con dinero que estés dispuesto a perder**.
- **`contracts/SmartMaster.sol`** + **`docs/smart-master-network.md`**: red maestra de arbitraje **con flash loans** (PancakeSwap V3 `pool.flash` o Aave V3 `flashLoanSimple`, premium 0.05%) **sin capital propio** (sin fondos de fondeo externos: el préstamo se devuelve en la misma tx o revierte todo), ejecuta rutas multi-hop por el Router V2 y **cobra la comisión del protocolo en REYNA** (token de publicidad) desde su tesorería, repartiendo la ganancia (50% reinversión / 20% cashback / 30% reserva). El gas on-chain se paga en BNB (reserva fondeada con ingresos por publicidad); sin semilla inicial (REYNA + BNB) la red no opera. Ver doc para riesgos (MEV, auditoría obligatoria, PSAV/CNV Ley 27.739).

### 6. Captcha con anuncio (opt-in)

En acciones sensibles (ej. retiros) se exige verificación: captcha matemático común **o**, si está activado en Configuración, un **anuncio rewarded voluntario** (`ShowRewarded`), siempre etiquetado como anuncio y con recompensa solo al completarlo (`OnUserEarnedReward`). Nunca se disfraza un anuncio de captcha ni se incentivan clicks (política de AdMob). Parte de esos ingresos se anota para la tesorería de REYNA.

**Lista de faucets (roadmap)**: para probar en testnet sin arriesgar fondos, la app tendrá una lista de faucets oficiales con enlace directo: BNB Chain testnet (tBNB, 0.3 BNB cada 24 h) y PancakeSwap testnet. Hoy el proyecto soporta BSC testnet pero la lista de faucets todavía no está implementada (ver `docs/smart-master-network.md` §4.1).

**Compliance**: todo contenido patrocinado va etiquetado como publicidad con disclaimer visible y sin promesas de retorno; los proyectos se verifican on-chain antes de mostrarse y son reportables. Reglas de referencia: [Coinranking sobre publicidad crypto](https://coinranking.com/blog/crypto-ad-rules). Para pagos de grandes sumas, tené en cuenta obligaciones KYC/AML e impositivas de tu jurisdicción.

### 7. Concepto "Reynas" (billete DeFi fiat, coming soon)

Está desglosado en **`docs/reynas-concept.md`**: la versión legítima de un token referenciado a pesos (ARS) es un **e-money token 1:1** con reservas fiat reales en un fideicomiso separado del patrimonio del exchanger, emisión solo contra depósitos verificados, redención siempre a la par desde esas reservas, prueba de reservas on-chain y licencias (registro **PSAV ante la CNV** en Argentina según Ley 27.739 / RG 1058/2025; **EMT bajo MiCA** en la UE). Se descartan explícitamente el respaldo con liquidez de pools, la valuación en el patrimonio del exchanger y los retiros sin reservas (reserva fraccionaria sin licencia, patrón de colapsos como UST). Requiere dictamen legal antes de cualquier implementación.

### 8. Motor de trading local (estilo Ollama) + solicitudes vía CLI master

El CLI `trader` (`src/DefiArbApp.Trader`) permite **solicitar corridas de trading algorítmico** a través de una cola persistente: `trader request <estrategia> [--paper|--live] [--in <min>] [--max-minutes N] [--param k=v]...` encola la solicitud en `~/.defiarbapp/trader/requests/<id>.json`; el proceso master `trader serve` (`RequestDispatcher` en Core) consume la cola (FIFO, una a la vez, multi-core), ejecuta la estrategia pedida con el motor y escribe las señales con su hash keccak en `<id>.log`. `trader requests` lista estados y `trader cancel <id>` frena una corrida. Todo por defecto es **PAPER** (cero riesgo); `--live` queda bloqueado salvo `ZeroRiskMode` off + `AutoExecute` + contrato desplegado + términos aceptados.

Nueva sección **Motor (trading)**: todo corre **localmente en tu dispositivo** (tus claves y datos no salen a la nube). Estrategias: **arbitraje** (spread entre pools, ejecutado via contrato propio solo en live), **grid**, **DCA** (cada 24h) y **momentum** (cruce de SMA 5/20). Por defecto funciona en modo **PAPER** (solo señales); el modo live requiere `AutoExecute` y solo ejecuta arbitraje.

### 9. Vault de contratos con cifrado post-cuántico (PQC)

Cada contrato (dirección, DEX, hash del source) se guarda en un **vault cifrado con criptografía post-cuántica híbrida**: **ML-KEM-768 (FIPS 203)** encapsula la clave de datos + **AES-256-GCM**, y **ML-DSA-3 (FIPS 204)** firma el registro para detectar manipulación (via BouncyCastle 2.7.0; estándares aprobados por NIST en agosto de 2024, [csrc.nist.gov](https://csrc.nist.gov/News/2024/postquantum-cryptography-fips-approved)). Las claves del dispositivo se protegen con tu contraseña maestra. Aviso honesto: ningún cifrado es "a prueba de todo"; el PQC híbrido protege los datos guardados hoy contra ataques futuros de computadoras cuánticas ("store now, decrypt later").

### 10. Sign up opcional sin KYC + 2FA (Google Authenticator)

La app es **no custodial**: no guardamos tus fondos ni tus claves en servidores, así que no pedimos KYC/AML para usarla. El sign up es **opcional** y sirve para verifica tu email (y activar cashback/VIP):

- En el primer arranque (pantalla de login) podés cargar **email (opcional)** y **teléfono (opcional)** junto con la contraseña maestra, y aceptar los Términos y Riesgos (obligatorio, versión 1).
- **Verificación de email**: **número de seguridad de 9 dígitos** enviado por email (válido 10 min). En desarrollo (`NullEmailSender`) el código se muestra en pantalla y queda anotado en logs; en producción se enchufa un SMTP real (SendGrid/SES/proveedor propio) implementando `IEmailSender`. (El 2FA TOTP se mantiene en 6 dígitos porque es lo que esperan las apps autenticadoras según RFC 6238/RFC 4226.)
- **2FA opcional (TOTP, RFC 6238)**: desde Configuración → Cuenta se activa con Google Authenticator u otra app compatible: se genera una clave base32 + URI `otpauth://` para el QR y **8 códigos de respaldo de un solo uso**. Al desbloquear, si el 2FA está activo, la app pide el código TOTP (ventana ±1 paso de 30s) o un código de respaldo.
- Todos los secretos (código de email, secreto TOTP, hashes de códigos de respaldo) se guardan cifrados con tu contraseña maestra (AES-256-GCM vía `CryptoStorageService`); la cuenta en sí vive en `accounts.json` local.
- **Aviso**: si operás como prestador de servicios P2P con montos grandes entre usuarios, ahí sí pueden aplicar obligaciones KYC/AML de tu jurisdicción; la app en sí no intermedia pagos.

### 11. Cashback por publicidad

- Cada ingreso **real** de publicidad (AdMob u otra red) se anota en `ads_ledger.json` y una parte configurada (`CashbackBps`, por defecto 2000 bps = **20%**) se acredita como cashback en el libro mayor local `cashback.json`, solo para usuarios con **email verificado**.
- Se ve en la pestaña **💰 Cashback** de la pantalla Incentivos. **No es un retorno prometido**: si no hay ingresos por ads, no hay cashback.
- El retiro efectivo (en REYNA u otra moneda) es **coming soon**.

### 12. Landing page propia

`landing/index.html` es una página autocontenida (sin dependencias) que se publica en GitHub Pages o cualquier hosting estático y se enlaza desde la app (Comunidad → "🌐 Landing page", o `LandingUrl` en Configuración). Incluye: hero con el valor de la app, funcionalidades, sección **💰 Cashbacks** (porcentaje configurable y condiciones), sección **🌿 Productos holísticos — Terrenos Etéricos Espirituales (COMING SOON, solo gente seria)**: acceso restringido a perfiles con email verificado y 2FA para operaciones grandes, sin spam ni esquemas piramidales, roadmap y disclaimer legal.

### 13. Suite legal para Uniswap / PancakeSwap

Nueva sección **Legal** + carpeta `docs/legal/` en el repo: Términos de Servicio, Declaración de Riesgos, Política de Privacidad y **checklist de auditoría para contratos en Uniswap/PancakeSwap** (verificación on-chain, callbacks de flash loan, reentrancia, oráculos TWAP, slippage, access control, despliegue en testnet, auditoría externa, PSAV/CNV en AR). En el primer arranque la app exige aceptar los Términos y Riesgos (checkbox en el login). Presets de DEX en Configuración: **PancakeSwap (BSC)**, **Uniswap (Ethereum)** y **Uniswap (Base)**.

### 14. Proyecto conceptual "Santuario" (marketplace holístico, coming soon)

Está desglosado en **`docs/santuario-concept.md`**: un mercado estilo Mercado Libre para **servicios holísticos** y **objetos etéricos** (incluidos "terrenos etéricos espirituales" publicados con el **plano dimensional elegido** como metadato de creencia del vendedor, sin promesas paranormales ni magia negra). Regulaciones estrictas anti-estafa (**"solo gente seria" + aceptación obligatoria de los T&C anti-scammers/anti-fakers**, con checkbox trazable por cuenta y por publicación; 9 strikes = banneo + denuncia, fraude grave = denuncia inmediata; odio por credo = regla neutral (art. 14 CN, Ley 23.592), sin multas privadas): KYC de vendedores, **listing papers** (documentación obligatoria por publicación), verificación de matrícula en categorías de salud, escrow en todos los pagos, contrato de adhesión por publicación, prohibición de pagos off-platform, strikes/baneos y moderación anti-claims falsos. Las publicaciones simbólicas (ej. "dominio de lujo en la cuarta dimensión", "casa de oro y marfil etérica") se admiten solo como metadato de creencia, sin promesas paranormales (ver §12.1 del concepto). **Trust del cliente con garantía patrimonial del vendedor por 1 año**: fondo de compensación que reembolsa de inmediato + retención en escrow + fianza/seguro + garantía real registrada (hipoteca/prenda sobre un bien declarado del vendedor, vigente 12 meses) que solo se ejecuta por vía judicial ante fraude comprobado (estafa, art. 172 CP); la plataforma nunca confisca bienes por sí misma. Cada cliente ve el trust profile público de cada vendedor (estado y monto de la garantía, fondo, reputación). Marco legal: habilitación municipal, **despensa** si se venden consumibles, contrato legal marco (Ley 25.326 de datos, Ley 24.240 de defensa del consumidor), y cripto solo vía PSAV registrados ante la CNV (Ley 27.739 / RG 1058/2025). La referencia empírica pública abarca a las principales potencias: **EE.UU.** (SRI 1972-1991, PEAR Princeton 1979-2007, Proyecto Stargate desclasificado 1995 cuyo informe AIR concluyó que el fenómeno no quedó demostrado, [cia.gov](https://www.cia.gov/readingroom/document/cia-rdp96-00791r000200180006-4)), **URSS/Rusia** (psicotrónica financiada por KGB/MOD, caso Kulagina), **China** (EFHB/qigong 1979-1989 con Qian Xuesen) y **Reino Unido** (SPR desde 1882, Koestler Parapsychology Unit en Edimburgo); la "magia" además se estudia científicamente como psicología de atención y desvío (misdirection), no como poder sobrenatural. Por eso el marketplace vende servicios y objetos como bienes de creencia, sin prometer efectos paranormales. Monetización: AdMob + **Amazon Ads (APS)**, sujeto a aprobación, y redes crypto nativas. **KYC con documento y minimización, SIN biometría** (ver `docs/kyc-documento-minimizacion.md`): el cliente deja **solo el DNI** (la imagen se procesa on-device y nunca se guarda; en el servidor queda solo un hash no reversible del número de documento) y el vendedor hace **KYC completo** (identidad, CUIT, matrícula, garantía registrada 1 año). Requiere dictamen legal antes de lanzar.

### 15. Receptáculo Santo (SANT) respaldado en metales finos (coming soon)

**`contracts/SantoReceptacle.sol`** (borrador pionero) + **`docs/santo-metales-finos-concept.md`**: un token respaldado 1:1 por **oro/plata físicos** en custodia asignada dentro de un fideicomiso *bankruptcy-remote*. Reglas del contrato: emisión solo contra depósito verificado (`mintBacked` con `attestationHash` del informe de auditoría), **redención a la par** por metal físico (`requestRedemption`), **prueba de reservas on-chain** (`publishReservesAttestation`, con invariante anti-reserva-fraccionaria), `pause` como circuit breaker. El nombre "Santo" es simbología religiosa/branding: **no implica respaldo sobrenatural ni retorno garantizado**. Legalidad: registro **PSAV ante la CNV** (Ley 27.739 / RG 1058/2025) + UIF en Argentina, ART/EMT bajo **MiCA** en la UE, dictamen legal obligatorio. Sobre la pregunta de por qué los países invirtieron en investigación psíquica: el registro desclasificado muestra que Stargate costó unos **USD 20 millones en 20 años** (no cientos de miles de millones) movido por el miedo asimétrico de la Guerra Fría, y su revisión científica (AIR 1995) no demostró el fenómeno; por eso el respaldo de este activo es metal verificable, no afirmaciones paranormales. En la landing hay además la **lista de terrenos etéricos espirituales** (plano dimensional declarado como creencia del vendedor, escrow + garantía patrimonial 1 año) y la sección de "seguridad y satisfacción": no podemos garantizar resultados (sería publicidad engañosa), sí garantizamos **procesos**: escrow, fondo de compensación, garantía registrada del vendedor por 1 año, redención a la par, devoluciones y disputa con árbitro. Hay **dos capas bien separadas**: la simbólica (tangibilizar en el "plano metadimensional" = metadato de creencia, no ejecutable ante un juez) y la legal (metal físico en fideicomiso *bankruptcy-remote*, que ante quiebra del emisor no entra en la masa concursal; "soberanía" = contratos firmados + PSAV + trust, no teorías sovereign-citizen). **Solo gente seria compra y vende**: vendedores con KYC completo + garantía 1 año; compradores con email verificado (código 9 dígitos), 2FA para montos grandes y **solo el DNI como dato de identidad, sin biometría** (minimización: nada más de datos del cliente, ver `docs/kyc-documento-minimizacion.md`); habrá un **lugar privado del santuario** (acceso solo con invitación, sin magia negra/dañina). Todos los contratos smart y legales auditados se publican en el repo con hash asentado on-chain (`publishAuditAttestation` en `SantoReceptacle.sol`), verificables en línea. Los testimonios de videntes en informes desclasificados (CIA/KGB/China) se citan como anécdotas históricas, no como prueba (ver FAQ en la §14.1 de `docs/santuario-concept.md`). Checklist de auditoría estilo RWA del contrato SANT: **`docs/legal/audit-checklist-santo-receptacle.md`** (invariante anti-reserva-fraccionaria, emisión solo con attestation, redención a la par, access control, pausa, pruebas, auditoría externa con hash on-chain, PSAV/CNV y MiCA).

### 16. Rendimiento multi-core + JIT afinado (CPU pura y APU)

La app aprovecha **todos los núcleos e hilos lógicos del CPU**, con perfil de hardware para **CPU pura** vs **APU** (la iGPU comparte RAM y threads con la CPU, así que en modo APU se reservan hilos para la GPU/driver y baja el DOP efectivo):

- **Perfil de hardware**: `HardwareProfile` = `Auto | CpuOnly | Apu` (o variable de entorno `DEFARB_HW_PROFILE=apu|cpu`, que pisa a settings). En `Apu`, `ApuReservedThreads` (default 2) hilos se reservan para la iGPU y el DOP/ThreadPool se calculan sobre los hilos restantes (`EffectiveWorkerCores`). Comando: `trader perf set apu 2` (o `cpu` / `auto`). No hay API cross-platform para detectar APU, por eso el default seguro es CPU pura. Ver `docs/perfiles-hardware-apu-cpu.md`.


- **Paralelismo real**: el motor evalúa las estrategias puras (arbitraje, grid, noticias) con `Parallel.ForEachAsync` usando `MaxDegreeOfParallelism = Environment.ProcessorCount` (todos los hilos lógicos; configurable con `UseAllCores=false` o `MaxDegreeOfParallelism=N`). El escaneo de **pares extra** (`MonitoredPairs = "poolA|poolB;poolC|poolD"`) y la **descarga de feeds RSS** también corren en paralelo sobre los mismos cores.
- **JIT/GC**: `ServerGarbageCollection` + `ConcurrentGarbageCollection` + `TieredCompilation` + `TieredPGO` en los `.csproj` (Server GC = un heap por núcleo); en runtime, `PerformanceService.ApplyRuntimeTuning()` sube el mínimo del `ThreadPool` (2 workers por núcleo), pone el GC en `SustainedLowLatency` mientras corre el motor y hace **JIT warm-up** (`RuntimeHelpers.PrepareMethod`) de los hot paths. El CLI `trader` además publica con `PublishReadyToRun`.
- **Honestidad por plataforma**: en **Android** el JIT corre sobre ART con AOT; en **iOS** Apple directamente no permite JIT (solo AOT), así que ahí el tuning de hilos/GC es lo que aplica. Comando `trader perf` muestra núcleos, hilos, DOP, GC y memoria.

### 17. Apple Ads en iOS (SKAdNetwork + AdServices)

En el head de iOS (`src/DefiArbApp.iOS/AppleAdsService.cs`) se registra **SKAdNetwork** (`RegisterAppForAdNetworkAttribution`, `UpdateConversionValue` 0..63 sin datos de usuario) y se obtiene el **token de atribución de AdServices** (`AAAttribution`, iOS 14.3+); `Info.plist` declara `SKAdNetworkItems` y `NSUserTrackingUsageDescription` (ATT). Honestidad: Apple no admite banners de terceros fuera de AdMob, así que en iOS el banner queda en `NullAdsService` y el canal soportado es la atribución/conversión SKAdNetwork. El acceso a los bindings de Apple se hace por reflection para no romper el build si Apple mueve los símbolos. El tracking requiere opt-in explícito (ver §18).

### 18. Partners y programa de referidos

`PartnerService` (Core) mantiene el registro de **partners** (DEX como PancakeSwap/Aave, feeds de precios, la red de ads propia **Piperer Net Master** con 20% a tesorería) y el **programa de referidos**: cada usuario tiene un `MyReferralCode` (hash local, sin datos personales) y `ReferralLink(partner)` arma el link con `?ref=`. Las comisiones se anotan en un **ledger local** (`partners.json`, solo hashes de usuarios referidos, nunca emails) y quedan como pendientes en REYNA hasta el settlement on-chain (coming soon). Comandos: `trader partners`, `trader partners mylink <partner>`.

### 19. Membresía VIP + modo cero riesgo + privacidad local-first

- **Modo cero riesgo (ZeroRiskMode, default ON)**: solo señales en **paper**, el live queda bloqueado aunque exista `AutoExecute`; para quien quiere operar/simular **sin arriesgar un duro**. Desactivarlo es responsabilidad del usuario y aun así live exige `AutoExecute` + contrato desplegado + términos aceptados (`MembershipService.CanRunLive`).
- **VIP / Elite** (`MembershipService` + `VipPlan`): tiers Free/Pro/Premium/Prime/Deluxe/VIP/**Elite** con beneficios del servicio (sin anuncios desde Pro, más pares monitoreados, cashback extra de ads hasta +30% en Elite, alertas, soporte prioritario, noticias VIP, foro de riesgos prioritario, insignia 👑 Elite dorada en la app con tema deluxe). **Ningún plan promete ganancias.** Comando: `trader vip`.
- **Privacidad** (`PrivacyService`, default ON): local-first, sin telemetría salvo `TelemetryOptIn`, tracking (ATT/IDFA) denegado salvo opt-in, datos en tu dispositivo (RAM + archivos locales; claves solo cifradas AES-256-GCM + vault ML-KEM-768). Comandos: `trader privacy status|export|delete`.

### 20. Publicidad con ciclo de vida correcto y política NO invasiva (sin dark patterns)

`AdsController` (`src/DefiArbApp.Core/Services/AdsController.cs`) es la única puerta de los ads y garantiza que **se abran y cierren bien**:

- **Banner**: solo en vistas de contenido; al entrar a Login/Legales/Términos/acciones sensibles se cierra solo (`OnViewChanged`). El botón **"Cerrar anuncio (esta sesión)"** lo oculta por el resto de la sesión (`DismissBannerForSession`): no vuelve a aparecer hasta reabrir la app.
- **Intersticial**: con **cooldown** (`InterstitialCooldownMinutes`, default 30 min) vía `MaybeShowInterstitial`, y **nunca en el primer arranque** ni durante el onboarding. Si se omite por cooldown, la UI lo dice en lugar de insistir.
- **Rewarded**: siempre **opt-in** (el usuario toca el botón), etiquetado como anuncio; nunca se muestra solo.
- **VIP ads**: los tiers != Free no ven ads forzados; pueden optar por un rewarded voluntario que acredita **cashback** local (`ShowRewardedOptIn` → `CashbackService.Accrue` + parte a tesorería REYNA en ledger).
- **Nada de programar mal para retención**: no hay ads que bloqueen la salida, no hay intersticiales en bucle, no hay contadores regresivos falsos. `AdsNonInvasive=true` por defecto; `trader ads status` muestra el estado. Los proyectos patrocinados se muestran aparte, siempre etiquetados como "contenido de terceros pagado", con verificación on-chain del contrato cuando aplica.

### 21. Comunidad: suscripciones, noticias VIP y foro de riesgos

- **Suscripción a la red social de la comunidad** (`CommunityService`): canales del proyecto (foro in-app, Discord, Telegram, X) + **newsletter por email** con código de verificación de 9 dígitos (el email solo queda en tu dispositivo). Queda en `community.json`; suscribirse abre la red externa con el navegador del sistema. Comandos: `trader community list|sub|unsub`.
- **Noticias VIP** (`NewsAnalystService.ReviewDigestAsync`): los tiers != Free suman los feeds extra de `NewsFeedsVip` y reciben un **digest** de hasta 10 noticias ordenadas por |sentimiento| x confianza (Free ve 1). Sigue siendo lexicón EN/ES simple, **no IA**: `trader news [--vip] [n]`.
- **Foro de riesgos estilo reddit** (`RiskBoardService`): la comunidad publica **posibles riesgos** (Scam, ContractRisk, ExchangeRisk, Legal, MarketRisk, Other) con votos +1/-1 (un voto por instalación), evidencia obligatoria para estafas, autor seudónimo (hash del install-id) y persistencia en `riskboard.json`. **9 reportes ocultan la publicación localmente**; el fraude grave se deriva a **denuncia penal** (nunca multas privadas), con regla anti-odio neutral. Exportable a JSON/RSS y sincronizable desde `RiskBoardRemoteUrl` (opt-in). Comandos: `trader risk list|add|vote|report|export|sync`.

### 22. Sostenibilidad y autonomía: sin fees a privados + roles de la red on-chain

- **Modo sostenibilidad** (`SustainabilityMode=true` por defecto, igual que `sustainabilityMode` en `contracts/SmartMaster.sol`): con el modo ON, `withdraw`/`withdrawBNB` del contrato **revierten**, así que los fees y reservas solo salen hacia tesorería (`feeCollector`), cashback (`cashbackPool`) y reserva/quema; el gas se fondea con **BNB propio** (`fundGas`), no con plata externa. **0% de fees a bolsillos privados**: la ganancia neta se reparte 50% re-inversión en tesorería, 20% cashback a usuarios verificados, 30% reserva/buyback-burn de REYNA, y la comisión del protocolo se cobra en REYNA desde la tesorería. La fee del flash loan (tier del pool en PancakeSwap V3 o 0.05% en Aave V3) se la pago al **prestamista** (LPs/protocolo), nunca la cobramos nosotros.
- **Roles on-chain** en `SmartMaster.sol` (access control propio, con `grantRole`/`revokeRole` solo admin): `ADMIN_ROLE` (administrador, ideal multisig), `EXECUTOR_ROLE` (ejecutivista: el bot que llama `startArb*` y `publishSignalAttestation`), `ADVERTISER_ROLE` (publicista = vos: fondea la tesorería con ingresos de ads vía `fundTreasuryREYNA`/`fundGas`), `LENDER_ROLE` (prestamistas registrados con `registerLender`: Aave V3 Pool, pools V3), `SELLER_ROLE` (vendedores P2P/Santuario, ver `P2PEscrow.sol`). En la app, `NetworkRolesService` (`trader roles`) registra los mismos roles con direcciones y la lista de **redes que faltan agregar on-chain** (Aave V3 en otras chains, Venus, Biswap/Thena, Uniswap V3, Curve/Ellipsis, P2PEscrow/Santuario desplegados).

### 23. Cashback para apps que se publicitan (anunciantes)

- Las apps/proyectos que pagan un fee por aparecer en la sección de patrocinados **reciben cashback**: `AdvertiserCashbackBps` (default 1000 = **10%** del fee) se acredita en el ledger local `advertiser-cashback.json` cada vez que se registra el pago (`SponsoredService.RecordFeePayment`), con settlement en REYNA desde la tesorería (on-chain coming soon), igual que el cashback de usuarios.
- Comandos: `trader sponsors` (lista patrocinados, fees y cashback acumulado por anunciante) y `trader sponsors pay <id> <usd>` (registra el pago de un fee y acredita el cashback). Los patrocinados solo se muestran verificados on-chain y con badge "Patrocinado".

### 24. Multi-DEX y multi-red: tokens y contratos en todos los exchangers DeFi

- **Tokens DEX-ready**: `ReynaToken.sol` (REYNA) y `SantoReceptacle.sol` (SANT) son BEP-20/ERC-20 planos (sin blacklist, sin impuesto, sin hooks): se listan como par en **cualquier DEX** (PancakeSwap, Uniswap, SushiSwap, QuickSwap, Biswap, ApeSwap, Aerodrome...) sin modificar el contrato.
- **`contracts/dex/DexRegistry.sol`**: registro on-chain de todos los DEX de una chain (router/factory/quoter/fee/tipo/activo, roles ADMIN+REGISTRAR, `registerMany` para seed en lote desde `config/dexs.example.json`).
- **`contracts/networks/ChainRegistry.sol`**: hub multi-chain desplegado una vez: registra cada red EVM (BSC 56/97, Ethereum 1, Polygon 137, Arbitrum 42161, Base 8453) con wrapped native, contratos desplegados (SmartMaster/DexRegistry/REYNA/SANT), lenders de flash loans y `attestSignal` cross-chain del track record.
- **Arbitraje multi-DEX en `SmartMaster.sol`**: `setDexRegistry(...)` + `startArbMultiDexPancakeV3` / `startArbMultiDexAaveV3` ejecutan la pata A en un DEX y la pata B en otro (routers resueltos on-chain con `getV2Router`), todo atómico, sin capital propio, con comisión en REYNA, reparto 50/20/30 y modo sostenibilidad ON (sin retiros a privados). Evento `ArbExecutedMultiDex`.
- **Catálogos**: `config/dexs.example.json` (DEX + lenders por chain, direcciones oficiales verificadas) y `config/networks.example.json` (redes EVM). Comandos CLI: `trader dexs [chainId]` y `trader networks`. Settings: `DexRegistryAddress`, `ChainRegistryAddress`, `DexCatalogPath`, `NetworkCatalogPath`. Detalle: `docs/multi-dex-multi-chain.md`.

## Lanzar con un solo comando

- **Linux/macOS**: `./scripts/run.sh` (lanza la app Desktop) · `./scripts/run.sh trader` (CLI master) · `./scripts/run.sh test` (tests) · `./scripts/run.sh build` (solo compila).
- **Windows (PowerShell)**: `.\scripts\run.ps1` · `.\scripts\run.ps1 trader` · `.\scripts\run.ps1 test` · `.\scripts\run.ps1 build`.

Requiere .NET 10 SDK instalado. Recordá tener `settings.json` (copiado de `settings.example.json`) con `ChainId: 97` (BSC testnet) y `AutoExecute: false` antes de operar.

## Abrir en VS Code

1. Abrí la carpeta raíz del proyecto en VS Code: **File → Open Folder → `defi-arb-app`**.
2. VS Code va a sugerir las extensiones recomendadas (`.vscode/extensions.json`): **C# Dev Kit** y **C#** de Microsoft. Instalalas.
3. La solución por defecto ya quedó seteada: **`DeFiArbApp.sln`** (`.vscode/settings.json` → `dotnet.defaultSolution`).
4. Atajos listos:
   - **F5** corre la app Desktop (Avalonia) o el Trader CLI según la configuración elegida en `.vscode/launch.json`.
   - **Ctrl+Shift+B** compila toda la solución (tarea `build`).
   - **Terminal → Run Task → test** corre los tests de `src/DefiArbApp.Tests`.
   - **Terminal → Run Task → run-trader** abre el CLI master (`trader help`).
   - **Terminal → Run Task → watch-desktop** hace hot reload del Desktop.
5. Requisitos: **.NET 10 SDK** instalado (`dotnet --version` debe mostrar 10.x). En Linux/macOS, `dotnet run --project src/DefiArbApp.Desktop` levanta la ventana Avalonia; Android/iOS requieren los workloads `android`/`ios` (`dotnet workload install android ios`) y para iOS se compila desde macOS.
6. Antes de tocar contratos: arrancá siempre en **BSC testnet 97** con `AutoExecute = false`.

## Configuración

Todo se guarda en `settings.json` (carpeta de datos locales), salvo la clave privada que va cifrada aparte:

- Red: RPC, Chain ID (97 = BSC testnet, 56 = mainnet).
- Contrato y pares: dirección de `FlashArbitrage`, pool V3, pairs V2 A/B, tokens A/B.
- Ejecución: ganancia mínima, gas máximo, intervalo, `AutoExecute`.
- Comunidad: URLs del repo y redes.
- Incentivos: `AdsEnabled`, `AdMobAppId`, `AdMobBannerId`, `AdMobRewardedId`, `SponsoredContactUrl`, `VipPaymentUrl`, `CommunityUrl`, `VipTier`.
- Reyna/P2P/captcha: `ReynaTokenAddress`, `P2PEscrowAddress`, `MonitoredStables`, `CaptchaRequiredForSensitiveActions`, `CaptchaAdEnabled`, `AdRevenueToTokenBps`.
- Cuenta/landing/cashback: `LandingUrl` (vacía = usar `/landing` del repo), `CashbackBps` (20% por defecto), `AcceptedTermsVersion`.
- Email SMTP (producción, códigos de verificación): `SmtpHost` (vacío = modo dev, el código se muestra en pantalla), `SmtpPort` (587), `SmtpUser`, `SmtpFrom`, `SmtpUseSsl`; la contraseña SMTP se guarda cifrada con la maestra (clave `smtp-password` en CryptoStorage), nunca en `settings.json`. Al desbloquear con la maestra se enchufa solo (`AppServices.ConfigureEmailSender`).
- Rendimiento: `UseAllCores` (true = todos los hilos lógicos), `MaxDegreeOfParallelism` (0 = auto), `LowLatencyGc`, `MonitoredPairs` (pares extra `poolA|poolB;...` para escaneo paralelo), `HardwareProfile` (`Auto|CpuOnly|Apu`, también por env `DEFARB_HW_PROFILE`), `ApuReservedThreads` (hilos reservados a la iGPU en modo APU).
- iOS: `AppleAdsEnabled` (SKAdNetwork + AdServices).
- Cero riesgo y privacidad: `ZeroRiskMode` (true = solo paper), `PrivacyMode` (true = local-first), `TelemetryOptIn` (false por defecto).
- Sostenibilidad y anunciantes: `SustainabilityMode` (true = sin retiros a privados on-chain), `AdvertiserCashbackBps` (10% del fee vuelve al anunciante como cashback en REYNA).
- Multi-DEX / multi-red: `DexRegistryAddress`, `ChainRegistryAddress` (contratos on-chain), `DexCatalogPath` (`config/dexs.example.json`), `NetworkCatalogPath` (`config/networks.example.json`).
- Partners: `PartnerReferralCode` (vacío = se genera uno local).
- Ads no invasivos: `InterstitialCooldownMinutes` (30), `AdsNonInvasive` (true).
- Noticias VIP y comunidad: `NewsFeedsVip`, `CommunityFeedUrl`, `RiskBoardRemoteUrl` (sync opt-in del foro de riesgos).

## Estructura de archivos

```
contracts/{FlashArbitrage.sol, SmartMaster.sol, ReynaToken.sol, P2PEscrow.sol, SantoReceptacle.sol}
contracts/dex/DexRegistry.sol
contracts/networks/ChainRegistry.sol
config/{dexs.example.json, networks.example.json}
docs/legal/{terms-of-service, risk-disclosure, privacy-policy, audit-checklist-uniswap-pancakeswap, audit-checklist-santo-receptacle, smart-contracts-suite, estandarte-propiedad-meta-dominio-dimensional}.md
docs/reynas-concept.md
docs/smart-master-network.md
docs/multi-dex-multi-chain.md
docs/piperer-net-master-mindmap.md
docs/mathematic-mastery-wiki.md
docs/santuario-concept.md
docs/santo-metales-finos-concept.md
landing/index.html
src/DefiArbApp.Core/{App.axaml, ViewLocator, Models/, Services/, ViewModels/, Views/}
src/DefiArbApp.Desktop/{Program.cs, DefiArbApp.Desktop.csproj, app.manifest}
src/DefiArbApp.Android/{MainActivity.cs, DefiArbAppApplication.cs, AdMobAdsService.cs, Properties/AndroidManifest.xml, DefiArbApp.Android.csproj}
src/DefiArbApp.iOS/{AppDelegate.cs, AppleAdsService.cs, Info.plist, DefiArbApp.iOS.csproj}
src/DefiArbApp.Tests/{DefiArbApp.Tests.csproj, TotpServiceTests.cs, AccountServiceTests.cs, CashbackServiceTests.cs}
```

Servicios nuevos en Core: `PerformanceService` (CPU/JIT multi-core), `PartnerService` (partners + referidos), `MembershipService` (VIP + cero riesgo), `PrivacyService` (local-first), `AppleAdsService` (iOS). Comandos del CLI: `trader perf | partners | vip | privacy`.

## Seguridad

- **Login obligatorio**: la app arranca bloqueada (`LoginView`). En el primer uso crea la **contraseña maestra** (mínimo 8 caracteres); después exige desbloquear con ella. El botón **Bloquear (login)** del menú vuelve a la pantalla de bloqueo y limpia los secretos de memoria.
- La contraseña maestra nunca se guarda: se usa para derivar la clave AES (PBKDF2, 210.000 iteraciones) que cifra la clave privada (AES-256-GCM) y un "verificador"; contraseña incorrecta = el descifrado falla y no se desbloquea.
- La clave privada nunca se guarda en texto plano: solo vive en memoria mientras la sesión está desbloqueada.
- Empezá siempre en **BSC testnet** (chainId 97) con `AutoExecute = false`.
- Verificá los contratos desplegados en el explorador de bloques antes de enviar fondos reales.
- El escrow P2P mueve solo tokens ya depositados en el contrato; el fiat siempre queda fuera de la app.
- **Soberanía de la dignidad y la economía** (ver `docs/soberania-dignidad-economia.md`): la propiedad es inviolable (art. 17 CN, confiscación abolida del Código Penal, solo el Congreso impone impuestos), tener dólares no es delito, y el diseño (no custodial, fideicomiso bankruptcy-remote, ejecución solo judicial, KYC mínimo de huella, PSAV registrado) existe para que nadie pueda tocar tus fondos ni tus datos sin sentencia fundada en ley.
