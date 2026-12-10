using System;
using Avalonia.Controls;
using DefiArbApp.Core.Models;

namespace DefiArbApp.Core.Services;

/// <summary>Ver <see cref="IAdsController"/>.</summary>
public class AdsController : IAdsController
{
    // Vistas donde JAMAS se muestran ads (onboarding, login, legales, acciones sensibles).
    private static readonly string[] SensitiveViews = { "Login", "Legal", "Terms", "RiskDisclosure", "Withdraw", "AutoExecute" };

    private bool _bannerVisible;
    private bool _sessionDismissed;
    private string _currentView = "";
    private DateTime _lastInterstitialUtc = DateTime.MinValue;
    private bool _everShownInterstitial;

    public event Action? OnBannerChanged;

    // AdsRequired ya exige tier Free + AdsEnabled; AdsApply es la puerta única para ads forzados.
    public bool AdsApply => AppServices.Settings.AdsEnabled && AppServices.Membership.AdsRequired;

    public bool BannerVisible => _bannerVisible && !_sessionDismissed && AdsApply && !IsSensitiveView;

    private bool IsSensitiveView => Array.Exists(SensitiveViews, v =>
        _currentView.Contains(v, StringComparison.OrdinalIgnoreCase));

    public Control? CreateBannerControl()
    {
        if (!BannerVisible) return null;
        var c = AppServices.AdsService.CreateBannerControl();
        if (c != null) ShowBanner();
        return c;
    }

    public void ShowBanner()
    {
        if (!BannerVisible) return;
        _bannerVisible = true;
        OnBannerChanged?.Invoke();
    }

    public void HideBanner()
    {
        if (!_bannerVisible) return;
        _bannerVisible = false;
        OnBannerChanged?.Invoke();
    }

    public void DismissBannerForSession()
    {
        _sessionDismissed = true;
        HideBanner();
    }

    public bool MaybeShowInterstitial(string reason)
    {
        var s = AppServices.Settings;
        if (!AdsApply) return false;
        if (IsSensitiveView) return false;
        if (s.AdsNonInvasive)
        {
            // Nunca en el primer arranque de la app (evitar interrumpir el onboarding).
            if (!_everShownInterstitial && WasFirstLaunchRecently()) return false;
            var cooldown = TimeSpan.FromMinutes(Math.Max(1, s.InterstitialCooldownMinutes));
            if (DateTime.UtcNow - _lastInterstitialUtc < cooldown) return false;
        }
        _lastInterstitialUtc = DateTime.UtcNow;
        _everShownInterstitial = true;
        AppServices.AdsService.ShowInterstitial();
        return true;
    }

    private static bool WasFirstLaunchRecently()
    {
        // Heurística simple: si el host-state todavía no existe, es arranque reciente.
        try { return !System.IO.File.Exists(AppServices.Master.StateFilePath); }
        catch { return false; }
    }

    /// <summary>
    /// Rewarded OPT-IN (VIP ads): el usuario inicia la acción explicitamente.
    /// Al completar el anuncio, una parte va al cashback del usuario y otra a la
    /// tesorería del token (ledger local). Nunca se muestra solo.
    /// </summary>
    public void ShowRewardedOptIn(Action? onRewarded, decimal estimatedRevenueUsd = 0.01m)
    {
        AppServices.AdsService.ShowRewarded(() =>
        {
            AppServices.Cashback.Accrue(estimatedRevenueUsd, "rewarded-opt-in");
            AppServices.TrackRecord.RecordAdRevenueShare("rewarded-opt-in", estimatedRevenueUsd);
            onRewarded?.Invoke();
        });
    }

    public void OnViewChanged(string viewName)
    {
        _currentView = viewName ?? "";
        if (IsSensitiveView) HideBanner(); // al entrar a login/legal el banner se cierra solo
        OnBannerChanged?.Invoke();
    }

    public string Describe()
    {
        var s = AppServices.Settings;
        return
            $"adsApply={AdsApply} (tier={AppServices.Settings.VipTier}, AdsEnabled={s.AdsEnabled}) | " +
            $"bannerVisible={BannerVisible} (cerradoPorSesion={_sessionDismissed}, vista={_currentView}) | " +
            $"intersticial: cooldown={s.InterstitialCooldownMinutes} min, ultimo={(_everShownInterstitial ? _lastInterstitialUtc.ToString("u") : "nunca")} | " +
            $"politica no invasiva={(s.AdsNonInvasive ? "ON: sin ads en login/legales, sin intersticial en primer arranque, rewarded solo opt-in" : "OFF")} | " +
            "VIP+: sin ads forzados; pueden optar por VIP ads rewarded con cashback. Nada de dark patterns de retención.";
    }
}
