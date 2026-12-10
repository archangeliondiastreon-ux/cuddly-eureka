using DefiArbApp.Agencies.Models;

namespace DefiArbApp.Agencies.Services;

/// <summary>Servicio del fondo de convertibilidad (AgenciesHub).</summary>
public interface IConvertibilityService
{
    ConvertibilityFundConfig GetFund(string fundId);
    IReadOnlyList<ConvertibilityFundConfig> ListFunds();
    decimal Deposit(string fundId, string investor, string tokenSymbol, decimal amount);
    decimal Withdraw(string fundId, string investor, decimal shares);
    decimal ClaimDividends(string fundId, string investor, decimal usdProfit);
    decimal SwapToStable(string fundId, string fromToken, string toToken, decimal amountIn, decimal minOut);
    string GetReport(string fundId);
}
