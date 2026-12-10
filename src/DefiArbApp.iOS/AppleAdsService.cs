using System.Reflection;
using DefiArbApp.Core.Services;

namespace DefiArbApp.iOS;

/// <summary>
/// Apple Ads en iOS: SKAdNetwork + AdServices (AAAttribution).
/// En .NET iOS los bindings existen (AdServices.AAAttribution, StoreKit.SKAdNetwork),
/// pero accedemos por reflection para no romper el build si Apple mueve los simbolos
/// entre versiones del SDK; si algo no existe, se registra en LastError y se sigue.
/// Docs: https://developer.apple.com/documentation/adservices y
/// https://developer.apple.com/documentation/storekit/skadnetwork
/// </summary>
public class AppleAdsService : IAppleAdsService
{
    public bool IsSupported => OperatingSystem.IsIOSVersionAtLeast(14, 3);
    public string? LastError { get; private set; }

    public string? GetAttributionToken()
    {
        try
        {
            if (!IsSupported) return null;
            var t = Type.GetType("AdServices.AAAttribution, AdServices");
            if (t == null) { LastError = "AdServices no disponible"; return null; }
            // Binding: class method attributionToken() (expuesto como metodo o propiedad segun version)
            var asString = t.GetMethod("AttributionToken", BindingFlags.Public | BindingFlags.Static)
                           ?? t.GetProperty("AttributionToken", BindingFlags.Public | BindingFlags.Static)?.GetGetMethod();
            var raw = asString?.Invoke(null, null);
            return raw?.ToString();
        }
        catch (Exception ex) { LastError = ex.Message; return null; }
    }

    public void RegisterForAttribution()
    {
        try
        {
            if (!IsSupported) return;
            var sk = Type.GetType("StoreKit.SKAdNetwork, StoreKit");
            sk?.GetMethod("RegisterAppForAdNetworkAttribution", BindingFlags.Public | BindingFlags.Static)
              ?.Invoke(null, null);
        }
        catch (Exception ex) { LastError = ex.Message; }
    }

    /// <summary>SKAdNetwork.updateConversionValue: 0..63, sin datos de usuario (postback agregacion).</summary>
    public void ReportConversion(int conversionValue, string? coarseValue = null)
    {
        try
        {
            if (!IsSupported) return;
            var sk = Type.GetType("StoreKit.SKAdNetwork, StoreKit");
            if (sk == null) { LastError = "StoreKit.SKAdNetwork no disponible"; return; }
            var val = Math.Clamp(conversionValue, 0, 63);
            // updateConversionValue:(NSInteger) — en .NET iOS llega como nint
            var m = sk.GetMethods(BindingFlags.Public | BindingFlags.Static)
                      .FirstOrDefault(x => x.Name == "UpdateConversionValue" && x.GetParameters().Length == 1);
            if (m == null)
            {
                m = sk.GetMethods(BindingFlags.Public | BindingFlags.Static)
                      .FirstOrDefault(x => x.Name == "UpdateConversionValue");
            }
            if (m == null) { LastError = "UpdateConversionValue no encontrado"; return; }
            var p = m.GetParameters()[0].ParameterType;
            object arg = p == typeof(nint) || p == typeof(long) || p == typeof(int)
                ? Convert.ChangeType(val, p)
                : val;
            m.Invoke(null, new[] { arg });
        }
        catch (Exception ex) { LastError = ex.Message; }
    }
}
