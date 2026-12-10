using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DefiArbApp.Core.Services;

namespace DefiArbApp.Core.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    private ViewModelBase _currentViewModel;

    /// <summary>Nombre del tier actual (ej. "Elite") para mostrar en la UI.</summary>
    [ObservableProperty]
    private string _tierName = AppServices.Settings.VipTier.ToString();

    /// <summary>True si el tier es Elite: se muestra la insignia dorada.</summary>
    [ObservableProperty]
    private bool _isElite = AppServices.Membership.IsElite;

    public MainViewModel()
    {
        _currentViewModel = new DashboardViewModel();
        GoDashboardCommand = new RelayCommand(() => CurrentViewModel = new DashboardViewModel());
        GoSettingsCommand = new RelayCommand(() => CurrentViewModel = new SettingsViewModel());
        GoCommunityCommand = new RelayCommand(() => CurrentViewModel = new CommunityViewModel());
        GoIncentivesCommand = new RelayCommand(() => CurrentViewModel = new IncentivesViewModel());
        GoTrackRecordCommand = new RelayCommand(() => CurrentViewModel = new TrackRecordViewModel());
        GoEngineCommand = new RelayCommand(() => CurrentViewModel = new EngineViewModel());
        GoLegalCommand = new RelayCommand(() => CurrentViewModel = new LegalViewModel());
        LockCommand = new RelayCommand(() => AppServices.Auth.Lock()); // vuelve al login
    }

    public IRelayCommand GoDashboardCommand { get; }
    public IRelayCommand GoSettingsCommand { get; }
    public IRelayCommand GoCommunityCommand { get; }
    public IRelayCommand GoIncentivesCommand { get; }
    public IRelayCommand GoTrackRecordCommand { get; }
    public IRelayCommand GoEngineCommand { get; }
    public IRelayCommand GoLegalCommand { get; }
    public IRelayCommand LockCommand { get; }
}
