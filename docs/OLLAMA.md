# IA local con Ollama (gratis y privado)

Además de la API de Mistral (`MISTRAL_API_KEY`), la grulla puede correr con
**Ollama**: un modelo de lenguaje local, gratis, sin mandar datos a terceros.

## 1. Instalar Ollama

**Linux / macOS / Windows (WSL2 recomendado en Windows):**

```bash
curl -fsSL https://ollama.com/install.sh | sh
```

En Windows también se puede bajar el instalador desde [ollama.com](https://ollama.com).

## 2. Bajar un modelo y correr el server

```bash
ollama pull llama3.2        # modelo chico y rápido (~2 GB)
# opcionales: ollama pull mistral, ollama pull qwen2.5
ollama serve                # expone http://localhost:11434 (ya arranca solo tras la instalación)
```

Con GPU (NVIDIA/AMD) Ollama la usa sola y responde mucho más rápido; sin GPU funciona igual, más lento.

## 3. Conectar la app

La app lee dos variables de entorno (nunca hardcodeadas):

```bash
# Linux/macOS
export OLLAMA_ENDPOINT="http://localhost:11434"   # default, no hace falta ponerla
export OLLAMA_MODEL="llama3.2"                     # default, no hace falta ponerla
# en otro server:
export OLLAMA_ENDPOINT="http://TU_SERVER:11434"

dotnet run --project src/ShellFarming.Api
```

Windows PowerShell:
```powershell
$env:OLLAMA_MODEL="llama3.2"
dotnet run --project src\ShellFarming.Api
```

## 4. Prioridad de backends de IA

`AITradingService.SignalAsync` prueba en orden:
1. **Mistral** (si existe `MISTRAL_API_KEY`)
2. **Ollama** (si `OLLAMA_ENDPOINT` responde)
3. **Señal local** (skills de la grulla, sin IA externa)

Si Ollama está apagado o falta el modelo, la app no se cae: usa el siguiente backend.

## Reglas que no cambian

- `autoExecute = false`: la IA da señales, nunca ejecuta.
- Solo fondos de **tesorería**, BSC testnet 97, tope 20% por corrida.
- Privacidad: con Ollama local, ni el símbolo ni el contexto salen de tu máquina.
