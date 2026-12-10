using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DefiArbApp.Core.Models;
using DefiArbApp.Core.Services;

namespace DefiArbApp.Core.ViewModels;

public partial class SettingsViewModel : ViewModelBase
{
    [ObservableProperty] private BotSettings _settings;
    [ObservableProperty] private string _masterPassword = "";
    [ObservableProperty] private string _privateKeyInput = "";
    [ObservableProperty] private string _statusMessage = "";

    // Cuenta (sign up opcional sin KYC + 2FA TOTP opcional)
    [ObservableProperty] private string _accountInfo = "";
    [ObservableProperty] private string _smtpPasswordInput = "";
    [ObservableProperty] private string _emailCodeInput = "";
    [ObservableProperty] private string _devEmailCode = "";
    [ObservableProperty] private string _totpCodeInput = "";
    [ObservableProperty] private string _totpSecret = "";
    [ObservableProperty] private string _totpUri = "";
    [ObservableProperty] private string _backupCodes = "";

    public SettingsViewModel()
    {
        _settings = AppServices.Settings;
        RefreshAccountInfo();
    }

    private void RefreshAccountInfo()
    {
        var a = AppServices.Account.Current;
        AccountInfo = a == null
            ? "Sin cuenta registrada (sign up opcional en el primer arranque)"
            : $"Email: {(string.IsNullOrWhiteSpace(a.Email) ? "(no cargado)" : a.Email)} {(a.EmailVerified ? "✔ verificado" : "✖ sin verificar")} | " +
              $"Tel: {(string.IsNullOrWhiteSpace(a.Phone) ? "(opcional, no cargado)" : a.Phone)} | " +
              $"2FA (Google Authenticator): {(a.TotpEnabled ? "ACTIVO" : "apagado (opcional)")}";
    }

    [RelayCommand]
    private void SendEmailCode()
    {
        if (string.IsNullOrWhiteSpace(MasterPassword)) { StatusMessage = "Ingrese la contraseña maestra"; return; }
        var code = AppServices.Account.RequestEmailVerification(MasterPassword);
        DevEmailCode = code; // en producción llega por email; en dev se muestra
        StatusMessage = "Código enviado (en dev se muestra abajo). Válido 10 min.";
        RefreshAccountInfo();
    }

    [RelayCommand]
    private void VerifyEmailCode()
    {
        if (string.IsNullOrWhiteSpace(MasterPassword)) { StatusMessage = "Ingrese la contraseña maestra"; return; }
        StatusMessage = AppServices.Account.VerifyEmail(EmailCodeInput, MasterPassword)
            ? "Email verificado ✔" : "Código incorrecto o vencido";
        EmailCodeInput = "";
        RefreshAccountInfo();
    }

    [RelayCommand]
    private void EnableTotp()
    {
        if (string.IsNullOrWhiteSpace(MasterPassword)) { StatusMessage = "Ingrese la contraseña maestra"; return; }
        var label = AppServices.Account.Current?.Email;
        if (string.IsNullOrWhiteSpace(label)) label = "usuario";
        var (secret, uri, backups) = AppServices.Account.EnableTotp(label, MasterPassword);
        TotpSecret = secret;
        TotpUri = uri;
        BackupCodes = string.Join("  ", backups);
        StatusMessage = "2FA activado. Cargá la clave o el otpauth:// en Google Authenticator y guardá los códigos de respaldo (se muestran una sola vez).";
        RefreshAccountInfo();
    }

    [RelayCommand]
    private void DisableTotp()
    {
        if (string.IsNullOrWhiteSpace(MasterPassword)) { StatusMessage = "Ingrese la contraseña maestra"; return; }
        StatusMessage = AppServices.Account.DisableTotp(TotpCodeInput, MasterPassword)
            ? "2FA desactivado" : "Código inválido";
        TotpCodeInput = "";
        RefreshAccountInfo();
    }

    [RelayCommand]
    private void Save()
    {
        AppServices.Settings = Settings;
        AppServices.SaveSettings();
        var smtpSaved = false;
        // La contraseña SMTP se guarda CIFRADA con la maestra, jamas en settings.json
        if (!string.IsNullOrWhiteSpace(SmtpPasswordInput))
        {
            if (string.IsNullOrWhiteSpace(MasterPassword))
            {
                StatusMessage = "Indique la contraseña maestra para guardar la contraseña SMTP cifrada";
                return;
            }
            AppServices.Crypto.SaveSecret("smtp-password", SmtpPasswordInput.Trim(), MasterPassword);
            SmtpPasswordInput = "";
            smtpSaved = true;
        }
        if (!string.IsNullOrWhiteSpace(MasterPassword))
            AppServices.ConfigureEmailSender(MasterPassword); // aplica el SMTP al instante
        var notes = new System.Collections.Generic.List<string>();
        if (smtpSaved)
            notes.Add("contraseña SMTP cifrada en disco" +
                      (string.IsNullOrWhiteSpace(Settings.SmtpHost) ? " (SmtpHost vacío: modo dev)" : " (SMTP activo)"));
        if (!string.IsNullOrWhiteSpace(PrivateKeyInput))
        {
            if (string.IsNullOrWhiteSpace(MasterPassword))
            {
                StatusMessage = "Debe indicar una contraseña maestra para guardar la clave cifrada";
                return;
            }
            AppServices.Crypto.SaveSecret("privateKey", PrivateKeyInput.Trim(), MasterPassword);
            Settings.PrivateKeyHex = PrivateKeyInput.Trim(); // solo en memoria
            PrivateKeyInput = "";
            notes.Add("clave cifrada en disco");
        }
        StatusMessage = "Configuracion guardada." + (notes.Count > 0 ? " " + string.Join("; ", notes) + "." : "");
    }

    [RelayCommand]
    private void LoadKey()
    {
        if (string.IsNullOrWhiteSpace(MasterPassword))
        {
            StatusMessage = "Ingrese la contraseña maestra";
            return;
        }
        var pk = AppServices.Crypto.LoadSecret("privateKey", MasterPassword);
        if (pk == null) { StatusMessage = "No hay clave guardada o la contraseña es incorrecta"; return; }
        Settings.PrivateKeyHex = pk;
        StatusMessage = "Clave cargada en memoria.";
    }

    [RelayCommand]
    private async Task TestConnectionAsync()
    {
        try
        {
            await AppServices.Blockchain.ConnectAsync(Settings);
            var bn = await AppServices.Blockchain.GetBlockNumberAsync();
            var gas = await AppServices.Blockchain.GetGasPriceGweiAsync();
            StatusMessage = $"OK - bloque {bn}, gas {gas:F3} gwei";
        }
        catch (Exception ex) { StatusMessage = "Fallo: " + ex.Message; }
    }

    [RelayCommand]
    private void UseBscTestnet()
    {
        Settings.RpcUrl = "https://bsc-testnet-rpc.publicnode.com";
        Settings.ChainId = 97;
        Settings.NetworkName = "BSC Testnet";
    }

    [RelayCommand]
    private void UseBscMainnet()
    {
        Settings.RpcUrl = "https://bsc-rpc.publicnode.com";
        Settings.ChainId = 56;
        Settings.NetworkName = "BSC Mainnet";
    }

    // Presets de DEX: PancakeSwap (BSC) y Uniswap (Ethereum mainnet + Base)
    [RelayCommand]
    private void UsePancakeSwap()
    {
        Settings.DexName = "PancakeSwap";
        Settings.RpcUrl = "https://bsc-rpc.publicnode.com";
        Settings.ChainId = 56;
        Settings.NetworkName = "BSC Mainnet";
        Settings.RouterAddress = "0x10ED43C718714eb63d5aA57B78B54704E256024E"; // PancakeSwap V2 router
        Settings.FactoryAddress = "0xcA143Ce32Fe78f1f7019d7d551a6402fC5BF1090"; // PancakeSwap V2 factory
    }

    [RelayCommand]
    private void UseUniswapEthereum()
    {
        Settings.DexName = "Uniswap";
        Settings.RpcUrl = "https://ethereum.publicnode.com";
        Settings.ChainId = 1;
        Settings.NetworkName = "Ethereum Mainnet";
        Settings.RouterAddress = "0xE592427A0AEce92De3Edee1F18E0157C05861564"; // Uniswap V2 router
        Settings.FactoryAddress = "0x1F98431c8aD98523631AE4a59f267346ea31F984"; // Uniswap V2 factory
    }

    [RelayCommand]
    private void UseUniswapBase()
    {
        Settings.DexName = "Uniswap (Base)";
        Settings.RpcUrl = "https://base.publicnode.com";
        Settings.ChainId = 8453;
        Settings.NetworkName = "Base Mainnet";
        Settings.RouterAddress = "0x2626664c2603336E57B271c5C0b26F421741e481"; // Uniswap V3 SwapRouter Base
        Settings.FactoryAddress = "0x33128a8fC17869897dcE68Ed026d694621f6FDfD"; // Uniswap V3 factory Base
    }
}
