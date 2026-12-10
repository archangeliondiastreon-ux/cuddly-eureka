using System;
using System.Collections.ObjectModel;

namespace DefiArbApp.Core.Services;

public enum StrategyKind { Arbitrage, Grid, Dca, Momentum, NewsReview }

/// <summary>Informacion de una estrategia del motor local.</summary>
public class StrategyInfo
{
    public StrategyKind Kind { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public bool Enabled { get; set; } = true;
}

/// <summary>Senal generada por una estrategia (paper o live).</summary>
public class TradeSignal
{
    public DateTime AtUtc { get; set; } = DateTime.UtcNow;
    public StrategyKind Strategy { get; set; }
    public string Action { get; set; } = "HOLD";   // BUY / SELL / ARB / HOLD
    public string Description { get; set; } = "";
    public double Score { get; set; }              // 0..1
    public bool Paper { get; set; } = true;
    public string? TxHash { get; set; }
}

/// <summary>
/// Motor de trading ALGORITMICO 100% LOCAL (estilo Ollama: corre en tu dispositivo,
/// tus claves y datos nunca salen a la nube). Por defecto opera en modo PAPER
/// (solo senales); el modo live solo ejecuta arbitraje via contrato propio y con
/// AutoExecute activado. Estrategias: arbitraje, grid, DCA y momentum.
/// </summary>
public interface ITradingEngine
{
    bool IsRunning { get; }
    System.Collections.Generic.List<StrategyInfo> Strategies { get; }
    ObservableCollection<TradeSignal> Signals { get; }
    event Action<TradeSignal>? OnSignal;
    void Start(bool paperOnly);
    void Stop();
}
