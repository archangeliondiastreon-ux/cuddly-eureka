using ShellFarming.Core.Motor;

namespace ShellFarming.Core.Trading;

/// <summary>
/// Bots de trading: SOLO fondos de tesoreria, BSC testnet 97,
/// autoExecute = false (siempre confirmacion manual),
/// tope 20% de la tesoreria por corrida.
/// Estrategia "si esta rojo, compra y vende despues" = buy the dip,
/// solo como SENAL: nunca se ejecuta solo.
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

    /// Senal buy-the-dip sobre velas: si hay ROJO (miedo alto) y el precio esta
    /// cerca del soporte tecnico, senal de COMPRA; vender despues hacia la
    /// resistencia. Si hay verde extremo cerca de la resistencia, senal de VENTA.
    /// SOLO tesoreria, testnet 97, autoExecute = false, tope 20% por corrida.
    public string BuyTheDipSignal(List<Candle> candles, ChartService chart)
    {
        try
        {
            if (candles == null || candles.Count == 0) return "sin velas";
            var fear = chart.FearGreed(candles);
            var (support, resistance) = chart.Levels(candles);
            var last = candles[candles.Count - 1];
            var baseTail = $"SOLO tesoreria, BSC testnet {BscTestnetChainId}, autoExecute = {autoExecute}, tope {TreasuryCapSharePerRun * 100}% por corrida. Requiere confirmacion manual.";
            if (fear <= 25 && support > 0m && last.C <= support * 1.01m)
                return $"COMPRAR (senal, no ejecucion): miedo {fear}/100 (rojo), precio {last.C} cerca del soporte {support}. Plan: vender despues hacia la resistencia {resistance}. {baseTail}";
            if (fear >= 75 && resistance > 0m && last.C >= resistance * 0.99m)
                return $"VENDER (senal, no ejecucion): codicia {fear}/100 (verde), precio {last.C} cerca de la resistencia {resistance}. {baseTail}";
            return $"AGUANTAR: miedo {fear}/100, soporte {support}, resistencia {resistance}. {baseTail}";
        }
        catch (Exception ex) { return "sin senal: " + ex.Message; }
    }
}
