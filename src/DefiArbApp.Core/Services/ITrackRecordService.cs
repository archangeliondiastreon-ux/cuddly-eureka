using System.Collections.Generic;
using DefiArbApp.Core.Models;

namespace DefiArbApp.Core.Services;

/// <summary>
/// Track record + roadmap "coming soon" + ledger de la parte de ingresos por
/// publicidad destinada al token REYNA (hasta que el reparto on-chain este activo).
/// </summary>
public interface ITrackRecordService
{
    /// <summary>True mientras el modulo P2P / track record on-chain este en desarrollo.</summary>
    bool IsComingSoon { get; }

    /// <summary>Entradas del track record (vacia mientras sea coming soon; luego seran txs on-chain).</summary>
    IReadOnlyList<TrackRecordEntry> Entries { get; }

    /// <summary>Features del roadmap mostradas como coming soon.</summary>
    IReadOnlyList<ComingSoonFeature> ComingSoonFeatures { get; }

    /// <summary>Total acumulado (estimado) de ingresos de ads destinado a la tesoreria REYNA.</summary>
    decimal TotalAdShareAccrued { get; }

    /// <summary>Registra localmente la parte de un ingreso por anuncio destinada al token REYNA.</summary>
    void RecordAdRevenueShare(string source, decimal estimatedAdRevenue);
}
