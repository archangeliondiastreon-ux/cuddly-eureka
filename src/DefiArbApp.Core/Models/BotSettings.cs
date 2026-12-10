namespace DefiArbApp.Core.Models;

/// <summary>
/// Configuracion persistente del bot. La clave privada NUNCA se guarda en texto plano:
/// se cifra con AES-GCM usando una contraseña maestra (ver CryptoStorageService).
/// </summary>
public class BotSettings
{
    // Red
    public string RpcUrl { get; set; } = "https://bsc-testnet-rpc.publicnode.com";
    public long ChainId { get; set; } = 97; // 97 = BSC testnet, 56 = BSC mainnet
    public string NetworkName { get; set; } = "BSC Testnet";

    // Contrato desplegado (FlashArbitrage.sol)
    public string ContractAddress { get; set; } = "";

    // Ejecucion
    public string PrivateKeyHex { get; set; } = ""; // solo en memoria; en disco va cifrado
    public decimal MinProfit { get; set; } = 0.0001m; // en token base (ej. BNB/WBNB)
    public decimal MaxGasPriceGwei { get; set; } = 10m;
    public int PollIntervalMs { get; set; } = 2000;

    // Pares monitoreados: pool V2 "caro" y pool V2 "barato" + pool V3 que presta
    public string FlashPoolV3 { get; set; } = ""; // pool V3 PancakeSwap del par
    public string PairA { get; set; } = "";       // pool V2 donde tokenA esta caro
    public string PairB { get; set; } = "";       // pool V2 donde tokenA esta barato
    public string TokenA { get; set; } = "0xae13d989daC2f0dEbFf460aC112a837C89BAa7cd"; // WBNB testnet (preconfigurado)
    public string TokenB { get; set; } = "";      // token intermedio (ej. USDT testnet)
    public int TokenADecimals { get; set; } = 18;
    public int TokenBDecimals { get; set; } = 18;

    // Seguridad
    public bool AutoExecute { get; set; } = false; // si es false, solo monitorea y alerta

    // Comunidad / publicidad del proyecto (pantalla Comunidad)
    public string RepoUrl { get; set; } = "https://github.com/archangeliondiastreon-ux/defi-arb-app";
    public string DiscordUrl { get; set; } = "";
    public string TelegramUrl { get; set; } = "";
    public string XUrl { get; set; } = "";
    public string WebsiteUrl { get; set; } = "";
    public string ProjectTagline { get; set; } = "Bot de arbitraje DeFi open source: flash loans + contrato atomico en BSC. Apoyanos con una estrella en GitHub.";

    // Incentivos / monetizacion (pantalla Incentivos)
    public bool AdsEnabled { get; set; } = true;       // mostrar anuncios a usuarios Free
    public string AdMobAppId { get; set; } = "";        // ca-app-pub-XXXX~YYYY (AdMob, Android)
    public string AdMobBannerId { get; set; } = "";     // ca-app-pub-XXXX/YYYY (unidad banner)
    public VipTier VipTier { get; set; } = VipTier.Free;
    public string SponsoredContactUrl { get; set; } = "mailto:ads@tu-dominio.com?subject=Publicidad%20en%20DeFi%20Arb%20App";
    public string VipPaymentUrl { get; set; } = "";     // URL de pago VIP (on-chain coming soon)
    public string CommunityUrl { get; set; } = "";      // donde avisar sobre exchangers "coming soon"

    // Reyna / P2P / multi-stable / captcha (roadmap coming soon, ver seccion TrackRecord)
    public string ReynaTokenAddress { get; set; } = "";   // contrato BEP-20 REYNA desplegado
    public string P2PEscrowAddress { get; set; } = "";    // contrato P2PEscrow desplegado
    public string MonitoredStables { get; set; } = "USDT,USDC,BUSD,DAI"; // arbitraje multi-stable
    public bool CaptchaRequiredForSensitiveActions { get; set; } = true; // captcha en retiros/autoexecute
    public bool CaptchaAdEnabled { get; set; } = false;   // alternativa: anuncio rewarded opt-in
    public int AdRevenueToTokenBps { get; set; } = 3000;  // % de ingresos de ads a tesoreria REYNA (3000 = 30%)
    public string AdMobRewardedId { get; set; } = "";     // Ad Unit ID rewarded (verificacion con anuncio)

    // DEX (Uniswap / PancakeSwap) y legal.
    // PRECONFIGURADO para BSC TESTNET (chainId 97): router/factory oficiales de PancakeSwap V2
    // en testnet. Para mainnet (chainId 56) usar router 0x10ED43C718714eb63d5aA57B78B54704E256024E
    // y factory 0xcA143Ce32Fe78f1f7019d7d551a6402fC5350c73 (ver https://developer.pancakeswap.finance/contracts/v2/addresses).
    public string DexName { get; set; } = "PancakeSwap";   // nombre del DEX configurado
    public string RouterAddress { get; set; } = "0xD99D1c33F9fC3444f8101754aBC46c52416550D8";  // PancakeSwap V2 router, BSC testnet
    public string FactoryAddress { get; set; } = "0x6725F303b657a9451d8BA641348b6761A6CC7a17"; // PancakeSwap V2 factory, BSC testnet
    public string WbnbAddress { get; set; } = "0xae13d989daC2f0dEbFf460aC112a837C89BAa7cd";   // WBNB en BSC testnet (mainnet: 0xbb4CdB9CBd36B01bD1cBaEBF2De08d9173bc095c)
    public int AcceptedTermsVersion { get; set; } = 0;     // 0 = no aceptados; 1 = términos y riesgos aceptados

    // Landing page y cashback
    public string LandingUrl { get; set; } = "";           // URL de la landing (vacía = usar la del repo: /landing)
    public int CashbackBps { get; set; } = 2000;            // % de ingresos de ads que se reparten como cashback a usuarios (2000 = 20%)

    // Email SMTP (produccion) para los codigos de verificacion de email.
    // Host/puerto/usuario/remitente van en settings.json; la contraseña SMTP se guarda
    // CIFRADA con la contraseña maestra (CryptoStorage, clave "smtp-password"), jamas en texto plano.
    // SmtpHost vacío = modo dev (NullEmailSender: el código se muestra en pantalla/log).
    public string SmtpHost { get; set; } = "";
    public int SmtpPort { get; set; } = 587;
    public string SmtpUser { get; set; } = "";
    public string SmtpFrom { get; set; } = "";             // remitente (From:); vacío = se usa SmtpUser
    public bool SmtpUseSsl { get; set; } = true;

    // Noticias (estrategia NewsReview del trader): feeds RSS/Atom separados por coma,
    // tokens a matchear en los titulares y umbrales de sentimiento.
    public string NewsFeeds { get; set; } = "https://cointelegraph.com/rss,https://www.coindesk.com/arc/outboundfeeds/rss/"; // RSS de noticias crypto
    public string NewsTokens { get; set; } = "";            // vacío = usa MonitoredStables
    public int NewsMaxAgeMinutes { get; set; } = 360;       // solo noticias recientes
    public double NewsBullThreshold { get; set; } = 0.34;   // sentimiento >= esto => senal alcista
    public double NewsBearThreshold { get; set; } = -0.34;  // sentimiento <= esto => senal bajista

    // Rendimiento: usar TODOS los nucleos e hilos logicos del CPU + JIT/GC afinados
    // (Server GC + Tiered PGO van en los .csproj; aca el comportamiento en runtime).
    public bool UseAllCores { get; set; } = true;            // DOP = ProcessorCount (todos los hilos logicos)
    public int MaxDegreeOfParallelism { get; set; } = 0;    // 0 = auto (todos); >0 = tope manual
    public bool LowLatencyGc { get; set; } = true;           // GC SustainedLowLatency mientras corre el motor
    // Pares extra para escaneo paralelo multi-core: "poolA|poolB;poolC|poolD" (direcciones de pools V2)
    public string MonitoredPairs { get; set; } = "";

    // iOS: Apple Ads (SKAdNetwork + AdServices). Requiere SKAdNetworkItems en Info.plist.
    public bool AppleAdsEnabled { get; set; } = true;

    // Modo CERO RIESGO (paper) y privacidad local-first
    public bool ZeroRiskMode { get; set; } = true;           // true = solo senales paper; live bloqueado
    public bool PrivacyMode { get; set; } = true;            // local-first: sin telemetria ni tracking
    public bool TelemetryOptIn { get; set; } = false;        // unico opt-in de envio de datos de uso

    // Partners / programa de referido
    public string PartnerReferralCode { get; set; } = "";    // vacio = se genera uno local (ver PartnerService)

    // Publicidad: ciclo de vida correcto + política NO invasiva (sin dark patterns de retención)
    public int InterstitialCooldownMinutes { get; set; } = 30; // cooldown entre intersticiales
    public bool AdsNonInvasive { get; set; } = true;            // true = sin ads en login/legales, sin intersticial en primer arranque, rewarded solo opt-in

    // Noticias VIP: feeds extra para tiers != Free (digest en NewsAnalystService)
    public string NewsFeedsVip { get; set; } = "";              // ej. "https://...rss,https://...xml" (coma separado)

    // Comunidad y foro de riesgos
    public string CommunityFeedUrl { get; set; } = "";         // feed RSS/JSON de la comunidad (avisos)
    public string RiskBoardRemoteUrl { get; set; } = "";       // JSON remoto del foro de riesgos (sync opt-in)

    // Sostenibilidad y autonomia: sin fees a privados (ver SmartMaster.sustainabilityMode)
    public bool SustainabilityMode { get; set; } = true;       // true = retiros a privados bloqueados; fees a tesorería/cashback/quema/gas BNB
    // Cashback para apps que se publicitan (anunciantes): bps sobre el fee que pagan (settlement en REYNA)
    public int AdvertiserCashbackBps { get; set; } = 1000;      // 10% del fee vuelve al anunciante como cashback

    // Multi-DEX / multi-red: registros on-chain + catalogos off-chain (todos los exchangers DeFi)
    public string DexRegistryAddress { get; set; } = "";       // DexRegistry desplegado en la chain actual (ver contracts/dex/DexRegistry.sol)
    public string ChainRegistryAddress { get; set; } = "";     // hub ChainRegistry desplegado una vez (ver contracts/networks/ChainRegistry.sol)
    public string DexCatalogPath { get; set; } = "config/dexs.example.json";       // catalogo de DEX por chain
    public string NetworkCatalogPath { get; set; } = "config/networks.example.json"; // catalogo de redes EVM

    // Perfil de hardware: CPU pura vs APU (la iGPU comparte hilos/RAM con la CPU y hay que reservar).
    // Tambien se puede fijar con la variable de entorno DEFARB_HW_PROFILE=apu|cpu (override de settings).
    public string HardwareProfile { get; set; } = "Auto";       // Auto | CpuOnly | Apu
    public int ApuReservedThreads { get; set; } = 2;            // hilos reservados para la iGPU/driver en modo APU
}
