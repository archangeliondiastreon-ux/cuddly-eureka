using System;
using System.Security.Cryptography;
using System.Text;

namespace DefiArbApp.Core.Services;

/// <summary>
/// TOTP (RFC 6238) compatible con Google Authenticator / Authy:
/// HMAC-SHA1, ventana de 30s, 6 digitos, secreto base32 de 20 bytes.
/// Nota: el 2FA TOTP se mantiene en 6 digitos porque es el valor que esperan
/// las apps autenticadoras (RFC 6238/RFC 4226 admiten 6-8). El "numero de
/// seguridad de 9 digitos" de la app es el codigo de verificacion de email
/// (ver AccountService.RequestEmailVerification).
/// </summary>
public static class TotpService
{
    private const string Base32Chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";

    public static string GenerateSecret() => Base32Encode(RandomNumberGenerator.GetBytes(20));

    /// <summary>URI otpauth:// para cargar en Google Authenticator (escaniar QR o copiar la clave).</summary>
    public static string GetUri(string secret, string accountLabel, string issuer) =>
        $"otpauth://totp/{Uri.EscapeDataString(issuer)}:{Uri.EscapeDataString(accountLabel)}" +
        $"?secret={secret}&issuer={Uri.EscapeDataString(issuer)}&digits=6&period=30";

    public static string CurrentCode(string secret) => Code(secret, CounterNow());

    /// <summary>Verifica el codigo actual admitiendo +/-1 ventana de tiempo (clock drift).</summary>
    public static bool Verify(string secret, string? code)
    {
        if (string.IsNullOrWhiteSpace(code)) return false;
        code = code.Trim();
        long t = CounterNow();
        for (int w = -1; w <= 1; w++)
            if (Code(secret, t + w) == code) return true;
        return false;
    }

    private static long CounterNow() => DateTimeOffset.UtcNow.ToUnixTimeSeconds() / 30;

    private static string Code(string secret, long counter)
    {
        byte[] key = Base32Decode(secret);
        byte[] counterBytes = BitConverter.GetBytes(counter);
        if (BitConverter.IsLittleEndian) Array.Reverse(counterBytes);
        using var hmac = new HMACSHA1(key);
        byte[] hash = hmac.ComputeHash(counterBytes);
        int offset = hash[hash.Length - 1] & 0x0F;
        int bin = ((hash[offset] & 0x7F) << 24)
                | ((hash[offset + 1] & 0xFF) << 16)
                | ((hash[offset + 2] & 0xFF) << 8)
                | (hash[offset + 3] & 0xFF);
        int otp = bin % 1_000_000;
        return otp.ToString("D6");
    }

    public static string Base32Encode(byte[] data)
    {
        var sb = new StringBuilder();
        int bitBuffer = 0, bitCount = 0;
        foreach (byte b in data)
        {
            bitBuffer = (bitBuffer << 8) | b;
            bitCount += 8;
            while (bitCount >= 5)
            {
                sb.Append(Base32Chars[(bitBuffer >> (bitCount - 5)) & 0x1F]);
                bitCount -= 5;
            }
        }
        if (bitCount > 0) sb.Append(Base32Chars[(bitBuffer << (5 - bitCount)) & 0x1F]);
        return sb.ToString();
    }

    public static byte[] Base32Decode(string base32)
    {
        base32 = base32.TrimEnd('=').ToUpperInvariant();
        var bytes = new byte[base32.Length * 5 / 8];
        int bitBuffer = 0, bitCount = 0, index = 0;
        foreach (char c in base32)
        {
            int val = Base32Chars.IndexOf(c);
            if (val < 0) throw new FormatException("base32 invalido");
            bitBuffer = (bitBuffer << 5) | val;
            bitCount += 5;
            if (bitCount >= 8)
            {
                bytes[index++] = (byte)(bitBuffer >> (bitCount - 8));
                bitCount -= 8;
            }
        }
        return bytes;
    }
}
