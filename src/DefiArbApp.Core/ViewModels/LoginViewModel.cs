using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DefiArbApp.Core.Services;

namespace DefiArbApp.Core.ViewModels;

/// <summary>
/// Login / sign up. Sin KYC/AML (la app es no custodial):
/// - Primer uso: crear contraseña maestra + sign up OPCIONAL con email y/o telefono
///   (email verificable por codigo; en dev el codigo se muestra en pantalla) + aceptar términos.
/// - Uso normal: contraseña; si el 2FA (Google Authenticator / TOTP) esta activo, segundo paso con codigo.
/// </summary>
public partial class LoginViewModel : ViewModelBase
{
    [ObservableProperty] private string _password = "";
    [ObservableProperty] private string _confirmPassword = "";
    [ObservableProperty] private string _email = "";        // opcional
    [ObservableProperty] private string _phone = "";        // opcional
    [ObservableProperty] private string _emailCode = "";
    [ObservableProperty] private string _totpCode = "";
    [ObservableProperty] private string _devEmailCode = ""; // solo en dev (NullEmailSender)
    [ObservableProperty] private string _errorMessage = "";
    [ObservableProperty] private bool _isSetupMode;
    [ObservableProperty] private string _title = "Desbloquear app";
    [ObservableProperty] private bool _acceptedTerms;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowMainButton))]
    private bool _showEmailCode;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowMainButton))]
    private bool _showTotp;

    /// <summary>El botón Entrar se muestra solo en el paso de contraseña.</summary>
    public bool ShowMainButton => !ShowEmailCode && !ShowTotp;

    /// <summary>Se dispara cuando el login fue exitoso: la app muestra la vista principal.</summary>
    public event Action? Unlocked;

    public LoginViewModel()
    {
        IsSetupMode = !AppServices.Auth.HasMasterPassword;
        Title = IsSetupMode ? "Crear cuenta" : "Desbloquear app";
    }

    [RelayCommand]
    private void Submit()
    {
        ErrorMessage = "";
        if (IsSetupMode) SubmitSetup(); else SubmitUnlock();
    }

    private void SubmitSetup()
    {
        if (string.IsNullOrWhiteSpace(Password) || Password.Length < 8)
        {
            ErrorMessage = "La contraseña debe tener al menos 8 caracteres";
            return;
        }
        if (Password != ConfirmPassword)
        {
            ErrorMessage = "Las contraseñas no coinciden";
            return;
        }
        if (!AcceptedTerms)
        {
            ErrorMessage = "Debes aceptar los Términos de Servicio y la Declaración de Riesgos (docs/legal)";
            return;
        }
        if (!AppServices.Auth.SetupMasterPassword(Password))
        {
            ErrorMessage = "No se pudo crear la contraseña";
            return;
        }
        AppServices.Settings.AcceptedTermsVersion = 1;
        AppServices.SaveSettings();
        // sign up opcional: email y telefono (sin KYC; solo email verificable)
        AppServices.Account.CreateAccount(Email, Phone, Password);
        if (!string.IsNullOrWhiteSpace(Email))
        {
            var code = AppServices.Account.RequestEmailVerification(Password);
            DevEmailCode = code; // en producción el código llega por email; en dev se muestra
            ShowEmailCode = true;
            Title = "Verificá tu email";
            return;
        }
        Finish();
    }

    [RelayCommand]
    private void SubmitEmailCode()
    {
        if (AppServices.Account.VerifyEmail(EmailCode, Password)) { ShowEmailCode = false; Finish(); }
        else ErrorMessage = "Código incorrecto o vencido (10 min)";
    }

    [RelayCommand]
    private void SkipEmailCode() { ShowEmailCode = false; Finish(); }

    private void SubmitUnlock()
    {
        if (!AppServices.Auth.Unlock(Password))
        {
            ErrorMessage = "Contraseña incorrecta";
            return;
        }
        if (AppServices.Account.IsTotpEnabled)
        {
            ShowTotp = true;
            Title = "Verificación en dos pasos (Google Authenticator)";
            return;
        }
        Finish();
    }

    [RelayCommand]
    private void SubmitTotp()
    {
        if (AppServices.Account.VerifyTotp(TotpCode, Password)) { ShowTotp = false; Finish(); }
        else ErrorMessage = "Código TOTP o de respaldo incorrecto";
    }

    private void Finish()
    {
        Password = "";
        ConfirmPassword = "";
        EmailCode = "";
        TotpCode = "";
        Unlocked?.Invoke();
    }
}
