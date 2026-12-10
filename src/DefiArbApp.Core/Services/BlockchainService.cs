using System;
using System.Numerics;
using System.Threading.Tasks;
using DefiArbApp.Core.Models;
using Nethereum.Contracts;
using Nethereum.Hex.HexTypes;
using Nethereum.Web3;
using Nethereum.Web3.Accounts;

namespace DefiArbApp.Core.Services;

/// <summary>
/// Capa de acceso a la cadena EVM (BSC, Ethereum, etc.) usando Nethereum.
/// - Sin clave privada: solo lectura (monitor).
/// - Con clave privada: puede firmar y enviar transacciones (ejecucion).
/// </summary>
public class BlockchainService : IBlockchainService
{
    private Web3? _web3Read;
    private Web3? _web3Write;
    private BotSettings _settings = new();

    public string? AccountAddress { get; private set; }

    public Task<bool> ConnectAsync(BotSettings settings)
    {
        _settings = settings;
        _web3Read = new Web3(settings.RpcUrl);
        if (!string.IsNullOrWhiteSpace(settings.PrivateKeyHex))
        {
            var account = new Account(settings.PrivateKeyHex, settings.ChainId);
            AccountAddress = account.Address;
            _web3Write = new Web3(account, settings.RpcUrl);
        }
        else
        {
            AccountAddress = null;
            _web3Write = null;
        }
        return Task.FromResult(true);
    }

    private Web3 Read => _web3Read ?? throw new InvalidOperationException("No conectado");
    private Web3 Write => _web3Write ?? throw new InvalidOperationException("Se requiere clave privada para firmar");

    public async Task<BigInteger> GetBlockNumberAsync()
    {
        var bn = await Read.Eth.Blocks.GetBlockNumber.SendRequestAsync();
        return bn.Value;
    }

    public async Task<BigInteger> GetNativeBalanceAsync(string address)
    {
        var bal = await Read.Eth.GetBalance.SendRequestAsync(address);
        return bal.Value;
    }

    public async Task<BigInteger> GetTokenBalanceAsync(string tokenAddress, string holder)
    {
        var token = new StandardTokenService(Read, tokenAddress);
        return await token.BalanceOfQueryAsync(holder);
    }

    public async Task<decimal> GetGasPriceGweiAsync()
    {
        var gp = await Read.Eth.GasPrice.SendRequestAsync();
        return Web3.Convert.FromWei(gp.Value, 9);
    }

    /// <summary>Precio de tokenA expresado en tokenB en cada pool V2 (reserves).</summary>
    public async Task<(double priceA, double priceB)> GetV2PricesAsync(BotSettings s)
    {
        var resA = await GetReservesAsync(s.PairA);
        var resB = await GetReservesAsync(s.PairB);
        // Asumimos tokenA == token0 en ambos pares (configurar asi en settings)
        double priceA = (double)resA.reserve1 / (double)resA.reserve0
                        * Math.Pow(10, s.TokenADecimals - s.TokenBDecimals);
        double priceB = (double)resB.reserve1 / (double)resB.reserve0
                        * Math.Pow(10, s.TokenADecimals - s.TokenBDecimals);
        return (priceA, priceB);
    }

    /// <summary>Precio de tokenA en tokenB leyendo slot0() de un pool V3.</summary>
    public async Task<double> GetV3PriceAsync(string poolV3, string tokenA, string tokenB, int decA, int decB)
    {
        var storage = await Read.Eth.Storage.GetStorageAt.SendRequestAsync(poolV3, "0x0");
        var slot0 = new HexBigInteger(storage).Value;
        // slot0: uint160 sqrtPriceX96 en los primeros 160 bits
        var mask = (BigInteger.One << 160) - 1;
        var sqrtPriceX96 = slot0 & mask;
        double sqrt = BigIntegerToDouble(sqrtPriceX96);
        double price = sqrt * sqrt / Math.Pow(2, 192);
        // price = token1/token0 raw; ajustar segun orden y decimales
        return price * Math.Pow(10, decA - decB);
    }

    public async Task<string> ExecuteArbitrageAsync(BotSettings s, BigInteger amountInWei, BigInteger minProfitWei)
    {
        var fn = new StartArbitrageFunction
        {
            Params = new ArbParamsTuple { AmountIn = amountInWei, MinProfit = minProfitWei }
        };
        var handler = Write.Eth.GetContractTransactionHandler<StartArbitrageFunction>();
        var receipt = await handler.SendRequestAndWaitForReceiptAsync(s.ContractAddress, fn);
        return receipt.TransactionHash;
    }

    public async Task<string> WithdrawAsync(BotSettings s, string tokenAddress)
    {
        var fn = new WithdrawFunction { Token = tokenAddress };
        var handler = Write.Eth.GetContractTransactionHandler<WithdrawFunction>();
        var receipt = await handler.SendRequestAndWaitForReceiptAsync(s.ContractAddress, fn);
        return receipt.TransactionHash;
    }

    // ---- helpers ----

    private async Task<(BigInteger reserve0, BigInteger reserve1)> GetReservesAsync(string pair)
    {
        // getReserves() selector = 0x0902f1ac
        var call = new Nethereum.RPC.Eth.DTOs.CallInput { To = pair, Data = "0x0902f1ac" };
        var result = await Read.Eth.Transactions.Call.SendRequestAsync(call);
        var hex = result[2..]; // quitar 0x
        var r0 = new HexBigInteger("0x" + hex[..64]).Value;
        var r1 = new HexBigInteger("0x" + hex.Substring(64, 64)).Value;
        return (r0, r1);
    }

    private static double BigIntegerToDouble(BigInteger v)
    {
        // conversion segura a double para el scanner (el calculo exacto ocurre on-chain)
        return double.Parse(v.ToString());
    }

    // ---- DTOs del contrato FlashArbitrage ----

    [Nethereum.Contracts.Function("startArbitrage", typeof(string))]
    public class StartArbitrageFunction : Nethereum.Contracts.FunctionMessage
    {
        [Nethereum.Contracts.Parameter("tuple(uint256 amountIn, uint256 minProfit)", "params", 1)]
        public ArbParamsTuple Params { get; set; } = new();
    }

    public class ArbParamsTuple
    {
        [Nethereum.Contracts.Parameter("uint256", "amountIn", 1)]
        public BigInteger AmountIn { get; set; }
        [Nethereum.Contracts.Parameter("uint256", "minProfit", 2)]
        public BigInteger MinProfit { get; set; }
    }

    [Nethereum.Contracts.Function("withdraw", typeof(string))]
    public class WithdrawFunction : Nethereum.Contracts.FunctionMessage
    {
        [Nethereum.Contracts.Parameter("address", "token", 1)]
        public string Token { get; set; } = "";
    }
}
