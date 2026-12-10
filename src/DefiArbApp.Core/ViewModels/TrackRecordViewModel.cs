using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DefiArbApp.Core.Models;
using DefiArbApp.Core.Services;

namespace DefiArbApp.Core.ViewModels;

/// <summary>
/// Seccion TrackRecord: roadmap "coming soon" (P2P, REYNA, multi-stable, captcha con anuncio)
/// + track record (vacio hasta activarse; luego seran transacciones on-chain verificables).
/// </summary>
public partial class TrackRecordViewModel : ViewModelBase
{
    public bool IsComingSoon => AppServices.TrackRecord?.IsComingSoon ?? true;

    public IReadOnlyList<ComingSoonFeature> Features =>
        AppServices.TrackRecord?.ComingSoonFeatures ?? new List<ComingSoonFeature>();

    public IReadOnlyList<TrackRecordEntry> Entries =>
        AppServices.TrackRecord?.Entries ?? new List<TrackRecordEntry>();

    [ObservableProperty]
    private decimal _totalAdShareAccrued;

    [ObservableProperty]
    private string _statusMessage = "";

    public TrackRecordViewModel()
    {
        _totalAdShareAccrued = AppServices.TrackRecord?.TotalAdShareAccrued ?? 0m;
    }

    [RelayCommand]
    private void NotifyFeature(ComingSoonFeature f)
    {
        LinkService.Open(AppServices.Settings.CommunityUrl);
        StatusMessage = $"Te avisaremos en la comunidad cuando este listo: {f.Title}";
    }

    [RelayCommand]
    private void Refresh()
    {
        TotalAdShareAccrued = AppServices.TrackRecord?.TotalAdShareAccrued ?? 0m;
        StatusMessage = "Actualizado. Los registros on-chain apareceran aca cuando el modulo se active.";
    }
}
