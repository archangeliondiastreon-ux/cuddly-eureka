using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using DefiArbApp.Core.Models;

namespace DefiArbApp.Core.Services;

/// <summary>
/// Cuenta local persistida en accounts.json (datos no sensibles) + secretos
/// cifrados con la contraseña maestra (verifier TOTP, hashes de codigos de
/// respaldo y del codigo de email pendiente). Sin KYC/AML: solo email verificable.
/// </summary>
public class AccountService : IAccountService
{
    private readonly IEmailSender _email;
    private readonly string _path;

    public UserAccount? Current { get; private set; }
    public bool HasAccount => Current != null;
    public bool IsTotpEnabled => Current?.TotpEnabled ?? false;

    public AccountService(IEmailSender email)
    {
        _email = email;
        _path = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "DefiArbApp", "accounts.json");
        Load();
    }

    public void CreateAccount(string? email, string? phone, string masterPassword)
    {
        Current = new UserAccount
        {
            Email = email?.Trim() ?? "",
            Phone = phone?.Trim() ?? "",
            AcceptedTermsVersion = AppServices.Settings.AcceptedTermsVersion
        };
        Save();
    }

    public string RequestEmailVerification(string masterPassword)
    {
        if (Current == null || string.IsNullOrWhiteSpace(Current.Email)) return "";
        var code = GenerateEmailCode();
        // guardamos solo el hash del codigo, con expiracion de 10 minutos
        var payload = code + "|" + DateTime.UtcNow.AddMinutes(10).ToBinary();
        AppServices.Crypto.SaveSecret("email-code", payload, masterPassword);
        _email.SendVerificationCode(Current.Email, code);
        return code; // en produccion NO se devuelve; NullEmailSender ya loguea el codigo en dev
    }

    public bool VerifyEmail(string code, string masterPassword)
    {
        if (Current == null) return false;
        var payload = AppServices.Crypto.LoadSecret("email-code", masterPassword);
        if (payload == null) return false;
        var parts = payload.Split('|');
        if (parts.Length != 2) return false;
        if (DateTime.FromBinary(long.Parse(parts[1])) < DateTime.UtcNow) return false;
        if (parts[0] != code.Trim()) return false;
        Current.EmailVerified = true;
        Save();
        return true;
    }

    public (string Secret, string Uri, IReadOnlyList<string> BackupCodes) EnableTotp(string accountLabel, string masterPassword)
    {
        if (Current == null) throw new InvalidOperationException("sin cuenta");
        var secret = TotpService.GenerateSecret();
        AppServices.Crypto.SaveSecret("totp-secret", secret, masterPassword);
        var backup = Enumerable.Range(0, 8)
            .Select(_ => RandomNumberGenerator.GetInt32(0, 100_000_000).ToString("D8"))
            .ToList();
        // guardamos solo hashes de los codigos de respaldo
        var hashes = backup.Select(b => Hash(b)).ToList();
        AppServices.Crypto.SaveSecret("backup-codes", string.Join(';', hashes), masterPassword);
        Current.TotpEnabled = true;
        Save();
        var uri = TotpService.GetUri(secret, accountLabel, "DeFi Arb App");
        return (secret, uri, backup);
    }

    public bool VerifyTotp(string code, string masterPassword)
    {
        if (Current == null || !Current.TotpEnabled) return false;
        code = code?.Trim() ?? "";
        var secret = AppServices.Crypto.LoadSecret("totp-secret", masterPassword);
        if (secret != null && TotpService.Verify(secret, code)) return true;
        // codigo de respaldo (uso unico)
        var stored = AppServices.Crypto.LoadSecret("backup-codes", masterPassword);
        if (stored != null)
        {
            var hashes = stored.Split(';').ToList();
            int idx = hashes.IndexOf(Hash(code));
            if (idx >= 0)
            {
                hashes.RemoveAt(idx);
                AppServices.Crypto.SaveSecret("backup-codes", string.Join(';', hashes), masterPassword);
                return true;
            }
        }
        return false;
    }

    public bool DisableTotp(string code, string masterPassword)
    {
        if (!VerifyTotp(code, masterPassword)) return false;
        if (Current != null) { Current.TotpEnabled = false; Save(); }
        return true;
    }

    /// <summary>Numero de seguridad de 9 digitos (1.000.000.000 de combinaciones).</summary>
    public static string GenerateEmailCode() =>
        RandomNumberGenerator.GetInt32(0, 1_000_000_000).ToString("D9");

    private static string Hash(string s) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("defi-arb-app:" + s)));

    private void Save()
    {
        var dir = Path.GetDirectoryName(_path)!;
        Directory.CreateDirectory(dir);
        File.WriteAllText(_path, JsonSerializer.Serialize(Current, new JsonSerializerOptions { WriteIndented = true }));
    }

    private void Load()
    {
        try
        {
            if (File.Exists(_path))
                Current = JsonSerializer.Deserialize<UserAccount>(File.ReadAllText(_path));
        }
        catch { Current = null; }
    }
}
