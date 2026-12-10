using System.Text.Json;

namespace DefiArbApp.Core.Services;

/// <summary>
/// Implementación del carrier master service. Vive en Core para que todos los heads
/// (Desktop/Android/iOS) lo compartan; cada head lo arranca a su manera:
/// - Android: servicio foreground persistente (MasterForegroundService, StartSticky).
/// - Desktop: host en proceso + bandeja (cerrar la ventana no mata el motor).
/// Estado persistido en %LocalAppData%/DefiArbApp/host-state.json (solo datos no sensibles:
/// estrategias corriendo y últimas senales; jamas claves).
/// </summary>
public class MasterServiceHost : IMasterServiceHost
{
    private sealed class HostState
    {
        public bool Running { get; set; }
        public bool PaperOnly { get; set; } = true;
        public DateTime StartedAtUtc { get; set; }
        public Dictionary<string, TradeSignal> LastSignals { get; set; } = new();
    }

    public bool IsRunning { get; private set; }
    public string StateFilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "DefiArbApp", "host-state.json");

    public event Action<TradeSignal>? OnSignal;

    public void Start(bool paperOnly = true)
    {
        if (IsRunning) return;
        AppServices.Initialize();
        // Tuning de runtime: todos los nucleos/hilos, ThreadPool amplio, GC baja latencia, JIT warm-up
        AppServices.Performance.ApplyRuntimeTuning();
        var engine = AppServices.Engine;
        engine.OnSignal += HandleSignal;
        engine.Start(paperOnly);
        IsRunning = true;
        Persist(new HostState { Running = true, PaperOnly = paperOnly, StartedAtUtc = DateTime.UtcNow });
    }

    public void Stop()
    {
        if (!IsRunning) return;
        var engine = AppServices.Engine;
        engine.OnSignal -= HandleSignal;
        engine.Stop();
        AppServices.Performance.ReleaseRuntimeTuning();
        IsRunning = false;
        var st = Load();
        st.Running = false;
        Persist(st);
    }

    private void HandleSignal(TradeSignal sig)
    {
        // persistir última senal por estrategia (track record local, no sensible)
        var st = Load();
        st.LastSignals[sig.Strategy.ToString()] = sig;
        Persist(st);
        OnSignal?.Invoke(sig);
    }

    private HostState Load()
    {
        try
        {
            if (File.Exists(StateFilePath))
                return JsonSerializer.Deserialize<HostState>(File.ReadAllText(StateFilePath)) ?? new HostState();
        }
        catch { /* estado corrupto: se arranca de cero */ }
        return new HostState();
    }

    private void Persist(HostState st)
    {
        try
        {
            var dir = Path.GetDirectoryName(StateFilePath)!;
            Directory.CreateDirectory(dir);
            File.WriteAllText(StateFilePath, JsonSerializer.Serialize(st, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch { /* sin disco: el host sigue en memoria */ }
    }
}
