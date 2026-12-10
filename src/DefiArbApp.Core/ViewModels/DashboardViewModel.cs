using System;
using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DefiArbApp.Core.Models;
using DefiArbApp.Core.Services;

namespace DefiArbApp.Core.ViewModels;

public partial class DashboardViewModel : ViewModelBase
{
    private CancellationTokenSource? _cts;

    public ObservableCollection<ArbOpportunity> Opportunities { get; } = new();
    public ObservableCollection<LogEntry> Logs { get; } = new();

    [ObservableProperty] private bool _isRunning;
    [ObservableProperty] private string _statusText = "Detenido";
    [ObservableProperty] private string _connectionInfo = "Sin conectar";
    [ObservableProperty] private string _accountAddress = "";
    [ObservableProperty] private string _nativeBalance = "";
    [ObservableProperty] private BotStats _stats = new();

    // Gate de seguridad (captcha / anuncio rewarded opt-in) para acciones sensibles
    [ObservableProperty] private bool _showCaptcha;
    [ObservableProperty] private string _captchaQuestion = "";
    [ObservableProperty] private string _captchaAnswer = "";
    [ObservableProperty] private string _captchaError = "";
    private int _captchaExpected;
    private Func<Task>? _pendingSensitiveAction;

    public DashboardViewModel()
    {
        AppServices.Scanner.OnLog += e => Avalonia.Threading.Dispatcher.UIThread.Post(() =>
        {
            Logs.Insert(0, e);
            if (Logs.Count > 200) Logs.RemoveAt(Logs.Count - 1);
        });
        AppServices.Scanner.OnOpportunity += o => Avalonia.Threading.Dispatcher.UIThread.Post(() =>
        {
            Opportunities.Insert(0, o);
            if (Opportunities.Count > 100) Opportunities.RemoveAt(Opportunities.Count - 1);
        });
    }

    [RelayCommand]
    private async Task ToggleBotAsync()
    {
        if (IsRunning)
        {
            _cts?.Cancel();
            AppServices.Scanner.Stop();
            IsRunning = false;
            StatusText = "Detenido";
            return;
        }

        var s = AppServices.Settings;
        if (string.IsNullOrWhiteSpace(s.ContractAddress))
        {
            StatusText = "Falta la direccion del contrato (Configuracion)";
            return;
        }

        IsRunning = true;
        StatusText = "Monitoreando...";
        _cts = new CancellationTokenSource();
        _ = Task.Run(async () =>
        {
            try
            {
                await AppServices.Blockchain.ConnectAsync(s);
                var bn = await AppServices.Blockchain.GetBlockNumberAsync();
                var addr = AppServices.Blockchain.AccountAddress ?? "(solo lectura)";
                await Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() =>
                {
                    AccountAddress = addr;
                    ConnectionInfo = $"Bloque {bn} - {s.NetworkName}";
                });
                await AppServices.Scanner.StartAsync(s, _cts.Token);
            }
            catch (Exception ex)
            {
                await Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() =>
                {
                    StatusText = "Error: " + ex.Message;
                    IsRunning = false;
                });
            }
        });
    }

    [RelayCommand]
    private async Task RefreshBalancesAsync()
    {
        try
        {
            var s = AppServices.Settings;
            await AppServices.Blockchain.ConnectAsync(s);
            var addr = AppServices.Blockchain.AccountAddress;
            if (addr == null) { NativeBalance = "Sin clave (modo lectura)"; return; }
            var bal = await AppServices.Blockchain.GetNativeBalanceAsync(addr);
            NativeBalance = $"{Nethereum.Web3.Web3.Convert.FromWei(bal, 18):F6} BNB";
        }
        catch (Exception ex) { NativeBalance = "Error: " + ex.Message; }
    }

    [RelayCommand]
    private void StarOnGitHub() => LinkService.Open(AppServices.Settings.RepoUrl);

    [RelayCommand]
    private async Task WithdrawAsync()
    {
        if (AppServices.Settings.CaptchaRequiredForSensitiveActions)
        {
            _pendingSensitiveAction = DoWithdrawAsync;
            var (q, a) = CaptchaService.CreateMathCaptcha();
            CaptchaQuestion = q;
            _captchaExpected = a;
            CaptchaAnswer = "";
            CaptchaError = "";
            ShowCaptcha = true;
            return;
        }
        await DoWithdrawAsync();
    }

    private async Task DoWithdrawAsync()
    {
        try
        {
            var s = AppServices.Settings;
            var tx = await AppServices.Blockchain.WithdrawAsync(s, s.TokenA);
            StatusText = "Retiro enviado: " + tx;
        }
        catch (Exception ex) { StatusText = "Error retiro: " + ex.Message; }
    }

    [RelayCommand]
    private async Task SubmitCaptchaAsync()
    {
        if (CaptchaService.Verify(_captchaExpected, CaptchaAnswer))
        {
            ShowCaptcha = false;
            if (_pendingSensitiveAction != null) await _pendingSensitiveAction();
        }
        else
        {
            CaptchaError = "Respuesta incorrecta, probá de nuevo";
        }
    }

    [RelayCommand]
    private void UseAdInsteadOfCaptcha()
    {
        var s = AppServices.Settings;
        if (!s.CaptchaAdEnabled)
        {
            CaptchaError = "La verificacion con anuncio esta desactivada (Configuracion)";
            return;
        }
        // Anuncio rewarded OPT-IN via AdsController: el usuario elige verlo, siempre etiquetado.
        AppServices.Ads.ShowRewardedOptIn(() =>
        {
            Avalonia.Threading.Dispatcher.UIThread.Post(async () =>
            {
                ShowCaptcha = false;
                if (_pendingSensitiveAction != null) await _pendingSensitiveAction();
            });
        }, estimatedRevenueUsd: 0.01m);
    }
}
