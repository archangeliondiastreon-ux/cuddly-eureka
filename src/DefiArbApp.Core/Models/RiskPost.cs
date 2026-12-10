namespace DefiArbApp.Core.Models;

public enum RiskCategory { Scam, ContractRisk, ExchangeRisk, Legal, MarketRisk, Other }

/// <summary>
/// Publicación del foro de riesgos (estilo reddit, pero para reportar posibles riesgos:
/// estafas, contratos riesgosos, riesgos de exchange, legales, de mercado).
/// El autor es un hash local (sin identidad). Las categorias Scam exigen EvidenceUrl.
/// Reglas: nada de odio (regla neutral), nada de doxxing, las afirmaciones de estafa
/// requieren evidencia verificable; 9 reportes ocultan la publicación localmente y
/// el fraude grave se denuncia por vía penal (nunca "multas privadas").
/// </summary>
public class RiskPost
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public string Body { get; set; } = "";
    public RiskCategory Category { get; set; } = RiskCategory.Other;
    /// <summary>Hash SHA-256 del install-id local: autor seudónimo, no identificable.</summary>
    public string AuthorHash { get; set; } = "";
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    public int UpVotes { get; set; }
    public int DownVotes { get; set; }
    public int Score => UpVotes - DownVotes;
    /// <summary>Obligatorio para categoría Scam (link a evidencia: tx, contrato, dominio).</summary>
    public string EvidenceUrl { get; set; } = "";
    public int ReportCount { get; set; }
    public bool Hidden { get; set; }
    public string Tags { get; set; } = "";
}
