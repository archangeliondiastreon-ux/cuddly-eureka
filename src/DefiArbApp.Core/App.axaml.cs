using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using DefiArbApp.Core.Services;
using DefiArbApp.Core.ViewModels;
using DefiArbApp.Core.Views;

namespace DefiArbApp.Core;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        // Servicios compartidos (singletons simples)
        AppServices.Initialize();

        // La app arranca bloqueada: exige login (contraseña maestra) antes de ver nada
        AppServices.Auth.LockRequired += ShowLogin;
        ShowLogin();

        base.OnFrameworkInitializationCompleted();
    }

    private void ShowLogin()
    {
        var loginVm = new LoginViewModel();
        loginVm.Unlocked += ShowMain;
        SetRoot(new LoginView { DataContext = loginVm });
    }

    private void ShowMain()
    {
        SetRoot(new MainView { DataContext = new MainViewModel() });
    }

    private void SetRoot(Control view)
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            if (desktop.MainWindow == null)
            {
                desktop.MainWindow = new Window { Title = "DeFi Arb App", Width = 1100, Height = 720 };
                // La UI (Avalonia) es frágil: cerrar la ventana NO mata el Master Service;
                // solo se oculta la ventana y el motor sigue corriendo en segundo plano.
                desktop.ShutdownMode = ShutdownMode.OnExplicitShutdown;
                desktop.MainWindow.Closing += (_, e) =>
                {
                    if (!_explicitExit)
                    {
                        e.Cancel = true;
                        desktop.MainWindow.Hide();
                    }
                };
            }
            desktop.MainWindow.Content = view;
        }
        else if (ApplicationLifetime is ISingleViewApplicationLifetime singleView)
        {
            singleView.MainView = view;
        }
    }

    private bool _explicitExit;

    /// <summary>Salida real de la app (menu Salir): cierra ventana y detiene el Master Service.</summary>
    public void ExitApp()
    {
        _explicitExit = true;
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            desktop.Shutdown();
    }
}
