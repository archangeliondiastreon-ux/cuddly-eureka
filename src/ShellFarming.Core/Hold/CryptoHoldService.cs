using ShellFarming.Core.Ledger;

namespace ShellFarming.Core.Hold;

/// <summary>
/// Holdear crypto en wallet self-custody SIN KYC: BTC, ETH, USDT, SHELL.
/// Las claves privadas son solo del usuario; la app solo registra el hold en el ledger.
/// </summary>
public class CryptoHoldService
{
    public static readonly string[] Assets = { "BTC", "ETH", "USDT", "SHELL" };

    private readonly LedgerService _ledger;
    private readonly Dictionary<string, Dictionary<string, decimal>> _holdings = new();

    public CryptoHoldService(LedgerService ledger) { _ledger = ledger; }

    public (bool ok, string msg) Hold(string userId, string asset, decimal amount)
    {
        try
        {
            asset = asset.Trim().ToUpperInvariant();
            if (!Assets.Contains(asset))
                return (false, "asset invalido: " + string.Join(", ", Assets));
            if (amount <= 0m) return (false, "monto > 0");

            if (!_holdings.TryGetValue(userId, out var bag))
            {
                bag = new Dictionary<string, decimal>();
                _holdings[userId] = bag;
            }
            bag[asset] = Math.Round((bag.TryGetValue(asset, out var b) ? b : 0m) + amount, 8);

            _ledger.Append(userId, "hold", 0m,
                $"{amount} {asset} holdeados (self-custody, sin KYC; claves privadas solo del usuario)");

            return (true, $"{amount} {asset} holdeados en tu wallet self-custody (sin KYC, asentado en ledger)");
        }
        catch (Exception ex) { return (false, "error: " + ex.Message); }
    }

    public IReadOnlyDictionary<string, decimal> Of(string userId) =>
        _holdings.TryGetValue(userId, out var bag)
            ? bag
            : new Dictionary<string, decimal>();
}
