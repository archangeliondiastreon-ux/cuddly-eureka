using System;

namespace DefiArbApp.Core.Services;

/// <summary>
/// Login / bloqueo de sesion. La contraseña maestra cifra la clave privada
/// (AES-256-GCM via ICryptoStorage) y bloquea la app: sin desbloquear no hay MainView.
/// </summary>
public interface IAuthService
{
    /// <summary>True si la sesion esta desbloqueada (la app puede mostrar la vista principal).</summary>
    bool IsUnlocked { get; }

    /// <summary>True si ya existe una contraseña maestra configurada (primer run = false).</summary>
    bool HasMasterPassword { get; }

    /// <summary>True si hay una clave privada cifrada guardada.</summary>
    bool HasStoredKey { get; }

    /// <summary>Se dispara al bloquear: la app debe volver a mostrar el login.</summary>
    event Action? LockRequired;

    /// <summary>Primera vez: crea la contraseña maestra (guarda un verificador cifrado).</summary>
    bool SetupMasterPassword(string password);

    /// <summary>Verifica la contraseña y carga la clave privada cifrada en memoria.</summary>
    bool Unlock(string password);

    /// <summary>Borra los secretos de memoria y exige login de nuevo.</summary>
    void Lock();
}
