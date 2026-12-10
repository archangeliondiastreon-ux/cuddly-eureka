namespace DefiArbApp.Core.Services;

/// <summary>
/// Dispatcher del proceso master (`trader serve`): cada poll revisa la cola de
/// solicitudes (ITradingRequestQueue) y ejecuta la próxima debida con el motor
/// (ITradingEngine), una a la vez, escribiendo las senales en el log de la solicitud.
/// </summary>
public interface IRequestDispatcher
{
    bool IsRunning { get; }
    /// <summary>ID de la solicitud que está corriendo ahora, o null.</summary>
    string? CurrentRequestId { get; }
    void Start(int pollMs = 2000);
    void Stop();
}
