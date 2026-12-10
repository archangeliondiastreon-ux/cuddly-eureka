using Android.App;
using Android.Content;
using Avalonia;
using Avalonia.Android;
using DefiArbApp.Core;
using DefiArbApp.Core.Services;
using Jc.AdMob.Avalonia;

namespace DefiArbApp.Android;

[Application]
public class DefiArbAppApplication : AvaloniaAndroidApplication<App>
{
    protected override AppBuilder CustomizeAppBuilder(AppBuilder builder)
    {
        // Abrir enlaces (GitHub, redes) en el navegador de Android
        AppServices.LinkOpener = url =>
        {
            try
            {
                var intent = new Intent(Intent.ActionView, Android.Net.Uri.Parse(url));
                intent.AddFlags(ActivityFlags.NewTask);
                Application.Context.StartActivity(intent);
                return true;
            }
            catch { return false; }
        };

        return base.CustomizeAppBuilder(builder)
            // AdMob (App ID de prueba de Google; el real va en AndroidManifest meta-data
            // y en Configuracion de la app). Requiere Jc.AdMob.Avalonia.Android.
            .UseAdMob(new AdMobOptions
            {
                AppId = "ca-app-pub-3940256099942544~3347511713",
                TestDeviceIds = [],
                TagForUnderAgeOfConsent = false,
                TagForChildDirectedTreatment = false
            })
            .AfterSetup(_ =>
            {
                // El head Android es el unico con red de ads real
                AppServices.AdsService = new AdMobAdsService();
                // Consentimiento (obligatorio para usuarios de EEA/UK)
                AdMob.Current.Consent.OnConsentInitialized += (_, _) => AdMob.Current.Consent.ShowConsent();
                // Master Service carrier: el motor arranca con la app y sobrevive a la UI
                MasterForegroundService.StartMaster(Application.Context);
            })
            .WithInterFont()
            .LogToTrace();
    }
}
