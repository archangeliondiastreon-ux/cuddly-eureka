using ShellFarming.Core.Motor;

namespace ShellFarming.Core.Trading;

/// <summary>
/// Bots de trading: SOLO fondos de tesoreria, BSC testnet 97,
/// autoExecute = false (siempre confirmacion manual),
/// tope 20% de la tesoreria por corrida.
/// </summary>
public class TradingBotService
{
    public const int BscTestnetChainId = 97;
    public const bool autoExecute = false;
    public const decimal TreasuryCapSharePerRun = 0.20m;

    public (bool ok, string msg) Run(AgencyProfile profile, decimal treasuryUsd)
    {
        try
        {
            if (autoExecute) return (false, "autoExecute deshabilitado por seguridad");
            var cap = Math.Min(profile.MaxUnitsPerRun, Math.Round(treasuryUsd * profile.MaxSharePerRun, 6));
            cap = Math.Min(cap, Math.Round(treasuryUsd * TreasuryCapSharePerRun, 6));
            if (cap <= 0m) return (false, "sin tope disponible en tesoreria");
            return (true,
                $"simulacion BSC testnet {BscTestnetChainId}: usaria hasta {cap} USD (tope {TreasuryCapSharePerRun * 100}% tesoreria, perfil {profile.Kind}). Requiere confirmacion manual.");
        }
        catch (Exception ex) { return (false, "error: " + ex.Message); }
    }
}
