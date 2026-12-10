using DefiArbApp.Core.Models;

namespace DefiArbApp.Core.Services;

/// <summary>
/// Membresia VIP + modo CERO RIESGO. Regla de honestidad: los planes dan beneficios del
/// servicio (sin ads, mas pares, alertas, cashback extra), NUNCA promesas de ganancia.
/// ZeroRiskMode (default ON): solo senales paper, el modo live queda bloqueado aunque
/// exista AutoExecute — para quien quiere operar/simular sin arriesgar un duro.
/// </summary>
public interface IMembershipService
{
    VipTier CurrentTier { get; }
    VipPlan CurrentPlan { get; }
    IReadOnlyList<VipPlan> Plans { get; }
    /// <summary>True => solo paper trading (senales), live bloqueado.</summary>
    bool ZeroRiskMode { get; }
    /// <summary>Puede ejecutar live? Requiere ZeroRiskMode=false + AutoExecute + contrato + términos.</summary>
    bool CanRunLive { get; }
    /// <summary>Anuncios solo para Free (y siempre con AdsEnabled).</summary>
    bool AdsRequired { get; }
    /// <summary>Maximo de pares monitoreados segun el tier (Free=1, Deluxe/VIP=ilimitado).</summary>
    int MaxPairs { get; }
    /// <summary>Bps extra de cashback por tier (se suma a CashbackBps base).</summary>
    int CashbackBonusBps { get; }
    string DescribePerks();
}
