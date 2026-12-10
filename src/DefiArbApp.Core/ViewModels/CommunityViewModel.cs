using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DefiArbApp.Core.Models;
using DefiArbApp.Core.Services;

namespace DefiArbApp.Core.ViewModels;

/// <summary>
/// Pantalla de comunidad / publicidad del proyecto:
/// enlaces al repo de GitHub (star, issues, discussions, releases),
/// redes y comunidad, mas boton para copiar la URL del repo.
/// </summary>
public partial class CommunityViewModel : ViewModelBase
{
    [ObservableProperty] private BotSettings _settings;
    [ObservableProperty] private string _statusMessage = "";

    public CommunityViewModel()
    {
        _settings = AppServices.Settings;
    }

    private string Repo => string.IsNullOrWhiteSpace(Settings.RepoUrl)
        ? "https://github.com/archangeliondiastreon-ux/defi-arb-app" : Settings.RepoUrl.TrimEnd('/');

    [RelayCommand] private void OpenRepo() => LinkService.Open(Repo);
    [RelayCommand] private void OpenStars() => LinkService.Open(Repo + "/stargazers");
    [RelayCommand] private void OpenIssues() => LinkService.Open(Repo + "/issues");
    [RelayCommand] private void OpenDiscussions() => LinkService.Open(Repo + "/discussions");
    [RelayCommand] private void OpenReleases() => LinkService.Open(Repo + "/releases");
    [RelayCommand] private void OpenDiscord() => LinkService.Open(Settings.DiscordUrl);
    [RelayCommand] private void OpenTelegram() => LinkService.Open(Settings.TelegramUrl);
    [RelayCommand] private void OpenX() => LinkService.Open(Settings.XUrl);
    [RelayCommand] private void OpenWebsite() => LinkService.Open(Settings.WebsiteUrl);

    /// <summary>Landing page propia (cashbacks, productos coming soon, legal).</summary>
    [RelayCommand]
    private void OpenLanding() => LinkService.Open(
        string.IsNullOrWhiteSpace(Settings.LandingUrl) ? Repo + "/tree/main/landing" : Settings.LandingUrl);

    [RelayCommand]
    private async Task CopyRepoUrlAsync()
    {
        try
        {
            TopLevel? top = null;
            if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime d)
                top = d.MainWindow;
            else if (Application.Current?.ApplicationLifetime is ISingleViewApplicationLifetime s)
                top = s.MainView as TopLevel;

            if (top?.Clipboard != null)
            {
                await top.Clipboard.SetTextAsync(Repo);
                StatusMessage = "URL del repo copiada al portapapeles";
            }
            else StatusMessage = "Portapapeles no disponible en esta plataforma";
        }
        catch (Exception ex) { StatusMessage = "Error: " + ex.Message; }
    }
}
