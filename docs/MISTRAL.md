# Conectar tu API de Mistral (La Plateforme)

La IA de trading de Shell Farming App (la "grulla") puede usar tu propia API key de
Mistral para dar señales. **Nunca se autoejecuta nada**: `autoExecute = false`,
solo tesorería, BSC testnet 97, tope 20% de tesorería por corrida.

## 1. Crear la API key

1. Entrá a [console.mistral.ai](https://console.mistral.ai) con tu cuenta.
2. Sección **API keys** → **Create new key**.
3. Copiá la key (empieza con `...`) y guardala en un gestor de contraseñas.

## 2. Configurar la key (NUNCA en el código)

La app lee solo la variable de entorno `MISTRAL_API_KEY`:

**Linux / macOS:**
```bash
export MISTRAL_API_KEY="tu-key-aqui"
dotnet run --project src/ShellFarming.Trader
```

**Windows (PowerShell):**
```powershell
$env:MISTRAL_API_KEY="tu-key-aqui"
dotnet run --project src\ShellFarming.Trader
```

**Windows (CMD):**
```cmd
set MISTRAL_API_KEY=tu-key-aqui
dotnet run --project src\ShellFarming.Trader
```

Si la variable no está, la app usa la señal local igualmente (fallback), así que
funciona con o sin key.

## 3. Dónde se usa

- `src/ShellFarming.Core/AITrading/MistralAiService.cs`: cliente HTTP a
  `https://api.mistral.ai/v1/chat/completions` (modelo `mistral-small-latest`).
- `AITradingService.SignalAsync(symbol, contexto)`: primero intenta Mistral y
  cae a la señal local si no hay key, no hay red o hay error.

## Reglas de seguridad

- La key vive solo en la variable de entorno; `.gitignore` excluye secretos y
  nunca se loguea.
- Las señales son solo sobre **tesorería** en testnet; no son asesoría financiera
  para usuarios y nunca se ejecutan solas.
- Podés limitar gasto en la consola de Mistral (usage limits / rate limits).

## En Vibe (este chat)

El conector `mistral_mcp` ya está conectado en Vibe, así que este asistente ya
usa la plataforma de Mistral por su cuenta; no necesitás configurar nada acá.
