using System;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;
using DefiArbApp.Core.Models;

namespace DefiArbApp.Core.Services;

/// <summary>
/// Loop de monitoreo: lee los precios de los pools configurados, detecta spreads,
/// calcula la ganancia neta estimada (spread - 2 x 0.3% de swap - flash fee - gas)
/// y, si AutoExecute esta activo y supera el umbral, envia la transaccion al contrato.
/// </summary>
public class ArbitrageScanner : IArbitrageScanner
{
    private readonly IBlockchainService _chain;

    public event Action<LogEntry>? OnLog;
    public event Action<ArbOpportunity>? OnOpportunity;

    public bool IsRunning { get; private set; }
    public BotStats Stats { get; } = new();

    public ArbitrageScanner(IBlockchainService chain) => _chain = chain;

    public async Task StartAsync(BotSettings settings, CancellationToken ct)
    {
        if (IsRunning) return;
        IsRunning = true;
        Stats.StartedAt = DateTime.Now;
        Log("INFO", $"Bot iniciado en {settings.NetworkName} (chainId {settings.ChainId})");

        await _chain.ConnectAsync(settings);

        while (!ct.IsCancellationRequested && IsRunning)
        {
            try
            {
                var gasGwei = await _chain.GetGasPriceGweiAsync();
                if (gasGwei > settings.MaxGasPriceGwei)
                {
                    Log("WARN", $"Gas alto ({gasGwei} gwei > {settings.MaxGasPriceGwei}); se omite el ciclo");
                    await Task.Delay(settings.PollIntervalMs, ct);
                    continue;
                }

                var (priceA, priceB) = await _chain.GetV2PricesAsync(settings);
                if (priceA <= 0 || priceB <= 0)
                {
                    await Task.Delay(settings.PollIntervalMs, ct);
                    continue;
                }

                double caro = Math.Max(priceA, priceB);
                double barato = Math.Min(priceA, priceB);
                double spreadPct = (caro - barato) / barato * 100.0;
                // costo fijo: 2 swaps V2 (0.3% c/u) + flash fee del pool V3 (tip. 0.05%)
                double costPct = 0.30 * 2 + 0.05;
                double netPct = spreadPct - costPct;

                if (spreadPct >= 0.05) // registrar desde 0.05% para estadisticas
                {
                    Stats.OpportunitiesFound++;
                    var opp = new ArbOpportunity
                    {
                        DetectedAt = DateTime.Now,
                        PairA = settings.PairA,
                        PairB = settings.PairB,
                        PriceA = priceA,
                        PriceB = priceB,
                        SpreadPct = spreadPct,
                        EstimatedNetPct = netPct
                    };
                    OnOpportunity?.Invoke(opp);
                    Log("INFO", $"Spread {spreadPct:F3}% (neto est. {netPct:F3}%)");
                }

                // Ejecutar solo si el neto supera el umbral configurado
                if (settings.AutoExecute && netPct > (double)settings.MinProfit * 100 / 100.0 && netPct > 0.10)
                {
                    Stats.TradesAttempted++;
                    // monto de ejemplo: 0.1 tokenA; en produccion calcular el optimo con las reservas
                    var amountIn = Web3Like.ToWei(0.1m, settings.TokenADecimals);
                    var minProfit = Web3Like.ToWei(settings.MinProfit, settings.TokenADecimals);
                    var txHash = await _chain.ExecuteArbitrageAsync(settings, amountIn, minProfit);
                    Stats.TradesSucceeded++;
                    Log("INFO", $"Arbitraje ejecutado: {txHash}");
                }
            }
            catch (OperationCanceledException) { break; }
            catch (Exception ex)
            {
                Stats.LastError = ex.Message;
                Log("ERROR", ex.Message);
            }

            try { await Task.Delay(settings.PollIntervalMs, ct); }
            catch (OperationCanceledException) { break; }
        }

        IsRunning = false;
        Log("INFO", "Bot detenido");
    }

    public void Stop() => IsRunning = false;

    private void Log(string level, string msg) =>
        OnLog?.Invoke(new LogEntry { Time = DateTime.Now, Level = level, Message = msg });
}

/// <summary>Conversion a wei sin depender de Nethereum en los view models.</summary>
public static class Web3Like
{
    public static BigInteger ToWei(decimal value, int decimals)
    {
        var scale = BigInteger.Pow(10, decimals);
        return (BigInteger)(value * (decimal)scale);
    }
}
