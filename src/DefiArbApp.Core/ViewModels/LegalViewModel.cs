using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DefiArbApp.Core.Services;

namespace DefiArbApp.Core.ViewModels;

/// <summary>Pantalla Legal: resumen de la suite legal (docs/legal) y estado de aceptacion.</summary>
public partial class LegalViewModel : ViewModelBase
{
    [ObservableProperty] private int _acceptedTermsVersion;

    public LegalViewModel()
    {
        AcceptedTermsVersion = AppServices.Settings.AcceptedTermsVersion;
    }

    [RelayCommand]
    private void OpenLegalDocs() =>
        LinkService.Open(AppServices.Settings.RepoUrl.TrimEnd('/') + "/tree/main/docs/legal");
}
