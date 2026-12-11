namespace ShellFarming.Core.Ads;

public class AdRevenueService
{
    /// El banner siempre se autocierra a los 5s o con la X. Nunca popups.
    public const int BannerAutoCloseSeconds = 5;

    public decimal GrantIfAllowed(AdNetwork network, string quality)
    {
        try
        {
            if (!network.AllowsAds) return 0m;
            return quality.Trim().ToLowerInvariant() switch
            {
                "low" => network.Low,
                "medium" => network.Medium,
                "high" => network.High,
                _ => 0m
            };
        }
        catch { return 0m; }
    }
}
