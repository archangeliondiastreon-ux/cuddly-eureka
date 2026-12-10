using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DefiArbApp.Core.Models;
using DefiArbApp.Core.Services;

namespace DefiArbApp.Core.ViewModels;

/// <summary>
/// Pantalla "Incentivos": proyectos patrocinados (fees), anuncios (AdMob/redes),
/// membresias VIP y exchangers "coming soon".
/// </summary>
public partial class IncentivesViewModel : ViewModelBase
{
    public ObservableCollection<SponsoredProject> Sponsored { get; } = new();
    public ObservableCollection<VipPlan> VipPlans { get; } = new();
    public ObservableCollection<ExchangeInfo> Exchanges { get; } = new();

    [ObservableProperty] private Control? _adBannerControl;
    [ObservableProperty] private bool _canCloseAds;
    [ObservableProperty] private double _totalFeesUsd;
    [ObservableProperty] private VipTier _currentTier;
    [ObservableProperty] private string _statusMessage = "";
    [ObservableProperty] private string _reynaSummary = "";
    [ObservableProperty] private decimal _cashbackBalance;
    [ObservableProperty] private string _cashbackInfo = "";

    public IncentivesViewModel()
    {
        CurrentTier = AppServices.Settings.VipTier;
        CashbackBalance = AppServices.Cashback.Balance;
        CashbackInfo =
            $"Acumulás el {AppServices.Settings.CashbackBps / 100m:0.#}% de los ingresos por publicidad que genere la app " +
            "(solo usuarios con email verificado). Libro mayor local cashback.json; el pago efectivo en REYNA u otra moneda es coming soon. " +
            "No es un retorno prometido: depende de que existan ingresos por ads.";

        foreach (var p in VipPlan.DefaultPlans()) VipPlans.Add(p);
        foreach (var e in ExchangeInfo.Defaults()) Exchanges.Add(e);
        var s = AppServices.Settings;
        ReynaSummary =
            $"Token REYNA: {(string.IsNullOrWhiteSpace(s.ReynaTokenAddress) ? "coming soon (desplegar contracts/ReynaToken.sol)" : s.ReynaTokenAddress)}. " +
            $"Al token se destina el {s.AdRevenueToTokenBps / 100m:0.#}% de los ingresos por publicidad (envio on-chain coming soon; hoy queda en el ledger local). " +
            $"Captcha con anuncio: {(s.CaptchaAdEnabled ? "activado (rewarded opt-in, siempre etiquetado como anuncio)" : "desactivado")}. " +
            "El token REYNA es de utilidad y alto riesgo: no promete retorno. DYOR.";
        _ = LoadAsync();
    }

    private async Task LoadAsync()
    {
        await AppServices.Sponsored.ReloadAsync();
        foreach (var s in AppServices.Sponsored.GetActive()) Sponsored.Add(s);
        TotalFeesUsd = AppServices.Sponsored.TotalFeesUsd;

        // Banner via AdsController: respeta tier, política no invasiva y cierre por sesión.
        // Lo provee el head de la plataforma (AdMob en Android).
        AppServices.AdsService.Initialize(AppServices.Settings);
        AppServices.Ads.OnViewChanged(nameof(IncentivesViewModel).Replace("ViewModel", ""));
        AdBannerControl = AppServices.Ads.CreateBannerControl();
        CanCloseAds = AdBannerControl != null;
    }

    [RelayCommand]
    private void OpenSponsored(SponsoredProject p)
    {
        AppServices.Sponsored.RecordClick(p.Id);
        LinkService.Open(p.Url);
    }

    [RelayCommand]
    private void OpenAudit(SponsoredProject p) => LinkService.Open(p.AuditUrl);

    [RelayCommand]
    private void ReportSponsored(SponsoredProject p)
    {
        AppServices.Sponsored.Report(p.Id, "reportado por el usuario desde la app");
        Sponsored.Remove(p);
        StatusMessage = "Reporte enviado. Gracias por ayudar a mantener la seccion segura.";
    }

    [RelayCommand]
    private void VerifySponsored(SponsoredProject p)
    {
        StatusMessage = "Verificando contrato on-chain...";
        _ = Task.Run(async () =>
        {
            var ok = p.ContractAddress != null && await AppServices.Sponsored.VerifyContractAsync(p.ContractAddress);
            await Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() =>
                StatusMessage = ok ? "Contrato verificado on-chain." : "No se pudo verificar el contrato.");
        });
    }

    [RelayCommand]
    private void SubscribeVip(VipPlan plan)
    {
        // Pago: hoy abre el link de pago configurado; la activacion on-chain es "coming soon".
        LinkService.Open(AppServices.Settings.VipPaymentUrl);
        StatusMessage = plan.Tier == VipTier.Free
            ? "Plan Free seleccionado."
            : $"Para activar {plan.Name} completa el pago en el enlace. La membresia se asigna manualmente hasta habilitar pagos on-chain.";
    }

    [RelayCommand]
    private void NotifyExchange(ExchangeInfo e)
    {
        LinkService.Open(AppServices.Settings.CommunityUrl);
        StatusMessage = $"Te avisaremos en la comunidad cuando {e.Name} este habilitado.";
    }

    [RelayCommand]
    private void OpenExchangeSite(ExchangeInfo e) => LinkService.Open(e.Url);

    [RelayCommand]
    private void OpenAdsContact() => LinkService.Open(AppServices.Settings.SponsoredContactUrl);

    [RelayCommand]
    private void ShowInterstitial()
    {
        // Intersticial con cooldown y política no invasiva: puede no mostrarse (y está bien).
        StatusMessage = AppServices.Ads.MaybeShowInterstitial("botón de prueba en Incentivos")
            ? "Intersticial mostrado."
            : "Intersticial omitido por la política no invasiva (cooldown o vista sensible). No insistimos: nada de ads acosadores.";
    }

    /// <summary>Cierra el anuncio por el resto de la sesión (no vuelve hasta reabrir la app).</summary>
    [RelayCommand]
    private void CloseAds()
    {
        AppServices.Ads.DismissBannerForSession();
        AdBannerControl = null;
        CanCloseAds = false;
        StatusMessage = "Anuncio cerrado por esta sesión. No te mostramos publicidad invasiva ni usamos trucos de retención.";
    }

    /// <summary>VIP ads: anuncio rewarded 100% voluntario (opt-in) que acredita cashback.</summary>
    [RelayCommand]
    private void WatchVipAd()
    {
        AppServices.Ads.ShowRewardedOptIn(
            () => StatusMessage = "¡Gracias! El anuncio se completó: se acreditó cashback a tu saldo local (ver sección Cashback).",
            estimatedRevenueUsd: 0.01m);
        StatusMessage = "Si completás el anuncio voluntario, sumás cashback. Nunca se muestra solo.";
    }
}
