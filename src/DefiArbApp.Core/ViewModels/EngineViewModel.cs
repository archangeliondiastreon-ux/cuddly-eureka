using System;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DefiArbApp.Core.Models;
using DefiArbApp.Core.Services;

namespace DefiArbApp.Core.ViewModels;

/// <summary>
/// Pantalla del motor de trading local (estilo Ollama: todo corre en el dispositivo)
/// + vault de contratos cifrados con PQC (ML-KEM-768 + AES-256-GCM + firma ML-DSA-3).
/// </summary>
public partial class EngineViewModel : ViewModelBase
{
    public ObservableCollection<StrategyInfo> Strategies { get; } = new();
    public ObservableCollection<TradeSignal> Signals { get; } = new();
    public ObservableCollection<ContractRecord> VaultEntries { get; } = new();

    [ObservableProperty] private bool _isRunning;
    [ObservableProperty] private bool _paperOnly = true;   // por defecto jamas toca fondos reales
    [ObservableProperty] private string _statusMessage = "";
    [ObservableProperty] private string _vaultPassword = "";

    public EngineViewModel()
    {
        foreach (var s in AppServices.Engine.Strategies) Strategies.Add(s);
        AppServices.Engine.OnSignal += s => Avalonia.Threading.Dispatcher.UIThread.Post(() =>
        {
            Signals.Insert(0, s);
            if (Signals.Count > 100) Signals.RemoveAt(Signals.Count - 1);
        });
        RefreshVault();
    }

    [RelayCommand]
    private void ToggleEngine()
    {
        if (AppServices.Engine.IsRunning)
        {
            AppServices.Engine.Stop();
            IsRunning = false;
            StatusMessage = "Motor detenido.";
        }
        else
        {
            if (!PaperOnly)
                StatusMessage = "MODO LIVE: solo arbitraje via contrato propio con AutoExecute. El resto queda en paper.";
            AppServices.Engine.Start(PaperOnly);
            IsRunning = true;
            StatusMessage = PaperOnly ? "Motor corriendo en PAPER (sin arriesgar fondos)." : StatusMessage;
        }
    }

    [RelayCommand]
    private void StoreCurrentContract()
    {
        var s = AppServices.Settings;
        if (string.IsNullOrWhiteSpace(s.ContractAddress))
        {
            StatusMessage = "Configura primero la direccion del contrato (Configuracion)";
            return;
        }
        if (string.IsNullOrWhiteSpace(VaultPassword))
        {
            StatusMessage = "Ingrese la contraseña maestra para cifrar en el vault";
            return;
        }
        try
        {
            var rec = new ContractRecord
            {
                Name = "FlashArbitrage",
                ChainId = s.ChainId,
                Address = s.ContractAddress,
                Dex = string.IsNullOrWhiteSpace(s.DexName) ? "PancakeSwap" : s.DexName,
                SourceHashSha256 = ""
            };
            var id = AppServices.Vault.Store(rec, VaultPassword);
            StatusMessage = "Contrato cifrado (PQC hibrido) en el vault. Id: " + id[..8];
            RefreshVault();
        }
        catch (Exception ex) { StatusMessage = "Error vault: " + ex.Message; }
    }

    [RelayCommand]
    private void OpenVaultEntry(ContractRecord meta)
    {
        if (string.IsNullOrWhiteSpace(VaultPassword)) { StatusMessage = "Ingrese la contraseña maestra"; return; }
        var rec = AppServices.Vault.Open(meta.Id, VaultPassword);
        StatusMessage = rec == null
            ? "No se pudo descifrar o la firma ML-DSA no verifica (archivo manipulado o contraseña incorrecta)"
            : $"OK: {rec.Name} {rec.Address} chain {rec.ChainId} ({rec.Dex}) - firma PQC verificada";
    }

    [RelayCommand]
    private void RefreshVault()
    {
        VaultEntries.Clear();
        foreach (var e in AppServices.Vault.ListMetadata()) VaultEntries.Add(e);
    }
}
