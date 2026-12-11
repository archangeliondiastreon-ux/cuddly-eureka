namespace ShellFarming.Core.AITrading;

/// IA de trading: SOLO opera con fondos de tesoreria, en testnet, sin autoejecucion.
/// Si hay MISTRAL_API_KEY configurada, la grulla consulta la API de Mistral;
/// si no, usa la señal local. En ambos casos autoExecute = false.
public class AITradingService
{
    public const bool autoExecute = false;

    private readonly MistralAiService? _mistral;

    public AITradingService(MistralAiService? mistral = null)
    {
        _mistral = mistral;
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

    /// Señal potenciada por Mistral (requiere MISTRAL_API_KEY). Fallback a la local.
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
            return Signal(symbol);
        }
        catch { return Signal(symbol); }
    }
}
