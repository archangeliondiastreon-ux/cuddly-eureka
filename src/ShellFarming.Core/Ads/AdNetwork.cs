namespace ShellFarming.Core.Ads;

/// Red de ads: solo se otorgan anuncios si la red lo permite.
/// Montos por impression (USD) segun calidad Low/Medium/High.
public record AdNetwork(string Name, decimal Low, decimal Medium, decimal High, bool AllowsAds)
{
    public static readonly AdNetwork TikTokAds = new("TikTok Ads", 0.020m, 0.020m, 0.030m, true);
    public static readonly AdNetwork MetaAds   = new("Meta Ads",   0.025m, 0.025m, 0.035m, true);
}
