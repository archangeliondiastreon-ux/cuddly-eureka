using System.Text.Json;
using DefiArbApp.Agencies.Models;

namespace DefiArbApp.Agencies.Services;

/// <summary>
/// Servicio off-chain del fondo de convertibilidad. Persiste el estado en funds.json
/// (misma filosofia que partners.json / advertiser-cashback.json del proyecto principal).
/// </summary>
public class ConvertibilityService : IConvertibilityService
{
    private readonly string _configPath;
    private readonly string _statePath;
    private readonly Dictionary<string, ConvertibilityFundConfig> _funds;
    private readonly object _lock = new();

    public ConvertibilityService(string configPath, string statePath)
    {
        _configPath = configPath;
        _statePath = statePath;
        _funds = LoadFunds();
    }

    private Dictionary<string, ConvertibilityFundConfig> LoadFunds()
    {
        if (!File.Exists(_configPath)) return new();
        var doc = JsonDocument.Parse(File.ReadAllText(_configPath));
        var result = new Dictionary<string, ConvertibilityFundConfig>();
        if (doc.RootElement.TryGetProperty("funds", out var funds))
        {
            foreach (var f in funds.EnumerateArray())
            {
                var cfg = new ConvertibilityFundConfig
                {
                    FundId = f.GetProperty("fundId").GetString() ?? "",
                    Name = f.GetProperty("name").GetString() ?? "",
                    OwnerAddress = f.GetProperty("ownerAddress").GetString() ?? "",
                    DividendBps = f.GetProperty("dividendBps").GetDecimal(),
                    ReserveBps = f.GetProperty("reserveBps").GetDecimal(),
                    TreasuryBps = f.GetProperty("treasuryBps").GetDecimal(),
                    TotalAssetsUsd = f.TryGetProperty("totalAssetsUsd", out var ta) ? ta.GetDecimal() : 0m,
                    Active = f.GetProperty("active").GetBoolean()
                };
                foreach (var t in f.GetProperty("tokens").EnumerateArray())
                {
                    cfg.Tokens.Add(new FundTokenConfig
                    {
                        TokenSymbol = t.GetProperty("tokenSymbol").GetString() ?? "",
                        TokenAddress = t.GetProperty("tokenAddress").GetString() ?? "",
                        Decimals = t.GetProperty("decimals").GetInt32(),
                        Active = t.GetProperty("active").GetBoolean(),
                        UsdPrice = t.GetProperty("usdPrice").GetDecimal()
                    });
                }
                result[cfg.FundId] = cfg;
            }
        }
        return result;
    }

    public ConvertibilityFundConfig GetFund(string fundId)
    {
        lock (_lock) { return _funds.TryGetValue(fundId, out var f) ? f : throw new KeyNotFoundException($"Fondo no encontrado: {fundId}"); }
    }

    public IReadOnlyList<ConvertibilityFundConfig> ListFunds()
    {
        lock (_lock) { return _funds.Values.ToList(); }
    }

    public decimal Deposit(string fundId, string investor, string tokenSymbol, decimal amount)
    {
        lock (_lock)
        {
            var fund = GetFund(fundId);
            var token = fund.Tokens.FirstOrDefault(t => t.TokenSymbol == tokenSymbol && t.Active)
                ?? throw new ArgumentException($"Token no soportado: {tokenSymbol}");
            var usd = amount * token.UsdPrice;
            var inv = fund.Investors.FirstOrDefault(i => i.Address == investor);
            if (inv == null) { inv = new InvestorEntry { Address = investor }; fund.Investors.Add(inv); }
            inv.Shares += usd; // shares 1:1 sobre USD
            inv.AitBalance += usd;
            fund.TotalAssetsUsd += usd;
            Persist();
            return usd;
        }
    }

    public decimal Withdraw(string fundId, string investor, decimal shares)
    {
        lock (_lock)
        {
            var fund = GetFund(fundId);
            var inv = fund.Investors.FirstOrDefault(i => i.Address == investor)
                ?? throw new ArgumentException("Inversionista no encontrado");
            if (inv.Shares < shares) throw new ArgumentException("Shares insuficientes");
            var total = fund.Investors.Sum(i => i.Shares);
            var usd = total > 0 ? fund.TotalAssetsUsd * shares / total : 0m;
            inv.Shares -= shares;
            inv.AitBalance = Math.Max(0, inv.AitBalance - shares);
            fund.TotalAssetsUsd = Math.Max(0, fund.TotalAssetsUsd - usd);
            Persist();
            return usd;
        }
    }

    public decimal ClaimDividends(string fundId, string investor, decimal usdProfit)
    {
        lock (_lock)
        {
            var fund = GetFund(fundId);
            var inv = fund.Investors.FirstOrDefault(i => i.Address == investor)
                ?? throw new ArgumentException("Inversionista no encontrado");
            if (inv.Shares <= 0) return 0m;
            var total = fund.Investors.Sum(i => i.Shares);
            var totalDiv = usdProfit * fund.DividendBps / 10000m;
            var myShare = total > 0 ? totalDiv * inv.Shares / total : 0m;
            return myShare; // pagado en REYNA on-chain por el contrato
        }
    }

    public decimal SwapToStable(string fundId, string fromToken, string toToken, decimal amountIn, decimal minOut)
    {
        // En produccion esto llama a ConvertibilityFund.swapToStable via DexRegistry;
        // aca solo registramos la intencion en el reporte.
        lock (_lock)
        {
            var fund = GetFund(fundId);
            var from = fund.Tokens.FirstOrDefault(t => t.TokenSymbol == fromToken)?.UsdPrice ?? 1m;
            var to = fund.Tokens.FirstOrDefault(t => t.TokenSymbol == toToken)?.UsdPrice ?? 1m;
            var estOut = amountIn * from / to;
            if (estOut < minOut) throw new InvalidOperationException($"Swap estimado {estOut} < minOut {minOut}");
            fund.TotalAssetsUsd += estOut;
            Persist();
            return estOut;
        }
    }

    public string GetReport(string fundId)
    {
        lock (_lock)
        {
            var f = GetFund(fundId);
            var lines = new List<string>
            {
                $"Fondo: {f.Name} ({f.FundId})",
                $"Activos totales (USD): {f.TotalAssetsUsd}",
                $"Split: dividendos {f.DividendBps / 100m}% / reserva {f.ReserveBps / 100m}% / tesoreria {f.TreasuryBps / 100m}%",
                $"Inversionistas: {f.Investors.Count}"
            };
            foreach (var inv in f.Investors)
                lines.Add($"  - {inv.Address}: shares={inv.Shares} AIT={inv.AitBalance}");
            return string.Join(Environment.NewLine, lines);
        }
    }

    private void Persist()
    {
        var state = new { funds = _funds.Values };
        File.WriteAllText(_statePath, JsonSerializer.Serialize(state, new JsonSerializerOptions { WriteIndented = true }));
    }
}
