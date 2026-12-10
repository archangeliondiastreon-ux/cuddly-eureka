using DefiArbApp.Core.Services;
using Xunit;

namespace DefiArbApp.Tests;

/// <summary>Tests de la matematica del cashback (bps sobre ingresos reales de ads).</summary>
public class CashbackServiceTests
{
    [Theory]
    [InlineData(100, 2000, 20)]    // 20% de 100 = 20
    [InlineData(0, 2000, 0)]       // sin ingresos no hay cashback
    [InlineData(50, 0, 0)]         // 0% configurado = 0
    [InlineData(1, 10000, 1)]      // 100% de 1 = 1
    [InlineData(0.5, 2000, 0.1)]   // 20% de 0.5 = 0.1
    public void ComputeCashback_Matematica(double revenue, int bps, double expected)
    {
        Assert.Equal((decimal)expected, CashbackService.ComputeCashback((decimal)revenue, bps));
    }
}
