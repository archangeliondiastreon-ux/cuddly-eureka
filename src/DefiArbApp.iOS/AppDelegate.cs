using System;
using Avalonia;
using Avalonia.iOS;
using DefiArbApp.Core;
using DefiArbApp.Core.Services;
using Foundation;
using UIKit;

namespace DefiArbApp.iOS;

[Register("AppDelegate")]
public class AppDelegate : AvaloniaAppDelegate<App>
{
    protected override AppBuilder CustomizeAppBuilder(AppBuilder builder)
    {
        // Abrir enlaces en Safari
        AppServices.LinkOpener = url =>
        {
            try
            {
                UIApplication.SharedApplication.OpenUrl(
                    new NSUrl(url),
                    new UIApplicationOpenUrlOptions(),
                    null);
                return true;
            }
            catch { return false; }
        };

        // Apple Ads: registrar el servicio de atribucion (SKAdNetwork + AdServices).
        // El banner en iOS sigue en NullAdsService: Apple no admite banners de terceros
        // fuera de AdMob; la atribucion Apple Ads es el canal soportado.
        AppServices.AppleAds = new AppleAdsService();
        try
        {
            AppServices.LoadSettings(); // asegura Settings cargado (App.OnFrameworkInitializationCompleted hace el Initialize completo)
            if (AppServices.Settings.AppleAdsEnabled && AppServices.AppleAds.IsSupported)
            {
                AppServices.AppleAds.RegisterForAttribution();
                var token = AppServices.AppleAds.GetAttributionToken();
                if (!string.IsNullOrWhiteSpace(token))
                    Console.WriteLine($"[apple-ads] attribution token obtenido (len={token.Length})");
            }
        }
        catch (Exception ex) { Console.WriteLine($"[apple-ads] no disponible: {ex.Message}"); }

        return base.CustomizeAppBuilder(builder)
            .WithInterFont()
            .LogToTrace();
    }
}
