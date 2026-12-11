namespace ShellFarming.Core.Dex;

/// Bar de arbitraje (pool arb-bar): oportunidades entre DEX,
/// ejecutadas solo con fondos de tesoreria y sin autoExecute.
public class ArbitrageBarService
{
    public const string PoolId = "arb-bar";
    public string[] Opportunities() => new[] { "SHELL/USDT en BSC testnet 97 (solo tesoreria)" };
}
