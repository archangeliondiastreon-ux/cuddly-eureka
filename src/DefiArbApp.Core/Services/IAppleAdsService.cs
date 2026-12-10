namespace DefiArbApp.Core.Services;

/// <summary>
/// Apple Ads en iOS: atribucion SKAdNetwork + token de AdServices (AAAttribution).
/// - El token de atribucion (iOS 14.3+) se envia al ad network que patrocina la instalacion.
/// - SKAdNetwork reporta conversiones (ej. "usuario completo el onboarding") sin identificadores.
/// - ATT (App Tracking Transparency): por defecto NO pedimos tracking; ver PrivacyService.
/// En otras plataformas NullAppleAdsService.
/// </summary>
public interface IAppleAdsService
{
    /// <summary>True si la plataforma soporta Apple Ads (iOS 14.3+).</summary>
    bool IsSupported { get; }
    /// <summary>Token de atribucion de AdServices, o null si no hay / no aplica.</summary>
    string? GetAttributionToken();
    /// <summary>Registra la app para atribucion SKAdNetwork (llamar una vez al arranque).</summary>
    void RegisterForAttribution();
    /// <summary>Reporta una conversion SKAdNetwork (conversionValue 0..63, sin datos de usuario).</summary>
    void ReportConversion(int conversionValue, string? coarseValue = null);
    string? LastError { get; }
}

/// <summary>Implementacion nula para plataformas sin Apple Ads.</summary>
public class NullAppleAdsService : IAppleAdsService
{
    public bool IsSupported => false;
    public string? GetAttributionToken() => null;
    public void RegisterForAttribution() { }
    public void ReportConversion(int conversionValue, string? coarseValue = null) { }
    public string? LastError => null;
}
