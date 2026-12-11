namespace ShellFarming.Core.AITrading;

/// <summary>
/// IA de trading: SOLO opera con fondos de tesoreria, en testnet, sin autoejecucion.
/// Backends de IA, en orden de prioridad:
///   1) Mistral (si hay MISTRAL_API_KEY)  2) Ollama local (OLLAMA_ENDPOINT/OLLAMA_MODEL)
///   3) señal local. En todos los casos autoExecute = false.
/// </summary>
public class AITradingService
{
    public const bool autoExecute = false;

    private readonly MistralAiService? _mistral;
    private readonly OllamaAiService? _ollama;

    public AITradingService(MistralAiService? mistral = null, OllamaAiService? ollama = null)
    {
        _mistral = mistral;
        _ollama = ollama;
    }

    public string Signal(string symbol)
    {
        try
        {
            var skill = AISkillRegistry.Skills[new Random().Next(AISkillRegistry.Skills.Length)];
            return $"senal {symbol}: {skill} (solo tesoreria, BSC testnet 97, autoExecute = false)";
        }
        catch { return "sin senal"; }
    }

    /// Señal potenciada por IA (Mistral si hay key; si no, Ollama local).
    /// Fallback a la local si no hay ningún backend disponible.
    public async Task<string> SignalAsync(string symbol, string context = "")
    {
        try
        {
            if (_mistral != null)
            {
                var ai = await _mistral.AskSignalAsync(symbol, context);
                if (!string.IsNullOrWhiteSpace(ai))
                    return $"senal {symbol} (Mistral): {ai} [solo tesoreria, testnet 97, autoExecute = false]";
            }
            if (_ollama != null)
            {
                var ai = await _ollama.AskSignalAsync(symbol, context);
                if (!string.IsNullOrWhiteSpace(ai))
                    return $"senal {symbol} (Ollama {_ollama.Model}): {ai} [solo tesoreria, testnet 97, autoExecute = false]";
            }
            return Signal(symbol);
        }
        catch { return Signal(symbol); }
    }
}
