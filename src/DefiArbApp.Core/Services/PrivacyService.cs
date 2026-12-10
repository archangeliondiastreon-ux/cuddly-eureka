using System;
using System.IO;
using System.Text;
using System.Text.Json;

namespace DefiArbApp.Core.Services;

/// <summary>Ver <see cref="IPrivacyService"/>.</summary>
public class PrivacyService : IPrivacyService
{
    private static string DataDir => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "DefiArbApp");

    // Claves conocidas de archivos locales NO sensibles (la boveda de claves queda fuera a propósito).
    private static readonly string[] LocalFiles = { "settings.json", "host-state.json", "cashback.json", "partners.json" };

    public bool PrivacyMode => AppServices.Settings.PrivacyMode;

    public bool TelemetryOptIn
    {
        get => AppServices.Settings.TelemetryOptIn;
        set { AppServices.Settings.TelemetryOptIn = value; AppServices.SaveSettings(); }
    }

    // ATT/IDFA: denegado por defecto; solo se concede con opt-in explicito del usuario.
    public bool TrackingAuthorized { get; private set; }

    // El tracking jamas es necesario para usar la app; si PrivacyMode esta ON, el flag queda en false.
    public void SetTrackingAuthorized(bool allowed) => TrackingAuthorized = allowed && !PrivacyMode;

    public string ExportLocalData()
    {
        var sb = new StringBuilder();
        sb.AppendLine("{");
        for (var i = 0; i < LocalFiles.Length; i++)
        {
            var path = Path.Combine(DataDir, LocalFiles[i]);
            sb.Append($"  \"{LocalFiles[i]}\": ");
            sb.Append(File.Exists(path) ? File.ReadAllText(path).Trim() : "null");
            sb.AppendLine(i == LocalFiles.Length - 1 ? "" : ",");
        }
        sb.AppendLine("}");
        return sb.ToString();
    }

    public void DeleteLocalData()
    {
        foreach (var f in LocalFiles)
        {
            try
            {
                var path = Path.Combine(DataDir, f);
                if (File.Exists(path)) File.Delete(path);
            }
            catch { /* mejor esfuerzo */ }
        }
        // Jamas se borra la boveda cifrada (CryptoStorage / ContractVault) desde aca:
        // las claves privadas solo se destruyen con la contraseña maestra.
    }

    public string Describe()
    {
        return
            $"privacyMode={(PrivacyMode ? "ON (local-first, sin envios)" : "OFF")} | " +
            $"telemetriaOptIn={TelemetryOptIn} | trackingAutorizado={TrackingAuthorized} | " +
            "datos: RAM + archivos locales; claves solo cifradas (AES-256-GCM + ML-KEM-768 vault); " +
            "salidas de red: RPC publico y feeds RSS configurados; nada mas salvo opt-in.";
    }
}
