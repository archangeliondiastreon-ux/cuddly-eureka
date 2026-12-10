using DefiArbApp.Core.Models;

namespace DefiArbApp.Core.Services;

/// <summary>
/// Cola de solicitudes de trading algoritmico (estilo queue de trabajos):
/// el CLI encola (`trader request ...`) y el proceso master (`trader serve`)
/// consume. Persiste en ~/.defiarbapp/trader/requests/&lt;id&gt;.json (+ &lt;id&gt;.log).
/// </summary>
public interface ITradingRequestQueue
{
    string RequestsDir { get; }
    TradingRequest Enqueue(TradingRequest req);
    IReadOnlyList<TradingRequest> List(bool includeFinished = true);
    TradingRequest? Get(string id);
    void UpdateStatus(string id, string status, string? note = null);
    bool Cancel(string id);
    /// <summary>Próxima solicitud pendiente y debida (FIFO), o null.</summary>
    TradingRequest? NextDue();
    string LogPath(string id);
    void AppendLog(string id, string line);
}
