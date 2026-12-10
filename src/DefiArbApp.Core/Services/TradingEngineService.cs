using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DefiArbApp.Core.Models;

namespace DefiArbApp.Core.Services;

/// <summary>
/// Motor local de trading algoritmico. Cada PollIntervalMs evalua las estrategias
/// habilitadas sobre el historial de precios del par configurado y emite senales.
/// - Arbitraje: spread entre pools V2 (usa el contrato propio en modo live).
/// - Grid: compra cerca del minimo reciente y vende cerca del maximo reciente.
/// - DCA: compra periodica (cada 24h) del token A.
/// - Momentum: cruce de medias moviles (SMA corta vs larga).
/// En modo paper solo registra la senal; en live solo ejecuta arbitraje con contrato.
/// </summary>
public class TradingEngineService : ITradingEngine
{
    private const double ArbThresholdPct = 0.30; // spread minimo para senal de arbitraje
    private const int HistoryMax = 60;

    private Timer? _timer;
    private readonly List<(DateTime at, double mid)> _prices = new();
    private DateTime _lastDcaUtc = DateTime.MinValue;
    private double? _prevSmaShort, _prevSmaLong;

    public bool IsRunning { get; private set; }
    public List<StrategyInfo> Strategies { get; } = new()
    {
        new StrategyInfo { Kind = StrategyKind.Arbitrage, Name = "Arbitraje (flash loan)", Description = "Spread entre los dos pools V2 configurados; en live ejecuta via contrato FlashArbitrage." },
        new StrategyInfo { Kind = StrategyKind.Grid, Name = "Grid", Description = "Compra cerca del minimo y vende cerca del maximo de las ultimas N velas." },
        new StrategyInfo { Kind = StrategyKind.Dca, Name = "DCA", Description = "Compra periodica (cada 24h) del token A con monto fijo." },
        new StrategyInfo { Kind = StrategyKind.Momentum, Name = "Momentum (SMA)", Description = "Cruce de media movil corta (5) vs larga (20) del precio medio." },
        new StrategyInfo { Kind = StrategyKind.NewsReview, Name = "News Review (experto maestro)", Description = "Revisa noticias RSS de los tokens monitoreados y emite senal por sentimiento (lexicon simple, no IA). Solo paper; el hash de la senal se puede anclar on-chain via SmartMaster.publishSignalAttestation." }
    };
    public ObservableCollection<TradeSignal> Signals { get; } = new();
    public event Action<TradeSignal>? OnSignal;

    public void Start(bool paperOnly)
    {
        if (IsRunning) return;
        IsRunning = true;
        _timer = new Timer(async _ => await TickAsync(paperOnly), null, 0, AppServices.Settings.PollIntervalMs);
    }

    public void Stop()
    {
        IsRunning = false;
        _timer?.Dispose();
        _timer = null;
    }

    private async Task TickAsync(bool paperOnly)
    {
        try
        {
            var s = AppServices.Settings;
            if (string.IsNullOrWhiteSpace(s.PairA) || string.IsNullOrWhiteSpace(s.PairB)) return;
            await AppServices.Blockchain.ConnectAsync(s);
            var (pA, pB) = await AppServices.Blockchain.GetV2PricesAsync(s);
            if (pA <= 0 || pB <= 0) return;
            double mid = (pA + pB) / 2.0;
            lock (_prices)
            {
                _prices.Add((DateTime.UtcNow, mid));
                if (_prices.Count > HistoryMax) _prices.RemoveAt(0);
            }

            var enabled = Strategies.Where(x => x.Enabled).ToList();
            // Estrategias "puras" (no mutan estado interno) se evaluan EN PARALELO usando
            // todos los nucleos/hilos logicos (PerformanceService.CreateParallelOptions).
            var pure = enabled.Where(x => x.Kind is StrategyKind.Arbitrage or StrategyKind.Grid or StrategyKind.NewsReview).ToList();
            // DCA y Momentum mutan estado (_lastDcaUtc, _prevSma*): van en secuencia para no pisarse.
            var stateful = enabled.Where(x => x.Kind is StrategyKind.Dca or StrategyKind.Momentum).ToList();

            var bag = new ConcurrentBag<TradeSignal>();
            await Parallel.ForEachAsync(pure, AppServices.Performance.CreateParallelOptions(), async (st, ct) =>
            {
                var signal = st.Kind switch
                {
                    StrategyKind.Arbitrage => EvalArbitrage(pA, pB),
                    StrategyKind.Grid => EvalGrid(mid),
                    StrategyKind.NewsReview => await EvalNewsAsync().WaitAsync(ct),
                    _ => null
                };
                if (signal != null) bag.Add(signal);
            });
            foreach (var st in stateful)
            {
                var signal = st.Kind switch
                {
                    StrategyKind.Dca => EvalDca(),
                    StrategyKind.Momentum => EvalMomentum(mid),
                    _ => null
                };
                if (signal != null) bag.Add(signal);
            }

            // Escaneo paralelo multi-par (MonitoredPairs) en los mismos cores.
            foreach (var extra in await ScanExtraPairsAsync(s))
                bag.Add(extra);

            foreach (var signal in bag.ToList())
            {
                signal.Paper = paperOnly;

                // En modo live SOLO arbitraje via contrato propio; y el modo cero riesgo
                // (ZeroRiskMode, default ON) bloquea el live aunque haya AutoExecute.
                if (!paperOnly && signal.Strategy == StrategyKind.Arbitrage
                    && AppServices.Membership.CanRunLive)
                {
                    try
                    {
                        var amount = Nethereum.Web3.Web3.Convert.ToWei(0.01m, 18); // monto fijo de prueba; ajustar en settings
                        signal.TxHash = await AppServices.Blockchain.ExecuteArbitrageAsync(s, amount, 0);
                    }
                    catch (Exception ex) { signal.Description += " | error live: " + ex.Message; }
                }
                else if (!paperOnly && signal.Strategy != StrategyKind.Arbitrage)
                {
                    signal.Description += " (live no soportado para esta estrategia: solo paper)";
                }
                else if (!paperOnly && signal.Strategy == StrategyKind.Arbitrage && !AppServices.Membership.CanRunLive)
                {
                    signal.Description += " (live bloqueado: ZeroRiskMode ON o falta AutoExecute/contrato/tierminos)";
                }

                OnSignal?.Invoke(signal);
            }
        }
        catch { /* red caída o RPC caído: se reintenta en el proximo tick */ }
    }

    /// <summary>
    /// Escaneo paralelo de pares extra configurados en MonitoredPairs ("poolA|poolB;poolC|poolD").
    /// Cada par se consulta en su propio hilo del pool (DOP = todos los cores) y se evalua
    /// el spread con la misma logica de arbitraje.
    /// </summary>
    private async Task<List<TradeSignal>> ScanExtraPairsAsync(BotSettings s)
    {
        var result = new ConcurrentBag<TradeSignal>();
        var entries = (s.MonitoredPairs ?? "")
            .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (entries.Length == 0) return result.ToList();

        await Parallel.ForEachAsync(entries, AppServices.Performance.CreateParallelOptions(), async (entry, ct) =>
        {
            var parts = entry.Split('|');
            if (parts.Length != 2) return;
            try
            {
                // GetV2PricesAsync solo usa PairA/PairB/decimales de settings: alcanza con clonar esos campos.
                var clone = new BotSettings
                {
                    PairA = parts[0].Trim(),
                    PairB = parts[1].Trim(),
                    TokenADecimals = s.TokenADecimals,
                    TokenBDecimals = s.TokenBDecimals
                };
                var (a, b) = await AppServices.Blockchain.GetV2PricesAsync(clone).WaitAsync(ct);
                if (a <= 0 || b <= 0) return;
                var sig = EvalArbitrage(a, b);
                if (sig != null)
                {
                    sig.Description += $" [par extra {Short(parts[0])}/{Short(parts[1])}]";
                    result.Add(sig);
                }
            }
            catch { /* par invalido o RPC caido: se saltea */ }
        });
        return result.ToList();

        static string Short(string addr) => addr.Length > 10 ? addr[..6] + "…" + addr[^4..] : addr;
    }

    private TradeSignal? EvalArbitrage(double pA, double pB)
    {
        double spreadPct = (pA / pB - 1.0) * 100.0;
        if (Math.Abs(spreadPct) < ArbThresholdPct) return null;
        return new TradeSignal
        {
            Strategy = StrategyKind.Arbitrage,
            Action = "ARB",
            Description = $"Spread {spreadPct:F3}% entre pools (A={pA:F6} B={pB:F6})",
            Score = Math.Min(1.0, Math.Abs(spreadPct) / 5.0)
        };
    }

    private TradeSignal? EvalGrid(double mid)
    {
        List<double> window;
        lock (_prices) { if (_prices.Count < 10) return null; window = _prices.Select(p => p.mid).ToList(); }
        double min = window.Min(), max = window.Max();
        if (max - min < 1e-12) return null;
        if (mid <= min * 1.005)
            return new TradeSignal { Strategy = StrategyKind.Grid, Action = "BUY", Description = $"Precio {mid:F6} cerca del minimo {min:F6}", Score = 0.7 };
        if (mid >= max * 0.995)
            return new TradeSignal { Strategy = StrategyKind.Grid, Action = "SELL", Description = $"Precio {mid:F6} cerca del maximo {max:F6}", Score = 0.7 };
        return null;
    }

    private TradeSignal? EvalDca()
    {
        if ((DateTime.UtcNow - _lastDcaUtc).TotalHours < 24) return null;
        _lastDcaUtc = DateTime.UtcNow;
        return new TradeSignal { Strategy = StrategyKind.Dca, Action = "BUY", Description = "Compra periodica DCA (24h) del token A", Score = 0.5 };
    }

    private TradeSignal? EvalMomentum(double mid)
    {
        List<double> window;
        lock (_prices) { if (_prices.Count < 21) return null; window = _prices.Select(p => p.mid).ToList(); }
        double smaShort = window.TakeLast(5).Average();
        double smaLong = window.TakeLast(20).Average();
        if (_prevSmaShort == null) { _prevSmaShort = smaShort; _prevSmaLong = smaLong; return null; }
        TradeSignal? sig = null;
        if (_prevSmaShort <= _prevSmaLong && smaShort > smaLong)
            sig = new TradeSignal { Strategy = StrategyKind.Momentum, Action = "BUY", Description = $"Cruce alcista SMA5 {smaShort:F6} > SMA20 {smaLong:F6}", Score = 0.6 };
        else if (_prevSmaShort >= _prevSmaLong && smaShort < smaLong)
            sig = new TradeSignal { Strategy = StrategyKind.Momentum, Action = "SELL", Description = $"Cruce bajista SMA5 {smaShort:F6} < SMA20 {smaLong:F6}", Score = 0.6 };
        _prevSmaShort = smaShort; _prevSmaLong = smaLong;
        return sig;
    }

    /// <summary>Noticias: sentiment del analista maestro sobre los tokens monitoreados.</summary>
    private async Task<TradeSignal?> EvalNewsAsync()
    {
        var s = AppServices.Settings;
        var news = await AppServices.News.ReviewLatestAsync();
        if (news == null || news.Confidence < 0.3) return null;
        if (news.Sentiment >= s.NewsBullThreshold)
            return new TradeSignal { Strategy = StrategyKind.NewsReview, Action = "BUY",
                Description = $"Noticia alcista ({news.Sentiment:+0.00}, conf {news.Confidence:0.00}) sobre {news.MatchedToken}: \"{news.Title}\" [{news.Source}]",
                Score = Math.Clamp(Math.Abs(news.Sentiment) * news.Confidence, 0, 1) };
        if (news.Sentiment <= s.NewsBearThreshold)
            return new TradeSignal { Strategy = StrategyKind.NewsReview, Action = "SELL",
                Description = $"Noticia bajista ({news.Sentiment:+0.00}, conf {news.Confidence:0.00}) sobre {news.MatchedToken}: \"{news.Title}\" [{news.Source}]",
                Score = Math.Clamp(Math.Abs(news.Sentiment) * news.Confidence, 0, 1) };
        return null;
    }
}
