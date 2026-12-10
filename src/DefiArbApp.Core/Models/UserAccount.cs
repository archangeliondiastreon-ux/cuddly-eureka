namespace DefiArbApp.Core.Models;

/// <summary>
/// Cuenta local del usuario. Email y telefono son OPCIONALES y sin KYC/AML
/// (la app es no custodial): solo se verifica que el email sea real (codigo por email).
/// El 2FA con Google Authenticator (TOTP, RFC 6238) tambien es opcional.
/// </summary>
public class UserAccount
{
    public string Id { get; set; } = System.Guid.NewGuid().ToString("N");
    public string Email { get; set; } = "";          // opcional
    public bool EmailVerified { get; set; }
    public string Phone { get; set; } = "";          // opcional (verificacion via SMS es coming soon)
    public bool PhoneVerified { get; set; }
    public bool TotpEnabled { get; set; }            // Google Authenticator opcional
    public System.DateTime CreatedAtUtc { get; set; } = System.DateTime.UtcNow;
    public int AcceptedTermsVersion { get; set; }
}
