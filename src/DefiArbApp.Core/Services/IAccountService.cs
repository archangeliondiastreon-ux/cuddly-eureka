using System.Collections.Generic;
using DefiArbApp.Core.Models;

namespace DefiArbApp.Core.Services;

/// <summary>
/// Cuenta local opcional (sin KYC/AML): email verificable por codigo y
/// 2FA TOTP (Google Authenticator) opcional. Todo se guarda local; los secretos
/// (TOTP, codigos de respaldo, codigo de email pendiente) van cifrados con la
/// contraseña maestra via ICryptoStorage.
/// </summary>
public interface IAccountService
{
    UserAccount? Current { get; }
    bool HasAccount { get; }
    bool IsTotpEnabled { get; }

    /// <summary>Crea la cuenta con email y/o telefono (ambos opcionales).</summary>
    void CreateAccount(string? email, string? phone, string masterPassword);

    /// <summary>Genera el numero de seguridad de 9 digitos, lo envia por email y queda pendiente de verificar.</summary>
    string RequestEmailVerification(string masterPassword);

    /// <summary>Verifica el codigo recibido por email.</summary>
    bool VerifyEmail(string code, string masterPassword);

    /// <summary>Activa el 2FA: devuelve el secreto base32 y los codigos de respaldo (mostrar una sola vez).</summary>
    (string Secret, string Uri, IReadOnlyList<string> BackupCodes) EnableTotp(string accountLabel, string masterPassword);

    /// <summary>Verifica un codigo TOTP (o un codigo de respaldo).</summary>
    bool VerifyTotp(string code, string masterPassword);

    /// <summary>Desactiva el 2FA (requiere codigo valido).</summary>
    bool DisableTotp(string code, string masterPassword);
}
