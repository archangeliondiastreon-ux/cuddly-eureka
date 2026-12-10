namespace DefiArbApp.Core.Services;

/// <summary>
/// Carrier "master service" (estilo servicios de Google en Android): hospeda el motor de
/// trading, el analista de noticias y el escaner como proceso de larga duración,
/// INDEPENDIENTE de la UI (Avalonia). La UI puede cerrarse, romperse o reabrirse sin
/// perder el servicio: al reabrir, la app se re-engancha a los eventos del host.
/// El estado (estrategias corriendo + últimas senales) se persiste en disco para
/// recuperarse tras un reinicio del proceso.
/// </summary>
public interface IMasterServiceHost
{
    bool IsRunning { get; }
    string StateFilePath { get; }
    event Action<TradeSignal>? OnSignal;
    /// <summary>Arranca el host. Por defecto solo PAPER (senales); live requiere AutoExecute + contrato.</summary>
    void Start(bool paperOnly = true);
    void Stop();
}
