using System;
using System.Collections.Generic;

namespace DefiArbApp.Core.Services;

public class CashbackEntry
{
    public DateTime Utc { get; set; }
    public decimal AdRevenueEstimated { get; set; }
    public decimal CashbackAmount { get; set; }
    public int Bps { get; set; }
    public string Source { get; set; } = "";
}

/// <summary>
/// Cashback para usuarios: un porcentaje de los ingresos por publicidad
/// (configurable, por defecto 20%) se acredita en un ledger local a repartir
/// entre usuarios verificados. El pago efectivo (en REYNA o fiat) es coming soon.
/// </summary>
public interface ICashbackService
{
    decimal Balance { get; }
    IReadOnlyList<CashbackEntry> Entries { get; }
    /// <summary>Acredita cashback sobre un ingreso estimado de publicidad.</summary>
    void Accrue(decimal adRevenueEstimated, string source);
}
