# Perfiles de hardware: CPU pura vs APU

## 0. Mapa de roles del silicio

Antes de los perfiles, el modelo conceptual: cada unidad de silicio tiene un rol.

| Unidad | Rol | Qué hace en la consola |
|--------|-----|------------------------|
| **GPU** (dGPU, o la iGPU dentro de una APU) | **Manager** | Cuantifica todo y guía el mapa: render, DLSS/FSR, IA generativa. La consola se maneja con la GPU. |
| **CPU** | **Pensamiento** | Es la que se mueve: corre la lógica del bot (arbitraje, firmas, ruteo,cuotas). |
| **NPU** | **Reacción** | Inferencia de IA con latencia mínima: reacción inmediata (detección de oportunidades en tiempo real). |
| **APU** (CPU + iGPU en el mismo paquete) | **Planificadora** | Reparte hilos y memoria entre la CPU (pensamiento) y la iGPU (manager/gráfico) para que el conjunto quede **hyper-óptimo, fino, prime**. |

Consecuencia práctica para la app: en modo `Apu` los `ApuReservedThreads` son para la iGPU (el manager, que también renderiza), y el resto de los hilos queda para la CPU (el pensamiento, que es la que mueve el bot). En modo `CpuOnly` no hay iGPU compitiendo, así que la CPU usa todos sus hilos como pensamiento puro.

El rendimiento de la app se adapta al hardware con un **perfil de hardware**:

| Perfil | ¿Cuándo usarlo? | Qué hace |
|--------|-----------------|----------|
| **CpuOnly** (default) | PC de escritorio / servidor solo CPU, o notebook con dGPU dedicada | Usa **todos los hilos lógicos** (`Environment.ProcessorCount`) para DOP y ThreadPool. |
| **Apu** | Notebook/mini-PC con **APU** (ej. AMD Ryzen 5/7 con Radeon integrada): la iGPU comparte RAM y threads con la CPU | Reserva `ApuReservedThreads` (default **2**) hilos para el driver/GPU y calcula DOP/ThreadPool sobre `LogicalCores - ApuReservedThreads`. |
| **Auto** | No sabés qué hardware tenés | Resuelve desde la env `DEFARB_HW_PROFILE=apu\|cpu`; si no está, cae en `CpuOnly` (default seguro, porque no hay API cross-platform para detectar APU). |

---

## 1. Cómo se configura

**Settings** (`settings.json` / `settings.example.json`):

```json
{
  "HardwareProfile": "Auto",
  "ApuReservedThreads": 2
}
```

**Variable de entorno** (pisa a settings, útil para una laptop con APU sin tocar settings):

```bash
export DEFARB_HW_PROFILE=apu     # o cpu
```

**CLI**:

```bash
trader perf                  # muestra el perfil efectivo, cores, DOP, GC, ThreadPool
trader perf set apu 2        # modo APU reservando 2 hilos para la iGPU
trader perf set cpu          # modo CPU pura (todos los hilos)
trader perf set auto         # vuelve a Auto
```

---

## 2. Qué cambia en cada perfil (PerformanceService)

| Parámetro | CpuOnly | Apu |
|-----------|---------|-----|
| `EffectiveWorkerCores` | `LogicalCores` | `max(1, LogicalCores - ApuReservedThreads)` |
| `EffectiveDegreeOfParallelism` (DOP) | `EffectiveWorkerCores` (o `MaxDegreeOfParallelism` si > 0) | igual, pero sobre los hilos reservados |
| `ThreadPool.SetMinThreads` | `minWorker = 2 x cores`, `minIo = 1 x cores` | igual, pero con `cores = EffectiveWorkerCores` |
| GC `SustainedLowLatency` | igual en ambos (si `LowLatencyGc=true`) | igual |
| JIT warm-up (`RuntimeHelpers.PrepareMethod`) | igual en ambos | igual |

La idea (según el mapa de roles de la sección 0): en una APU, la iGPU es el manager y la CPU el pensamiento. Los hilos que le das al trading se los sacás a la iGPU (que también los usa para renderizar el mapa); reservar 2 hilos evita que el scheduler ahogue al manager gráfico y, de paso, al bot. En CPU pura no hay manager integrado compitiendo, así que todos los hilos son pensamiento.

---

## 3. Por qué no se detecta la APU automático

.NET no expone una API cross-platform para saber si hay iGPU integrada (APU) o dGPU. En Windows se podría consultar WMI (`Win32_VideoController`), pero eso rompe el modelo cross-platform (Linux/macOS/Android/iOS). Por eso el default es `CpuOnly` y el modo APU se elige a mano (settings, env o `trader perf set apu`).

---

## 4. Reglas prácticas

- **PC con dGPU dedicada** (RTX/Radeon dedicada): dejá `CpuOnly`, la GPU no compite por los mismos threads.
- **Notebook con APU** (Ryzen 4000/5000/7000/8000, Intel Iris Xe en CPU): `apu` con `ApuReservedThreads=2` (subí a 3 o 4 si ves stuttering gráfico mientras corre el bot).
- **Servidor headless**: `cpu`, todos los hilos.
- El DOP manual (`MaxDegreeOfParallelism > 0`) siempre se clampa a `EffectiveWorkerCores`, así que nunca te pasás del tope del perfil.
- `UseAllCores=false` fuerza DOP=1 (modo ahorro) en cualquier perfil.

---

## 5. Ver el estado actual

```bash
trader perf
```

Salida típica en APU (8 hilos lógicos, 2 reservados):

```
Perfil hardware: APU (iGPU compartida: hilos reservados para GPU/driver) | CPU: 4 nucleos fisicos (est.), 8 hilos logicos, 6 hilos usable CPU | DOP efectivo: 6 ... | ThreadPool min=12/6 ... | GC: SustainedLowLatency ... | roles: GPU=manager (cuantifica todo, guia el mapa, DLSS) | CPU=pensamiento (se mueve: logica del bot) | NPU=reaccion (IA en tiempo real) | APU=planifica (reparte CPU/iGPU, modo hyper-optimo prime)
Roles del silicio: GPU=manager ... | CPU=pensamiento ... | NPU=reaccion ... | APU=planifica ...
```

En CPU pura (8 hilos): `DOP efectivo: 8`, `ThreadPool min=16/8`.
