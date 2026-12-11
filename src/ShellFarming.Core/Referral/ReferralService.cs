namespace ShellFarming.Core.Referral;

/// Bono de referido: 10% pagado por la TESORERIA (no por el referido),
/// tope 50 USD, 1 solo nivel.
public class ReferralService
{
    public const decimal BonusShare = 0.10m;
    public const decimal CapUsd = 50m;
    public const int MaxLevels = 1;

    public decimal Bonus(decimal referredEarningsUsd) =>
        Math.Min(Math.Round(referredEarningsUsd * BonusShare, 6), CapUsd);
}
