using System.Threading;
using System.Threading.Tasks;

namespace DefiArbApp.Core.Services;

/// <summary>
/// Rendimiento: aprovechar TODOS los nucleos e hilos logicos del CPU y afinar el JIT/GC.
/// - DOP (grado de paralelismo) = Environment.ProcessorCount salvo que se fije un tope.
/// - ThreadPool con min-threads alto para no frenar el I/O de RPC con pocas tareas.
/// - GC en modo baja latencia mientras corre el bot.
/// - Warm-up del JIT en los hot paths (matematica de precios, conversion a wei, hashing).
/// En iOS Apple restringe el JIT (AOT obligatorio); el tuning de hilos y GC aplica igual.
/// </summary>
public interface IPerformanceService
{
    /// <summary>Hilos logicos del CPU (Environment.ProcessorCount).</summary>
    int LogicalCores { get; }
    /// <summary>Estimacion de nucleos fisicos (heuristica: la mitad si hay HT/SMT).</summary>
    int PhysicalCores { get; }
    /// <summary>Memoria total disponible para el GC.</summary>
    long TotalMemoryBytes { get; }
    /// <summary>True si el GC esta en modo baja latencia.</summary>
    bool LowLatencyGcActive { get; }
    /// <summary>DOP efectivo: todos los cores salvo UseAllCores=false o tope configurado.</summary>
    int EffectiveDegreeOfParallelism { get; }
    /// <summary>Perfil de hardware efectivo (CPU pura vs APU), resuelto desde settings/env.</summary>
    string EffectiveHardwareProfile { get; }
    /// <summary>Hilos logicos usable para trabajo CPU tras reservar los de la iGPU en modo APU.</summary>
    int EffectiveWorkerCores { get; }
    /// <summary>ParallelOptions listos para Parallel.ForEachAsync con el DOP efectivo.</summary>
    ParallelOptions CreateParallelOptions(CancellationToken ct = default);
    /// <summary>Aplica tuning de runtime (ThreadPool + GC + JIT warmup). Llamar al arrancar el motor.</summary>
    void ApplyRuntimeTuning();
    /// <summary>Vuelve el GC a modo interactivo. Llamar al detener el motor.</summary>
    void ReleaseRuntimeTuning();
    /// <summary>Precompila (JIT warm-up) los hot paths.</summary>
    void WarmUpJit();
    /// <summary>Resumen legible para CLI/UI: cores, hilos, GC, DOP, memoria.</summary>
    string Describe();
}
