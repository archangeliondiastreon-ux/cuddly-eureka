namespace ShellFarming.Core.Mining;

/// Los 8 pools del ecosistema, incl. ai-trading-pool y arb-bar.
public static class ComputePoolRegistry
{
    public static readonly string[] Pools =
    {
        "ads-pool", "compute-pool", "ai-trading-pool", "arb-bar",
        "stake-pool", "referral-pool", "challenge-pool", "vip-pool"
    };
}
