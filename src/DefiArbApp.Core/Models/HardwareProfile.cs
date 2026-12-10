namespace DefiArbApp.Core.Models;

/// <summary>
/// Perfil de hardware para el tuning de rendimiento.
/// - CpuOnly: maquina solo CPU (sin GPU integrada que robe hilos/memoria): usa TODOS los hilos logicos.
/// - Apu: APU (ej. AMD Ryzen con Radeon integrada): la iGPU comparte RAM y threads con la CPU,
///   asi que se reservan hilos para el driver/GPU y baja el DOP efectivo.
/// - Auto: se resuelve desde settings o la variable de entorno DEFARB_HW_PROFILE (apu|cpu);
///   por defecto CpuOnly porque no hay API cross-platform para detectar una APU.
///
/// Mapa de roles del silicio (modelo del ecosistema):
/// - GPU (dGPU, o la iGPU dentro de una APU): el MANAGER. Cuantifica todo, guia el mapa
///   (render, DLSS/FSR, IA generativa); la consola se maneja con la GPU.
/// - CPU: el PENSAMIENTO. Es la que se mueve: corre la logica del bot (arbitraje, firmas, ruteo).
/// - NPU: la REACCION. Inferencia de IA con latencia minima (deteccion de oportunidades en tiempo real).
/// - APU (CPU + iGPU en el mismo paquete): la PLANIFICADORA. Reparte hilos y memoria entre la CPU
///   (pensamiento) y la iGPU (manager/grafico) para que el conjunto quede hyper-optimo, fino, prime.
///   En modo Apu, los ApuReservedThreads son para la iGPU (manager) y el resto para la CPU (pensamiento).
/// </summary>
public enum HardwareProfile
{
    Auto = 0,
    CpuOnly = 1,
    Apu = 2
}

public static class HardwareProfileResolver
{
    /// <summary>Resuelve el perfil efectivo: env DEFARB_HW_PROFILE primero, despues settings, despues CpuOnly.</summary>
    public static HardwareProfile Resolve(string? configured)
    {
        var env = Environment.GetEnvironmentVariable("DEFARB_HW_PROFILE");
        if (!string.IsNullOrWhiteSpace(env))
        {
            if (env.Equals("apu", StringComparison.OrdinalIgnoreCase)) return HardwareProfile.Apu;
            if (env.Equals("cpu", StringComparison.OrdinalIgnoreCase)) return HardwareProfile.CpuOnly;
        }
        if (Enum.TryParse<HardwareProfile>(configured, true, out var p) && p != HardwareProfile.Auto)
            return p;
        return HardwareProfile.CpuOnly; // default seguro: CPU pura
    }

    public static string Name(HardwareProfile p) => p switch
    {
        HardwareProfile.Apu => "APU (iGPU compartida: hilos reservados para GPU/driver)",
        HardwareProfile.CpuOnly => "CPU pura (se usan todos los hilos logicos)",
        _ => "Auto"
    };

    /// <summary>Mapa de roles del silicio: GPU=manager, CPU=pensamiento, NPU=reaccion, APU=planifica (prime).</summary>
    public static string RoleMap() =>
        "GPU=manager (cuantifica todo, guia el mapa, DLSS) | " +
        "CPU=pensamiento (se mueve: logica del bot) | " +
        "NPU=reaccion (IA en tiempo real) | " +
        "APU=planifica (reparte CPU/iGPU, modo hyper-optimo prime)";
}
