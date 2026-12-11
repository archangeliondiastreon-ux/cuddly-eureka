using ShellFarming.Core.Ads;
using ShellFarming.Core.AITrading;
using ShellFarming.Core.Captcha;
using ShellFarming.Core.Challenges;
using ShellFarming.Core.Community;
using ShellFarming.Core.Dashboard;
using ShellFarming.Core.Dex;
using ShellFarming.Core.Gamification;
using ShellFarming.Core.Hold;
using ShellFarming.Core.Ledger;
using ShellFarming.Core.ListingHub;
using ShellFarming.Core.Meta;
using ShellFarming.Core.Mining;
using ShellFarming.Core.Motor;
using ShellFarming.Core.MultiUser;
using ShellFarming.Core.Referral;
using ShellFarming.Core.Token;
using ShellFarming.Core.Trading;
using ShellFarming.Core.Wallet;
using ShellFarming.Core.YieldFarming;

namespace ShellFarming.Core.Services;

/// <summary>
/// Orquestador "piloto y copiloto": cablea todos los servicios. Todo con try/catch.
/// Regla de oro: 100% de las ganancias al usuario; retiros privados SIN KYC;
/// envios internos SIN COSTO; holdear crypto en self-custody sin KYC.
/// </summary>
public class ShellFarmingService
{
    public LedgerService Ledger { get; }
    public WalletService Wallet { get; }      // usuarios (USD/USDT)
    public WalletService Treasury { get; }    // tesoreria
    public WithdrawalService Withdrawals { get; }
    public TransferService Transfers { get; } // envios internos sin costo
    public CryptoHoldService Holdings { get; } // holdear crypto
    public AdRevenueService Ads { get; }
    public AdCampaignService Campaigns { get; }
    public CommunityAgreementService Agreements { get; }
    public ComputeContributionService Compute { get; }
    public TradingBotService Bots { get; }
    public AITradingService Ai { get; }
    public ShellTokenService Token { get; }
    public YieldService Yield { get; }
    public ReferralService Referrals { get; }
    public CommunityService Community { get; }
    public CommunityChallengeService Challenges { get; }
    public DashboardService Dashboard { get; }
    public GamificationService Gamification { get; }
    public ListingHubService Hub { get; }
    public MultiUserService Users { get; }
    public CaptchaService Captcha { get; }
    public MetaValidationService Meta { get; }
    public ChartService Chart { get; }
    public PriceFeedService Prices { get; }
    public ArbitrageBarService ArbBar { get; }
    public EnterpriseAutomationService Automation { get; }

    public ShellFarmingService()
    {
        Ledger = new LedgerService();
        Wallet = new WalletService();
        Treasury = new WalletService();
        Withdrawals = new WithdrawalService(Ledger);
        Transfers = new TransferService(Ledger, Wallet);
        Holdings = new CryptoHoldService(Ledger);
        Agreements = new CommunityAgreementService();
        Ads = new AdRevenueService();
        Campaigns = new AdCampaignService(Agreements, Wallet);
        Compute = new ComputeContributionService();
        Bots = new TradingBotService();
        Ai = new AITradingService(new MistralAiService(), new OllamaAiService());
        Token = new ShellTokenService();
        Yield = new YieldService();
        Referrals = new ReferralService();
        Community = new CommunityService();
        Challenges = new CommunityChallengeService();
        Dashboard = new DashboardService();
        Gamification = new GamificationService();
        Hub = new ListingHubService();
        Users = new MultiUserService();
        Captcha = new CaptchaService();
        Meta = new MetaValidationService();
        Chart = new ChartService();
        Prices = new PriceFeedService();
        ArbBar = new ArbitrageBarService();
        Automation = new EnterpriseAutomationService();
        Ledger.Append("system", "genesis", 0m, "Shell Farming App - honestidad primero");
    }

    /// <summary>
    /// Retiro PRIVADO sin KYC: solo la direccion destino self-custody.
    /// min 5 USD; fee 2% (min 0.10 USD) a tesoreria; el resto 100% al usuario.
    /// </summary>
    public (bool ok, decimal fee, decimal net, decimal netUsd, string msg) WithdrawPrivately(
        string userId, decimal grossUsd, string method, string destinationAddress)
    {
        try
        {
            var w = Withdrawals.Withdraw(userId, grossUsd, method, destinationAddress);
            if (w.ok)
            {
                Wallet.Debit(userId, grossUsd);
                Treasury.Credit("treasury", w.fee);
            }
            return w;
        }
        catch (Exception ex) { return (false, 0m, 0m, 0m, "error: " + ex.Message); }
    }

    /// <summary>Envio entre usuarios de la app SIN COSTO (P2P interno, fee 0).</summary>
    public (bool ok, string msg) SendFree(string from, string to, string asset, decimal amount)
    {
        try { return Transfers.SendFree(from, to, asset, amount); }
        catch (Exception ex) { return (false, "error: " + ex.Message); }
    }

    /// <summary>Holdear crypto (BTC/ETH/USDT/SHELL) en self-custody, sin KYC.</summary>
    public (bool ok, string msg) Hold(string userId, string asset, decimal amount)
    {
        try { return Holdings.Hold(userId, asset, amount); }
        catch (Exception ex) { return (false, "error: " + ex.Message); }
    }
}
