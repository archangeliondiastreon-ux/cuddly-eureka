namespace DefiArbApp.Core.Services;

/// <summary>
/// Privacidad local-first (para usuarios "tacaños con el dinero pero no con el codigo"):
/// - PrivacyMode ON por defecto: la app no envia NADA hacia afuera salvo lo estrictamente
///   necesario para operar on-chain (RPC publico) y los feeds RSS configurados.
/// - Telemetria de uso: solo con opt-in explicito (TelemetryOptIn=false por defecto).
/// - Tracking (ATT en iOS / advertising ID en Android): DENEGADO por defecto.
/// - Tus datos viven en tu dispositivo (RAM + archivos locales cifrados); derechos de
///   exportar y borrar tus datos locales.
/// </summary>
public interface IPrivacyService
{
    /// <summary>Modo privacidad (local-first). Default ON.</summary>
    bool PrivacyMode { get; }
    /// <summary>Unico opt-in de envio de datos de uso anonimos. Default OFF.</summary>
    bool TelemetryOptIn { get; set; }
    /// <summary>Tracking de advertising (ATT/IDFA). Default: denegado.</summary>
    bool TrackingAuthorized { get; }
    void SetTrackingAuthorized(bool allowed);
    /// <summary>Exporta los datos locales del usuario (settings, host-state, cashback, partners) como JSON.</summary>
    string ExportLocalData();
    /// <summary>Borra los datos locales (NO toca la boveda cifrada de claves).</summary>
    void DeleteLocalData();
    string Describe();
}
