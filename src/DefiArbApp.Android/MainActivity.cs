using Android.App;
using Android.Content.PM;
using Avalonia.Android;

namespace DefiArbApp.Android;

// En Avalonia 12 la Activity principal hereda AvaloniaMainActivity (no generica)
// y la clase Application aparte hereda AvaloniaAndroidApplication<App>.
[Activity(
    Label = "DeFi Arb App",
    Theme = "@style/MyTheme.NoActionBar",
    Icon = "@mipmap/icon",
    MainLauncher = true,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.ScreenLayout)]
public class MainActivity : AvaloniaMainActivity
{
}
