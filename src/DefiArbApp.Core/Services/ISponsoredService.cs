using System.Collections.Generic;
using DefiArbApp.Core.Models;

namespace DefiArbApp.Core.Services;

/// <summary>
/// Gestion de la seccion de proyectos patrocinados (fees por publicidad)
/// con verificacion on-chain del contrato y ledger local de ingresos.
/// </summary>
public interface ISponsoredService
{
    IReadOnlyList<SponsoredProject> GetActive();
    double TotalFeesUsd { get; }
    Task<bool> VerifyContractAsync(string contractAddress);
    void RecordImpression(string id);
    void RecordClick(string id);
    void Report(string id, string reason);
    Task ReloadAsync();
    /// <summary>Registra el pago de un fee de publicidad y acredita el cashback del anunciante
    /// (AdvertiserCashbackBps sobre el fee; se paga en REYNA desde tesorería, ledger local).</summary>
    void RecordFeePayment(string projectId, double feeUsd);
    /// <summary>Cashback de anunciante acumulado (USD equivalente; settlement en REYNA coming soon).</summary>
    double AdvertiserCashbackBalance(string advertiserId);
    /// <summary>Ledger completo de cashback de anunciantes (advertiserId → USD acumulado).</summary>
    IReadOnlyDictionary<string, double> AdvertiserCashbackLedger { get; }
}
