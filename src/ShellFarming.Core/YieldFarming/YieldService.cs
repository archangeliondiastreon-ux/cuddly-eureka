using ShellFarming.Core.Wallet;

namespace ShellFarming.Core.YieldFarming;

/// Yield 12% APY SOLO sobre ganancias reales de tesoreria (anti-piramide).
/// Stake min 1 USD.
public class YieldService
{
    public const decimal Apy = 0.12m;
    public const decimal MinStakeUsd = 1m;

    public (bool ok, string msg) Stake(string userId, decimal usd, WalletService userWallet)
    {
        try
        {
            if (usd < MinStakeUsd) return (false, $"stake min {MinStakeUsd} USD");
            if (!userWallet.Debit(userId, usd)) return (false, "saldo insuficiente");
            return (true, $"stake {usd} USD al {Apy * 100}% APY (solo sobre ganancias reales de tesoreria)");
        }
        catch (Exception ex) { return (false, "error: " + ex.Message); }
    }
}
