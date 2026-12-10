namespace DefiArbApp.Core.Models;

/// <summary>
/// Partner integrado (DEX/CEX/feed/ads). Los partners son servicios externos que la app
/// puede usar con opt-in del usuario: precios, ads (Piperer Net Master) y links de referido.
/// Nunca se envian datos del usuario al partner salvo que el usuario lo apruebe (PrivacyMode).
/// </summary>
public class PartnerInfo
{
    public string Name { get; set; } = "";
    /// <summary>dex | cex | pricefeed | ads | analytics</summary>
    public string Kind { get; set; } = "";
    public string ApiBaseUrl { get; set; } = "";
    /// <summary>Link con codigo de referido del proyecto (ej. exchange con programa de afiliados).</summary>
    public string ReferralUrl { get; set; } = "";
    /// <summary>Comision del partner para el proyecto, en bps (100 bps = 1%).</summary>
    public int CommissionBps { get; set; }
    public bool Enabled { get; set; } = true;
    public string Notes { get; set; } = "";
}

/// <summary>Entrada del ledger de referidos/comisiones. Solo guarda hashes, nunca emails.</summary>
public class ReferralEntry
{
    public DateTime Utc { get; set; } = DateTime.UtcNow;
    /// <summary>Hash SHA-256 del identificador local del referido (no reversible, no es el email).</summary>
    public string ReferredUserHash { get; set; } = "";
    public string PartnerName { get; set; } = "";
    public decimal CommissionAmount { get; set; }
    public string Currency { get; set; } = "REYNA"; // tesoreria del ecosistema; settlement on-chain coming soon
    public bool Settled { get; set; }
}
