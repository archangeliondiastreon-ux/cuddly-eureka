namespace DefiArbApp.Core.Models;

/// <summary>
/// Solicitud de corrida de trading algoritmico hecha via CLI master
/// (`trader request arbitrage --paper`). Se encola como JSON en
/// ~/.defiarbapp/trader/requests/&lt;id&gt;.json y el proceso master (`trader serve`,
/// RequestDispatcher) la ejecuta cuando llega su horario.
/// Estados: pending | running | done | cancelled | rejected.
/// </summary>
public class TradingRequest
{
    public string Id { get; set; } = "";
    /// <summary>Nombre de la estrategia (arbitrage, grid, dca, momentum, newsreview).</summary>
    public string Strategy { get; set; } = "";
    /// <summary>True = solo senales paper. El live queda bloqueado salvo Membership.CanRunLive.</summary>
    public bool PaperOnly { get; set; } = true;
    /// <summary>Parámetros libres de la corrida (ej. pollIntervalMs, maxMinutes).</summary>
    public Dictionary<string, string> Params { get; set; } = new();
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    /// <summary>Si es futura, el dispatcher no la toma antes de este horario (UTC).</summary>
    public DateTime ScheduledForUtc { get; set; } = DateTime.UtcNow;
    /// <summary>Duración máxima de la corrida en minutos (0 = hasta cancelarse).</summary>
    public int MaxMinutes { get; set; }
    public string Status { get; set; } = "pending";
    public string? Note { get; set; }
}
