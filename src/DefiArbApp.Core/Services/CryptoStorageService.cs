using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace DefiArbApp.Core.Services;

/// <summary>
/// Implementacion portable (Windows + Android) de almacenamiento cifrado.
/// Formato del archivo: [16 bytes salt][12 bytes nonce][ciphertext+tag]
/// En Android se recomienda sustituir la clave derivada por una clave
/// respaldada por el Android Keystore (ver README).
/// </summary>
public class CryptoStorageService : ICryptoStorage
{
    private readonly string _dir;

    public CryptoStorageService()
    {
        _dir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "DefiArbApp", "secrets");
        Directory.CreateDirectory(_dir);
    }

    private string PathFor(string key) => Path.Combine(_dir, key + ".enc");

    public void SaveSecret(string key, string secretPlain, string masterPassword)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var nonce = RandomNumberGenerator.GetBytes(12);
        var keyBytes = Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(masterPassword), salt, 210_000, HashAlgorithmName.SHA256, 32);

        var plain = Encoding.UTF8.GetBytes(secretPlain);
        var cipher = new byte[plain.Length];
        var tag = new byte[16];
        using var aes = new AesGcm(keyBytes, 16);
        aes.Encrypt(nonce, plain, cipher, tag);

        using var fs = File.Create(PathFor(key));
        fs.Write(salt, 0, salt.Length);
        fs.Write(nonce, 0, nonce.Length);
        fs.Write(cipher, 0, cipher.Length);
        fs.Write(tag, 0, tag.Length);
    }

    public string? LoadSecret(string key, string masterPassword)
    {
        var path = PathFor(key);
        if (!File.Exists(path)) return null;

        var all = File.ReadAllBytes(path);
        var salt = all[..16];
        var nonce = all[16..28];
        var tag = all[^16..];
        var cipher = all[28..^16];

        var keyBytes = Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(masterPassword), salt, 210_000, HashAlgorithmName.SHA256, 32);

        var plain = new byte[cipher.Length];
        using var aes = new AesGcm(keyBytes, 16);
        aes.Decrypt(nonce, cipher, tag, plain);
        return Encoding.UTF8.GetString(plain);
    }

    public bool HasSecret(string key) => File.Exists(PathFor(key));
}
