namespace DefiArbApp.Core.Models;

/// <summary>
/// Proyecto de terceros que paga un fee por aparecer en la seccion de
/// patrocinados. NUNCA se muestran proyectos no verificados:
/// el contrato debe existir on-chain y el aviso debe llevar badge
/// "Patrocinado" + disclaimer de riesgo (ver SponsoredService).
/// </summary>
public class SponsoredProject
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = "";
    public string Tagline { get; set; } = "";
    public string Url { get; set; } = "";
    public string? ContractAddress { get; set; }  // si es un token/contrato, se verifica on-chain
    public string? AuditUrl { get; set; }         // link al informe de auditoria
    public bool Verified { get; set; }            // true solo si paso la verificacion
    public bool Active { get; set; } = true;
    public double FeePaidUsd { get; set; }        // fee cobrado por el espacio
    /// <summary>Identificador del anunciante (email o hash): para su cashback de anunciante.</summary>
    public string AdvertiserId { get; set; } = "";
    public long Impressions { get; set; }
    public long Clicks { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
