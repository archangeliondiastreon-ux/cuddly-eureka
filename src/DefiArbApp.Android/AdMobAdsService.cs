using Avalonia.Controls;
using DefiArbApp.Core.Models;
using DefiArbApp.Core.Services;
using Jc.AdMob.Avalonia;
using Jc.AdMob.Avalonia.Controls;

namespace DefiArbApp.Android;

/// <summary>
/// Anuncios en Android con Google AdMob via Jc.AdMob.Avalonia.Android (GMA Next-Gen).
/// El SDK se registra una sola vez en DefiArbAppApplication con .UseAdMob(...);
/// aca solo creamos el control banner y disparamos intersticiales.
/// Docs: https://github.com/jcsawyer/Jc.AdMob.Avalonia
/// </summary>
public class AdMobAdsService : IAdsService
{
    private BotSettings _settings = new();

    public void Initialize(BotSettings settings) => _settings = settings;

    /// <summary>Banner nativo de AdMob como control Avalonia (null si no hay Ad Unit ID).</summary>
    public Control? CreateBannerControl()
    {
        if (string.IsNullOrWhiteSpace(_settings.AdMobBannerId)) return null;
        return new BannerAd { UnitId = _settings.AdMobBannerId };
    }

    /// <summary>Carga y muestra un intersticial (reutiliza el Ad Unit ID configurado).</summary>
    public void ShowInterstitial()
    {
        if (string.IsNullOrWhiteSpace(_settings.AdMobBannerId)) return;
        try
        {
            var interstitial = AdMob.Current.Interstitial.Create(_settings.AdMobBannerId);
            interstitial.OnAdLoaded += (_, _) => interstitial.Show();
        }
        catch { /* SDK aun no inicializado: se reintenta en la proxima llamada */ }
    }

    /// <summary>
    /// Anuncio rewarded OPT-IN (alternativa al captcha en acciones sensibles).
    /// onRewarded se llama SOLO cuando el usuario completa el anuncio (OnUserEarnedReward).
    /// </summary>
    public void ShowRewarded(System.Action? onRewarded)
    {
        var unitId = string.IsNullOrWhiteSpace(_settings.AdMobRewardedId)
            ? _settings.AdMobBannerId
            : _settings.AdMobRewardedId;
        if (string.IsNullOrWhiteSpace(unitId)) return;
        try
        {
            var rewarded = AdMob.Current.Rewarded.Create(unitId);
            rewarded.OnUserEarnedReward += (_, _) => onRewarded?.Invoke();
            rewarded.OnAdLoaded += (_, _) => rewarded.Show();
        }
        catch { /* SDK aun no inicializado */ }
    }
}
