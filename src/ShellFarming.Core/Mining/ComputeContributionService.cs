namespace ShellFarming.Core.Mining;

/// Aporte de computo del dispositivo: SOLO con WiFi + cargando.
/// Tope 0.50 USD/dia. Cancelable en cualquier momento.
public class ComputeContributionService
{
    public const decimal DailyCapUsd = 0.50m;
    private readonly HashSet<string> _active = new();

    public (bool ok, string msg) Start(string userId, bool wifi, bool charging)
    {
        try
        {
            if (!wifi || !charging) return (false, "requiere WiFi + cargando");
            _active.Add(userId);
            return (true, $"aporte activo (tope {DailyCapUsd} USD/dia)");
        }
        catch (Exception ex) { return (false, "error: " + ex.Message); }
    }

    public bool Cancel(string userId) => _active.Remove(userId);

    public decimal TodayUsd(string userId) => _active.Contains(userId) ? DailyCapUsd : 0m;
}
