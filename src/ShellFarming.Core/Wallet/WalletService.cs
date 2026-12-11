namespace ShellFarming.Core.Wallet;

/// Billetera en USD (6 decimales). 100% de las ganancias son del usuario.
public class WalletService
{
    private readonly Dictionary<string, decimal> _balances = new();

    public decimal BalanceOf(string userId) => _balances.TryGetValue(userId, out var b) ? b : 0m;

    public void Credit(string userId, decimal usd)
    {
        try { _balances[userId] = BalanceOf(userId) + Math.Round(usd, 6); }
        catch { /* robustez: nunca revienta la app */ }
    }

    public bool Debit(string userId, decimal usd)
    {
        try
        {
            if (BalanceOf(userId) < usd) return false;
            _balances[userId] = BalanceOf(userId) - Math.Round(usd, 6);
            return true;
        }
        catch { return false; }
    }
}
