using System.Numerics;
using System.Threading.Tasks;
using DefiArbApp.Core.Models;

namespace DefiArbApp.Core.Services;

public interface IBlockchainService
{
    Task<bool> ConnectAsync(BotSettings settings);
    Task<BigInteger> GetBlockNumberAsync();
    Task<BigInteger> GetNativeBalanceAsync(string address);
    Task<BigInteger> GetTokenBalanceAsync(string tokenAddress, string holder);
    Task<decimal> GetGasPriceGweiAsync();
    Task<(double priceA, double priceB)> GetV2PricesAsync(BotSettings s);
    Task<double> GetV3PriceAsync(string poolV3, string tokenA, string tokenB, int decA, int decB);
    Task<string> ExecuteArbitrageAsync(BotSettings s, BigInteger amountInWei, BigInteger minProfitWei);
    Task<string> WithdrawAsync(BotSettings s, string tokenAddress);
    string? AccountAddress { get; }
}
