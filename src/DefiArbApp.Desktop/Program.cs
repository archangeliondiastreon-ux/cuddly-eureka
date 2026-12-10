using System;
using System.Diagnostics;
using Avalonia;
using DefiArbApp.Core;
using DefiArbApp.Core.Services;

namespace DefiArbApp.Desktop;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        // Abrir enlaces (GitHub, redes) en el navegador predeterminado de Windows/Linux/macOS
        AppServices.LinkOpener = url =>
        {
            try
            {
                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
                return true;
            }
            catch { return false; }
        };
        // Master Service carrier (estilo servicios de Google en Android): el motor arranca
        // con el proceso y sobrevive al cierre de la ventana (la ventana solo se oculta).
        AppServices.Initialize();
        AppServices.Master.Start(paperOnly: true);
        AppDomain.CurrentDomain.ProcessExit += (_, _) => { if (AppServices.Master.IsRunning) AppServices.Master.Stop(); };
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();
}
