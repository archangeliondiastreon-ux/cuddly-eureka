using Xunit;
using DefiArbApp.Agencies.Models;

namespace DefiArbApp.Agencies.Tests;

public class InvestorPoolTests
{
    [Fact]
    public void FundToken_HasCorrectProperties()
    {
        var token = new FundToken { Name = "Agencias Investor Token", Symbol = "AIT", TotalSupply = 1000m };
        Assert.Equal("AIT", token.Symbol);
        Assert.Equal(1000m, token.TotalSupply);
    }

    [Fact]
    public void Holder_BalanceUpdatesCorrectly()
    {
        var holder = new FundTokenHolder { HolderAddress = "0x123", Balance = 100m };
        holder.Balance += 50m;
        Assert.Equal(150m, holder.Balance);
        holder.Balance -= 30m;
        Assert.Equal(120m, holder.Balance);
    }

    [Fact]
    public void AgencyOrder_PropertiesSetCorrectly()
    {
        var order = new AgencyOrder
        {
            Strategy = "arbitrage",
            DexA = "pancakeswap-v2",
            DexB = "biswap-v2",
            AmountIn = 1.0m,
            MinProfit = 0.01m,
            AgencyAddress = "0x123"
        };
        Assert.Equal("arbitrage", order.Strategy);
        Assert.Equal("biswap-v2", order.DexB);
        Assert.Equal(0.01m, order.MinProfit);
    }
}
