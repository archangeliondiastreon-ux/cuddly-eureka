using System;
using Avalonia.Controls;
using DefiArbApp.Core.Models;

namespace DefiArbApp.Core.Services;

/// <summary>
/// Servicio de anuncios (AdMob en Android via Jc.AdMob.Avalonia.Android;
/// en desktop/iOS un placeholder hasta habilitar la red equivalente).
/// El head de cada plataforma registra AppServices.AdsService al iniciar.
/// </summary>
public interface IAdsService
{
    /// <summary>Inicializa el SDK con los IDs configurados.</summary>
    void Initialize(BotSettings settings);

    /// <summary>Devuelve el control nativo del banner, o null si no hay red disponible.</summary>
    Control? CreateBannerControl();

    /// <summary>Muestra un intersticial (si la red lo soporta y el usuario es Free).</summary>
    void ShowInterstitial();

    /// <summary>
    /// Anuncio rewarded OPT-IN (ej. alternativa al captcha en acciones sensibles).
    /// onRewarded se invoca SOLO si el usuario completo el anuncio voluntariamente.
    /// Nunca debe usarse para disfrazar anuncios de captcha ni inducir clicks.
    /// </summary>
    void ShowRewarded(Action? onRewarded);
}

/// <summary>Implementacion nula para plataformas sin red de ads habilitada.</summary>
public class NullAdsService : IAdsService
{
    public void Initialize(BotSettings settings) { }
    public Control? CreateBannerControl() => null;
    public void ShowInterstitial() { }
    public void ShowRewarded(Action? onRewarded) { }
}
