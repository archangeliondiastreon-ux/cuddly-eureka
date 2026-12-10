using System;
using System.Security.Cryptography;

namespace DefiArbApp.Core.Services;

/// <summary>
/// Implementacion del login con contraseña maestra. La contraseña nunca se guarda:
/// se usa para derivar la clave AES y verificar un "verifier" cifrado. Si la contraseña
/// es incorrecta, el descifrado AES-GCM falla (tag invalido) y Unlock devuelve false.
/// </summary>
public class AuthService : IAuthService
{
    private const string VerifierKey = "verifier";
    private const string VerifierPlain = "defi-arb-app-verifier-v1";
    private const string PrivateKeyKey = "privateKey";

    public bool IsUnlocked { get; private set; }
    public bool HasMasterPassword => AppServices.Crypto.HasSecret(VerifierKey);
    public bool HasStoredKey => AppServices.Crypto.HasSecret(PrivateKeyKey);

    public event Action? LockRequired;

    public bool SetupMasterPassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password) || password.Length < 8) return false;
        AppServices.Crypto.SaveSecret(VerifierKey, VerifierPlain, password);
        IsUnlocked = true;
        AppServices.ConfigureEmailSender(password); // enchufa SMTP si hay host configurado
        return true;
    }

    public bool Unlock(string password)
    {
        try
        {
            var v = AppServices.Crypto.LoadSecret(VerifierKey, password);
            if (v != VerifierPlain) return false;
            // Cargar la clave privada cifrada en memoria (en disco jamas va en texto plano)
            var pk = AppServices.Crypto.LoadSecret(PrivateKeyKey, password);
            AppServices.Settings.PrivateKeyHex = pk ?? "";
            IsUnlocked = true;
            AppServices.ConfigureEmailSender(password); // enchufa SMTP si hay host configurado
            return true;
        }
        catch (CryptographicException)
        {
            return false; // contraseña incorrecta: el tag GCM no verifica
        }
        catch
        {
            return false;
        }
    }

    public void Lock()
    {
        AppServices.Settings.PrivateKeyHex = ""; // limpia la clave de la memoria
        IsUnlocked = false;
        LockRequired?.Invoke();
    }
}
