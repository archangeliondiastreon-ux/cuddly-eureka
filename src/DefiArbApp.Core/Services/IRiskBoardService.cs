using DefiArbApp.Core.Models;

namespace DefiArbApp.Core.Services;

/// <summary>
/// Foro de RIESGOS estilo reddit: la comunidad publica posibles riesgos (estafas,
/// contratos riesgosos, exchanges, legales, mercado) con votos y evidencia.
/// - Local-first: se guarda en riskboard.json; se puede exportar (JSON/RSS) y sincronizar
///   desde una URL remota de la comunidad (opt-in, RiskBoardRemoteUrl).
/// - Seudónimo: el autor es un hash del install-id, no una identidad.
/// - Moderación: 9 reportes ocultan la publicación localmente; el fraude grave se
///   denuncia por vía penal (nunca multas privadas). Regla anti-odio neutral.
/// </summary>
public interface IRiskBoardService
{
    /// <summary>Umbral de reportes para ocultar una publicación (9 strikes).</summary>
    int ReportThreshold { get; }
    RiskPost AddPost(string title, string body, RiskCategory category, string evidenceUrl = "", string tags = "");
    /// <summary>Vota +1/-1 una publicación (un voto por publicación por instalación).</summary>
    bool Vote(string postId, int delta);
    bool Report(string postId, string reason);
    IReadOnlyList<RiskPost> List(RiskCategory? category = null, string sort = "top");
    string ExportJson();
    string ExportRss();
    /// <summary>Sync opt-in desde la URL remota (JSON como el de ExportJson). Devuelve cuántas publicaciones nuevas entraron.</summary>
    Task<int> SyncRemoteAsync(string? url = null);
}
