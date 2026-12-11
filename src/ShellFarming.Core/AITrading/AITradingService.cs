namespace ShellFarming.Core.AITrading;

/// IA de trading: SOLO opera con fondos de tesoreria, en testnet, sin autoejecucion.
public class AITradingService
{
    public const bool autoExecute = false;

    public string Signal(string symbol)
    {
        try
        {
            var skill = AISkillRegistry.Skills[new Random().Next(AISkillRegistry.Skills.Length)];
            return $"senal {symbol}: {skill} (solo tesoreria, BSC testnet 97, autoExecute = false)";
        }
        catch { return "sin senal"; }
    }
}
