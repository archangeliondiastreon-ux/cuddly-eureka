using DefiArbApp.Core.Models;

namespace DefiArbApp.Core.Services;

/// <summary>
/// Programa de partners: registro de servicios asociados (DEX, feeds, red de ads Piperer Net,
/// exchanges con programa de referidos) + referido de usuarios con ledger local de comisiones.
/// Privacidad: el referido se identifica solo por hash; no se envia nada al partner sin opt-in.
/// </summary>
public interface IPartnerService
{
    IReadOnlyList<PartnerInfo> Partners { get; }
    /// <summary>Codigo de referido propio (se genera una vez y se guarda local).</summary>
    string MyReferralCode { get; }
    /// <summary>Link de referido para un partner puntual, con nuestro codigo.</summary>
    string ReferralLink(string partnerName);
    void RegisterPartner(PartnerInfo p);
    PartnerInfo? Find(string name);
    /// <summary>Anota una comision de referido en el ledger local (paper hasta settlement on-chain).</summary>
    void RecordReferral(string partnerName, string referredUserHash, decimal commissionAmount);
    IReadOnlyList<ReferralEntry> ReferralLedger { get; }
    decimal PendingCommissions { get; }
}
