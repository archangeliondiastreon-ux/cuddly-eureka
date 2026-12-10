using System;
using Avalonia.Controls;

namespace DefiArbApp.Core.Services;

/// <summary>
/// Controlador del CICLO DE VIDA de la publicidad: asegura que los anuncios se abran y
/// cierren bien, y que NUNCA sean invasivos ni usen dark patterns de retención.
/// Política (AdsNonInvasive=true por defecto):
/// - Banner solo en vistas de contenido (no en Login/Términos/acciones sensibles).
/// - Intersticial con cooldown (InterstitialCooldownMinutes, default 30) y jamas en el
///   primer arranque ni durante el onboarding.
/// - El botón "cerrar anuncio" oculta el banner POR SESIÓN (no vuelve a aparecer hasta reabrir la app).
/// - Rewarded SIEMPRE opt-in (el usuario toca el botón), etiquetado como anuncio.
/// - VIP+ (tier != Free) no ven ads forzados; pueden optar por "VIP ads" rewarded que
///   acreditan cashback (monetización voluntaria, no retención forzada).
/// </summary>
public interface IAdsController
{
    /// <summary>True si aplican ads forzados (Free + AdsEnabled). VIP+ => false.</summary>
    bool AdsApply { get; }
    bool BannerVisible { get; }
    event Action? OnBannerChanged;
    /// <summary>Devuelve el control del banner, o null si no debe mostrarse ahora.</summary>
    Control? CreateBannerControl();
    void ShowBanner();
    void HideBanner();
    /// <summary>Cierra el anuncio por el resto de la sesión (botón X del banner).</summary>
    void DismissBannerForSession();
    /// <summary>Intersticial con cooldown y política no invasiva; devuelve true si se mostró.</summary>
    bool MaybeShowInterstitial(string reason);
    /// <summary>Rewarded opt-in (VIP ads / alternativa a captcha). onRewarded solo si el usuario completó el anuncio.</summary>
    void ShowRewardedOptIn(Action? onRewarded, decimal estimatedRevenueUsd = 0.01m);
    /// <summary> avisa en qué vista estamos: login/legal => se oculta el banner.</summary>
    void OnViewChanged(string viewName);
    string Describe();
}
