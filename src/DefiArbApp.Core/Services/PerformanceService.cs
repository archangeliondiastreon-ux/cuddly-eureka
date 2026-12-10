using System;
using System.Runtime;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using DefiArbApp.Core.Models;

namespace DefiArbApp.Core.Services;

/// <summary>Ver <see cref="IPerformanceService"/>.</summary>
public class PerformanceService : IPerformanceService
{
    public int LogicalCores => Environment.ProcessorCount;

    // No hay API cross-platform para nucleos fisicos; heuristica: con HT/SMT hay 2 hilos por nucleo.
    public int PhysicalCores => Math.Max(1, LogicalCores / 2);

    public long TotalMemoryBytes => GC.GetGCMemoryInfo().TotalAvailableMemoryBytes;

    public bool LowLatencyGcActive { get; private set; }

    /// <summary>Perfil de hardware efectivo: CPU pura usa todos los hilos; APU reserva hilos para la iGPU.</summary>
    public HardwareProfile Profile => HardwareProfileResolver.Resolve(AppServices.Settings.HardwareProfile);

    public string EffectiveHardwareProfile => HardwareProfileResolver.Name(Profile);

    /// <summary>Hilos logicos dedicada al trabajo CPU: en APU se descuentan los reservados a la iGPU/driver.</summary>
    public int EffectiveWorkerCores
    {
        get
        {
            var s = AppServices.Settings;
            return Profile == HardwareProfile.Apu
                ? Math.Max(1, LogicalCores - Math.Clamp(s.ApuReservedThreads, 0, LogicalCores - 1))
                : LogicalCores;
        }
    }

    public int EffectiveDegreeOfParallelism
    {
        get
        {
            var s = AppServices.Settings;
            if (!s.UseAllCores) return 1; // un solo hilo: modo "ahorro"
            var cap = s.MaxDegreeOfParallelism; // 0 = auto = todos los hilos usable
            return cap <= 0 ? EffectiveWorkerCores : Math.Clamp(cap, 1, EffectiveWorkerCores);
        }
    }

    public ParallelOptions CreateParallelOptions(CancellationToken ct = default) => new()
    {
        MaxDegreeOfParallelism = EffectiveDegreeOfParallelism,
        CancellationToken = ct
    };

    public void ApplyRuntimeTuning()
    {
        var s = AppServices.Settings;

        // ThreadPool: minimos altos para que los RPC (I/O) no esperen a que se liberen hilos.
        // Regla: 2 hilos de worker por nucleo usable, 1 de I/O por nucleo usable.
        // En modo APU se usan los hilos reservados a la iGPU, no los logicos totales.
        var cores = EffectiveWorkerCores;
        var minWorker = Math.Max(4, cores * 2);
        var minIo = Math.Max(4, cores);
        ThreadPool.SetMinThreads(minWorker, minIo);

        // GC de baja latencia mientras el motor esta corriendo (bot de trading = latencia critica).
        if (s.LowLatencyGc && !LowLatencyGcActive)
        {
            try
            {
                GCSettings.LatencyMode = GCLatencyMode.SustainedLowLatency;
                LowLatencyGcActive = true;
            }
            catch { /* plataforma que no lo soporta: se sigue con el GC por defecto */ }
        }

        WarmUpJit();
    }

    public void ReleaseRuntimeTuning()
    {
        if (!LowLatencyGcActive) return;
        try
        {
            GCSettings.LatencyMode = GCLatencyMode.Interactive;
            LowLatencyGcActive = false;
        }
        catch { }
    }

    /// <summary>
    /// JIT warm-up: precompila los metodos calientes antes del primer tick para evitar
    /// el costo de compilacion en plena corrida (tiered compilation compila estos stubs
    /// en Tier1 enseguida). Los PrepareMethod fallan en silencio si el runtime no lo permite.
    /// </summary>
    public void WarmUpJit()
    {
        TryPrepare(typeof(Web3Like).GetMethod(nameof(Web3Like.ToWei)));
        TryPrepare(typeof(ArbitrageScanner).GetMethod(nameof(ArbitrageScanner.StartAsync)));
        TryPrepare(typeof(TradingEngineService).GetMethod("TickAsync",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance));
        TryPrepare(typeof(NewsAnalystService).GetMethod(nameof(NewsAnalystService.ReviewLatestAsync)));

        // Ejercicio chico de los hot loops (aritmetica de precios y vectores SIMD) para
        // forzar la compilacion de los intrinsics de System.Numerics.Vector.
        var v = new System.Numerics.Vector<double>(1.0);
        double acc = 0;
        for (var i = 0; i < 1024; i++)
            acc += (v * new System.Numerics.Vector<double>(i + 1)).Length();
        GC.KeepAlive(acc);
    }

    private static void TryPrepare(System.Reflection.MethodInfo? m)
    {
        try { if (m != null) RuntimeHelpers.PrepareMethod(m.MethodHandle); }
        catch { /* warm-up best-effort */ }
    }

    public string Describe()
    {
        ThreadPool.GetMinThreads(out var w, out var io);
        ThreadPool.GetMaxThreads(out var maxW, out var maxIo);
        var mb = TotalMemoryBytes / (1024.0 * 1024.0);
        return
            $"Perfil hardware: {EffectiveHardwareProfile} | " +
            $"CPU: {PhysicalCores} nucleos fisicos (est.), {LogicalCores} hilos logicos, {EffectiveWorkerCores} hilos usable CPU | " +
            $"DOP efectivo: {EffectiveDegreeOfParallelism} (UseAllCores={AppServices.Settings.UseAllCores}, " +
            $"MaxDegreeOfParallelism={AppServices.Settings.MaxDegreeOfParallelism}) | " +
            $"ThreadPool min={w}/{io} max={maxW}/{maxIo} | " +
            $"GC: {(LowLatencyGcActive ? "SustainedLowLatency" : GCSettings.LatencyMode.ToString())} " +
            $"(ServerGC={GCSettings.IsServerGC}, ConcurrentGC={GCSettings.LatencyMode != GCLatencyMode.Batch}) | " +
            $"memoria disponible para GC: {mb:F0} MB | " +
            $"roles: {HardwareProfileResolver.RoleMap()}";
    }
}
