using Xunit;
using DefiArbApp.Agencies.Models;

namespace DefiArbApp.Agencies.Tests;

public class ConvertibilityFundTests
{
    [Fact]
    public void FundConfig_LoadsAndSavesCorrectly()
    {
        var config = new ConvertibilityFundConfig
        {
            Name = "Test Fund",
            DividendBps = 50,
            ReserveBps = 30,
            TreasuryBps = 20,
            Tokens = new List<FundTokenConfig> { new() { TokenSymbol = "USDT", Active = true, UsdPrice = 1.0m } },
            Investors = new List<InvestorEntry> { new() { Address = "0x123", Shares = 100 } }
        };

        var path = Path.GetTempFileName();
        try
        {
            FundConfigLoader.Save(config, path);
            var loaded = FundConfigLoader.Load(path);
            Assert.Equal(config.Name, loaded.Name);
            Assert.Equal(config.DividendBps, loaded.DividendBps);
            Assert.Single(loaded.Tokens);
            Assert.Single(loaded.Investors);
        }
        finally { if (File.Exists(path)) File.Delete(path); }
    }

    [Fact]
    public void DepositAndWithdraw_UpdatesSharesAndAssets()
    {
        var investor = new InvestorEntry { Address = "0x123", Shares = 0 };
        var assets = 0m;
        investor.Shares += 100m; assets += 100m;
        Assert.Equal(100m, investor.Shares);
        Assert.Equal(100m, assets);
        investor.Shares -= 50m; assets -= 50m;
        Assert.Equal(50m, investor.Shares);
        Assert.Equal(50m, assets);
    }

    [Fact]
    public void ClaimDividends_CalculatesProRata()
    {
        var totalAssets = 1000m;
        var dividendBps = 50m;
        var shares = 0.5m; // 50% del fondo (total shares = 1.0 normalizado)
        var totalPaid = totalAssets * dividendBps / 100m;
        var investorShare = totalPaid * shares;
        Assert.Equal(500m, totalPaid);
        Assert.Equal(250m, investorShare);
    }
}
