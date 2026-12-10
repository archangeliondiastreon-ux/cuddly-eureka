using System;
using System.Collections.Generic;
using System.Linq;
using DefiArbApp.Core.Models;

namespace DefiArbApp.Core.Services;

/// <summary>Ver <see cref="IMembershipService"/>.</summary>
public class MembershipService : IMembershipService
{
    public IReadOnlyList<VipPlan> Plans { get; } = VipPlan.DefaultPlans();

    public VipTier CurrentTier => AppServices.Settings.VipTier;

    public VipPlan CurrentPlan => Plans.First(p => p.Tier == CurrentTier);

    /// <summary>Modo cero riesgo: por defecto true; el usuario lo desactiva bajo su responsabilidad
    /// (y aun asi live exige AutoExecute + contrato desplegado + términos aceptados).</summary>
    public bool ZeroRiskMode => AppServices.Settings.ZeroRiskMode;

    public bool CanRunLive =>
        !ZeroRiskMode
        && AppServices.Settings.AutoExecute
        && !string.IsNullOrWhiteSpace(AppServices.Settings.ContractAddress)
        && AppServices.Settings.AcceptedTermsVersion >= 1;

    public bool AdsRequired => CurrentTier == VipTier.Free && AppServices.Settings.AdsEnabled;

    /// <summary>Noticias VIP: tiers != Free suman feeds extra (NewsFeedsVip) y ven el digest.</summary>
    public bool VipNewsEnabled => CurrentTier != VipTier.Free;

    /// <summary>Cantidad de noticias del digest según tier (Free=1, VIP+=10).</summary>
    public int MaxNewsItems => VipNewsEnabled ? 10 : 1;

    public int MaxPairs => CurrentTier switch
    {
        VipTier.Free => 1,
        VipTier.Premium => 3,
        VipTier.Pro => 10,
        VipTier.Prime => 20,
        _ => int.MaxValue // Deluxe y VIP: ilimitados
    };

    public int CashbackBonusBps => CurrentTier switch
    {
        VipTier.Free => 0,
        VipTier.Premium => 200,   // +2%
        VipTier.Pro => 500,       // +5%
        VipTier.Prime => 800,     // +8%
        VipTier.Deluxe => 1200,   // +12%
        VipTier.Vip => 2000,      // +20%
        VipTier.Elite => 3000,    // +30%
        _ => 0
    };

    /// <summary>True si el tier es Elite (insignia dorada en la UI).</summary>
    public bool IsElite => CurrentTier == VipTier.Elite;

    public string DescribePerks()
    {
        var p = CurrentPlan;
        return $"tier={p.Tier} ({p.Name}, USD {p.MonthlyPriceUsd}/mes) | zeroRisk={(ZeroRiskMode ? "ON (solo paper)" : "OFF")} | " +
               $"live={(CanRunLive ? "permitido (AutoExecute+contrato+tierminos)" : "bloqueado")} | ads={(AdsRequired ? "sí (no invasivos)" : "no forzados; VIP ads rewarded opt-in con cashback")} | " +
               $"maxPares={(MaxPairs == int.MaxValue ? "ilimitados" : MaxPairs.ToString())} | cashback extra={CashbackBonusBps} bps | " +
               $"noticiasVIP={(VipNewsEnabled ? $"sí (digest de {MaxNewsItems} noticias + feeds extra)" : "no")} | elite={(IsElite ? "SÍ, insignia dorada activa" : "no")} | " +
               $"beneficios: {string.Join("; ", p.Benefits)}. Ningun plan promete ganancias.";
    }
}
