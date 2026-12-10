namespace DefiArbApp.Agencies.Models;

/// <summary>Configuracion de un fondo de convertibilidad (AgenciesHub).</summary>
public class ConvertibilityFundConfig
{
    public string FundId { get; set; } = "";
    public string Name { get; set; } = "";
    public string OwnerAddress { get; set; } = "";
    public List<FundTokenConfig> Tokens { get; set; } = new();
    public decimal DividendBps { get; set; } = 5000m;
    public decimal ReserveBps { get; set; } = 3000m;
    public decimal TreasuryBps { get; set; } = 2000m;
    public decimal TotalAssetsUsd { get; set; }
    public bool Active { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<InvestorEntry> Investors { get; set; } = new();
}

public class FundTokenConfig
{
    public string TokenSymbol { get; set; } = "";
    public string TokenAddress { get; set; } = "";
    public int Decimals { get; set; } = 18;
    public bool Active { get; set; } = true;
    public decimal UsdPrice { get; set; } = 1.0m;
}

public class InvestorEntry
{
    public string Address { get; set; } = "";
    public decimal Shares { get; set; }
    public decimal AitBalance { get; set; }
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>Token AIT del fondo (Agencias Investor Token).</summary>
public class FundToken
{
    public string Name { get; set; } = "Agencias Investor Token";
    public string Symbol { get; set; } = "AIT";
    public decimal TotalSupply { get; set; }
}

public class FundTokenHolder
{
    public string HolderAddress { get; set; } = "";
    public decimal Balance { get; set; }
}

public class AgencyOrder
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Strategy { get; set; } = "";
    public string DexA { get; set; } = "";
    public string DexB { get; set; } = "";
    public decimal AmountIn { get; set; }
    public decimal MinProfit { get; set; }
    public string AgencyAddress { get; set; } = "";
    public DateTime PlacedAt { get; set; } = DateTime.UtcNow;
    public bool Executed { get; set; }
}

public static class FundConfigLoader
{
    public static ConvertibilityFundConfig Load(string path)
    {
        var json = System.IO.File.ReadAllText(path);
        var doc = System.Text.Json.JsonDocument.Parse(json);
        var root = doc.RootElement;
        var cfg = new ConvertibilityFundConfig();
        if (root.TryGetProperty("funds", out var funds) && funds.GetArrayLength() > 0)
        {
            var f = funds[0];
            cfg.FundId = f.GetProperty("fundId").GetString() ?? "";
            cfg.Name = f.GetProperty("name").GetString() ?? "";
            cfg.DividendBps = f.GetProperty("dividendBps").GetDecimal();
            cfg.ReserveBps = f.GetProperty("reserveBps").GetDecimal();
            cfg.TreasuryBps = f.GetProperty("treasuryBps").GetDecimal();
            cfg.Active = f.GetProperty("active").GetBoolean();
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
        }
        return cfg;
    }

    public static void Save(ConvertibilityFundConfig cfg, string path)
    {
        var json = System.Text.Json.JsonSerializer.Serialize(cfg, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
        System.IO.File.WriteAllText(path, json);
    }
}
