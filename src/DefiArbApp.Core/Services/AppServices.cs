using System;
using System.IO;
using System.Text.Json;
using DefiArbApp.Core.Models;

namespace DefiArbApp.Core.Services;

/// <summary>Contenedor simple de servicios compartidos + persistencia de settings.</summary>
public static class AppServices
{
    public static IBlockchainService Blockchain { get; private set; } = null!;
    public static IArbitrageScanner Scanner { get; private set; } = null!;
    public static ICryptoStorage Crypto { get; private set; } = null!;
    public static IAuthService Auth { get; private set; } = null!;
    public static ITradingEngine Engine { get; private set; } = null!;
    public static INewsAnalystService News { get; private set; } = null!;
    public static IMasterServiceHost Master { get; private set; } = null!;
    public static IQuantumSafeCrypto Pqc { get; private set; } = null!;
    public static IContractVault Vault { get; private set; } = null!;
    public static IEmailSender EmailSender { get; set; } = new NullEmailSender();
    public static IAccountService Account { get; private set; } = null!;
    public static ICashbackService Cashback { get; private set; } = null!;
    public static ISponsoredService Sponsored { get; private set; } = null!;
    public static ITrackRecordService TrackRecord { get; private set; } = null!;
    public static IPerformanceService Performance { get; private set; } = null!;
    public static IAppleAdsService AppleAds { get; set; } = new NullAppleAdsService();
    public static IPartnerService Partners { get; private set; } = null!;
    public static IMembershipService Membership { get; private set; } = null!;
    public static IPrivacyService Privacy { get; private set; } = null!;
    public static IAdsController Ads { get; private set; } = null!;
    public static ICommunityService Community { get; private set; } = null!;
    public static IRiskBoardService RiskBoard { get; private set; } = null!;
    public static INetworkRolesService Roles { get; private set; } = null!;
    /// <summary>Ads: NullAdsService por defecto; el head Android registra AdMobAdsService.</summary>
    public static IAdsService AdsService { get; set; } = new NullAdsService();
    public static BotSettings Settings { get; set; } = new();

    /// <summary>Lo registra cada head (Desktop/Android/iOS) para abrir URLs en el navegador del sistema.</summary>
    public static Func<string, bool>? LinkOpener { get; set; }

    private static string SettingsPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "DefiArbApp", "settings.json");

    public static void Initialize()
    {
        Blockchain = new BlockchainService();
        Scanner = new ArbitrageScanner(Blockchain);
        Crypto = new CryptoStorageService();
        Auth = new AuthService();
        Sponsored = new SponsoredService();
        TrackRecord = new TrackRecordService();
        Pqc = new QuantumSafeCryptoService();
        Vault = new ContractVaultService(Pqc);
        Engine = new TradingEngineService();
        News = new NewsAnalystService();
        Master = new MasterServiceHost();
        Account = new AccountService(EmailSender);
        Cashback = new CashbackService();
        Performance = new PerformanceService();
        Partners = new PartnerService();
        Membership = new MembershipService();
        Privacy = new PrivacyService();
        Ads = new AdsController();
        Community = new CommunityService();
        RiskBoard = new RiskBoardService();
        Roles = new NetworkRolesService();
        LoadSettings();
    }

    /// <summary>
    /// Configura el envio de email: si hay SmtpHost cargado, usa SMTP real con la
    /// contraseña descifrada con la contraseña maestra (guardada cifrada en disco);
    /// si no, NullEmailSender (modo dev: el código se muestra en pantalla/log).
    /// Se llama tras Unlock/SetupMasterPassword, cuando la maestra ya está disponible.
    /// </summary>
    public static void ConfigureEmailSender(string masterPassword)
    {
        var s = Settings;
        if (string.IsNullOrWhiteSpace(s.SmtpHost))
        {
            EmailSender = new NullEmailSender();
            return;
        }
        var pass = "";
        try { pass = Crypto.LoadSecret("smtp-password", masterPassword) ?? ""; }
        catch { /* sin contraseña guardada o maestra incorrecta: se pedirá de nuevo */ }
        EmailSender = new SmtpEmailSender(
            s.SmtpHost, s.SmtpPort, s.SmtpUser, pass,
            string.IsNullOrWhiteSpace(s.SmtpFrom) ? s.SmtpUser : s.SmtpFrom,
            s.SmtpUseSsl);
    }

    public static void LoadSettings()
    {
        try
        {
            if (File.Exists(SettingsPath))
            {
                Settings = JsonSerializer.Deserialize<BotSettings>(File.ReadAllText(SettingsPath)) ?? new();
            }
        }
        catch { Settings = new BotSettings(); }
    }

    public static void SaveSettings()
    {
        var dir = Path.GetDirectoryName(SettingsPath)!;
        Directory.CreateDirectory(dir);
        // La clave privada jamas se escribe en settings.json
        var toSave = new BotSettings
        {
            RpcUrl = Settings.RpcUrl,
            ChainId = Settings.ChainId,
            NetworkName = Settings.NetworkName,
            ContractAddress = Settings.ContractAddress,
            MinProfit = Settings.MinProfit,
            MaxGasPriceGwei = Settings.MaxGasPriceGwei,
            PollIntervalMs = Settings.PollIntervalMs,
            FlashPoolV3 = Settings.FlashPoolV3,
            PairA = Settings.PairA,
            PairB = Settings.PairB,
            TokenA = Settings.TokenA,
            TokenB = Settings.TokenB,
            TokenADecimals = Settings.TokenADecimals,
            TokenBDecimals = Settings.TokenBDecimals,
            AutoExecute = Settings.AutoExecute,
            RepoUrl = Settings.RepoUrl,
            DiscordUrl = Settings.DiscordUrl,
            TelegramUrl = Settings.TelegramUrl,
            XUrl = Settings.XUrl,
            WebsiteUrl = Settings.WebsiteUrl,
            ProjectTagline = Settings.ProjectTagline,
            AdsEnabled = Settings.AdsEnabled,
            AdMobAppId = Settings.AdMobAppId,
            AdMobBannerId = Settings.AdMobBannerId,
            VipTier = Settings.VipTier,
            SponsoredContactUrl = Settings.SponsoredContactUrl,
            VipPaymentUrl = Settings.VipPaymentUrl,
            CommunityUrl = Settings.CommunityUrl,
            ReynaTokenAddress = Settings.ReynaTokenAddress,
            P2PEscrowAddress = Settings.P2PEscrowAddress,
            MonitoredStables = Settings.MonitoredStables,
            CaptchaRequiredForSensitiveActions = Settings.CaptchaRequiredForSensitiveActions,
            CaptchaAdEnabled = Settings.CaptchaAdEnabled,
            AdRevenueToTokenBps = Settings.AdRevenueToTokenBps,
            AdMobRewardedId = Settings.AdMobRewardedId,
            DexName = Settings.DexName,
            RouterAddress = Settings.RouterAddress,
            FactoryAddress = Settings.FactoryAddress,
            AcceptedTermsVersion = Settings.AcceptedTermsVersion,
            LandingUrl = Settings.LandingUrl,
            CashbackBps = Settings.CashbackBps,
            SmtpHost = Settings.SmtpHost,
            SmtpPort = Settings.SmtpPort,
            SmtpUser = Settings.SmtpUser,
            SmtpFrom = Settings.SmtpFrom,
            SmtpUseSsl = Settings.SmtpUseSsl,
            UseAllCores = Settings.UseAllCores,
            MaxDegreeOfParallelism = Settings.MaxDegreeOfParallelism,
            LowLatencyGc = Settings.LowLatencyGc,
            MonitoredPairs = Settings.MonitoredPairs,
            AppleAdsEnabled = Settings.AppleAdsEnabled,
            ZeroRiskMode = Settings.ZeroRiskMode,
            PrivacyMode = Settings.PrivacyMode,
            TelemetryOptIn = Settings.TelemetryOptIn,
            PartnerReferralCode = Settings.PartnerReferralCode,
            InterstitialCooldownMinutes = Settings.InterstitialCooldownMinutes,
            AdsNonInvasive = Settings.AdsNonInvasive,
            NewsFeedsVip = Settings.NewsFeedsVip,
            CommunityFeedUrl = Settings.CommunityFeedUrl,
            RiskBoardRemoteUrl = Settings.RiskBoardRemoteUrl,
            SustainabilityMode = Settings.SustainabilityMode,
            AdvertiserCashbackBps = Settings.AdvertiserCashbackBps,
            DexRegistryAddress = Settings.DexRegistryAddress,
            ChainRegistryAddress = Settings.ChainRegistryAddress,
            DexCatalogPath = Settings.DexCatalogPath,
            NetworkCatalogPath = Settings.NetworkCatalogPath,
            HardwareProfile = Settings.HardwareProfile,
            ApuReservedThreads = Settings.ApuReservedThreads
            // La contraseña SMTP jamas se escribe en settings.json (va cifrada en CryptoStorage)
        };
        File.WriteAllText(SettingsPath, JsonSerializer.Serialize(toSave, new JsonSerializerOptions { WriteIndented = true }));
    }
}
