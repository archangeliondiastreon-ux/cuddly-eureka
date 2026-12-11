namespace ShellFarming.Core.Token;

/// SHELL: supply fijo 1,000,000 (ERC20). Referencia 0.50 USD.
/// Se compra solo con ganancias propias. VIP: Bronze>=100, Silver>=500, Gold>=2000, VIP>=10000.
/// Los deals VIP requieren Silver+ y los paga la tesoreria.
public class ShellTokenService
{
    public const long TotalSupply = 1_000_000;
    public const decimal RefUsd = 0.50m;

    public string VipTier(decimal shell) => shell switch
    {
        >= 10000m => "VIP",
        >= 2000m => "Gold",
        >= 500m => "Silver",
        >= 100m => "Bronze",
        _ => "-"
    };

    public bool CanBuyWithOwnEarnings(decimal userEarningsUsd, decimal costUsd) =>
        userEarningsUsd >= costUsd && costUsd > 0m;

    public bool VipDealAllowed(decimal shell) => shell >= 500m; // Silver+ ; lo paga la tesoreria
}
