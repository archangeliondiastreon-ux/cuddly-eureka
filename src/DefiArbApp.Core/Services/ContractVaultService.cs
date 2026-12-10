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
/// Vault de contratos: cada contrato (direccion, DEX, hash del source) se cifra
/// con el esquema PQC hibrido (ML-KEM-768 + AES-256-GCM) usando las claves del
/// dispositivo (ellas mismas protegidas con la contraseña maestra via ICryptoStorage)
/// y se firma con ML-DSA-3 para detectar manipulaciones del archivo.
/// </summary>
public interface IContractVault
{
    bool HasDeviceKeys { get; }
    /// <summary>Crea (o carga) el par de claves PQC del dispositivo, protegidas con la contraseña maestra.</summary>
    void EnsureDeviceKeys(string masterPassword);
    /// <summary>Cifra y guarda un contrato en el vault. Devuelve el id.</summary>
    string Store(ContractRecord record, string masterPassword);
    /// <summary>Lista metadatos (sin descifrar).</summary>
    IReadOnlyList<ContractRecord> ListMetadata();
    /// <summary>Descifra un contrato y verifica su firma ML-DSA. Null si falla.</summary>
    ContractRecord? Open(string id, string masterPassword);
}

public class ContractVaultService : IContractVault
{
    private readonly string _dir;
    private readonly IQuantumSafeCrypto _pqc;

    private string IndexPath => Path.Combine(_dir, "index.json");

    public ContractVaultService(IQuantumSafeCrypto pqc)
    {
        _pqc = pqc;
        _dir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "DefiArbApp", "vault");
        Directory.CreateDirectory(_dir);
    }

    public bool HasDeviceKeys => AppServices.Crypto.HasSecret("pqc-kem-priv");

    public void EnsureDeviceKeys(string masterPassword)
    {
        if (HasDeviceKeys) return;
        var kp = _pqc.GenerateKeyPair();
        AppServices.Crypto.SaveSecret("pqc-kem-pub", Convert.ToBase64String(kp.KemPublic), masterPassword);
        AppServices.Crypto.SaveSecret("pqc-kem-priv", Convert.ToBase64String(kp.KemPrivate), masterPassword);
        AppServices.Crypto.SaveSecret("pqc-sign-pub", Convert.ToBase64String(kp.SignPublic), masterPassword);
        AppServices.Crypto.SaveSecret("pqc-sign-priv", Convert.ToBase64String(kp.SignPrivate), masterPassword);
    }

    private PqcKeyPair LoadKeys(string masterPassword)
    {
        return new PqcKeyPair
        {
            KemPublic = Convert.FromBase64String(AppServices.Crypto.LoadSecret("pqc-kem-pub", masterPassword)!),
            KemPrivate = Convert.FromBase64String(AppServices.Crypto.LoadSecret("pqc-kem-priv", masterPassword)!),
            SignPublic = Convert.FromBase64String(AppServices.Crypto.LoadSecret("pqc-sign-pub", masterPassword)!),
            SignPrivate = Convert.FromBase64String(AppServices.Crypto.LoadSecret("pqc-sign-priv", masterPassword)!)
        };
    }

    public string Store(ContractRecord record, string masterPassword)
    {
        EnsureDeviceKeys(masterPassword);
        var keys = LoadKeys(masterPassword);

        record.Signature = Array.Empty<byte>();
        var json = JsonSerializer.Serialize(record);
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(json));
        record.Signature = _pqc.Sign(hash, keys.SignPrivate);

        var payload = JsonSerializer.Serialize(record);
        var blob = _pqc.Encrypt(Encoding.UTF8.GetBytes(payload), keys.KemPublic, masterPassword);
        File.WriteAllBytes(Path.Combine(_dir, record.Id + ".vault"), blob);

        var index = LoadIndex();
        index.RemoveAll(r => r.Id == record.Id);
        index.Add(new ContractRecord
        {
            Id = record.Id, Name = record.Name, ChainId = record.ChainId,
            Address = record.Address, Dex = record.Dex,
            SourceHashSha256 = record.SourceHashSha256, CreatedAtUtc = record.CreatedAtUtc
        });
        File.WriteAllText(IndexPath, JsonSerializer.Serialize(index, new JsonSerializerOptions { WriteIndented = true }));
        return record.Id;
    }

    public IReadOnlyList<ContractRecord> ListMetadata() => LoadIndex();

    public ContractRecord? Open(string id, string masterPassword)
    {
        try
        {
            var path = Path.Combine(_dir, id + ".vault");
            if (!File.Exists(path)) return null;
            EnsureDeviceKeys(masterPassword);
            var keys = LoadKeys(masterPassword);
            var blob = File.ReadAllBytes(path);
            var plain = _pqc.Decrypt(blob, keys.KemPrivate, masterPassword);
            var rec = JsonSerializer.Deserialize<ContractRecord>(Encoding.UTF8.GetString(plain));
            if (rec == null) return null;

            // verificar firma ML-DSA-3 (integridad)
            var sig = rec.Signature;
            rec.Signature = Array.Empty<byte>();
            var hash = SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(rec)));
            if (!_pqc.Verify(hash, sig, keys.SignPublic)) return null;
            rec.Signature = sig;
            return rec;
        }
        catch { return null; }
    }

    private List<ContractRecord> LoadIndex()
    {
        try
        {
            if (File.Exists(IndexPath))
                return JsonSerializer.Deserialize<List<ContractRecord>>(File.ReadAllText(IndexPath)) ?? new();
        }
        catch { }
        return new List<ContractRecord>();
    }
}
