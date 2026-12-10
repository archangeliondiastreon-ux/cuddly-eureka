using System;
using System.Security.Cryptography;
using System.Text;
using Org.BouncyCastle.Pqc.Crypto;
using Org.BouncyCastle.Pqc.Crypto.Crystals.Dilithium;
using Org.BouncyCastle.Pqc.Crypto.Crystals.Kyber;
using Org.BouncyCastle.Security;

namespace DefiArbApp.Core.Services;

/// <summary>
/// Implementacion PQC con BouncyCastle 2.7.0:
/// ML-KEM-768 (FIPS 203) + AES-256-GCM (hibrido) y ML-DSA-3 (FIPS 204) para firmas.
/// Formato del blob cifrado: [4B len][encaps ML-KEM][16B salt][12B nonce][cipher+tag AES-GCM].
/// </summary>
public class QuantumSafeCryptoService : IQuantumSafeCrypto
{
    public PqcKeyPair GenerateKeyPair()
    {
        var rng = RandomNumberGenerator.Create();

        var kemGen = new KyberKeyPairGenerator();
        kemGen.Init(new KyberKeyGenerationParameters(rng, KyberParameters.kyber768));
        var kem = kemGen.GenerateKeyPair();

        var signGen = new DilithiumKeyPairGenerator();
        signGen.Init(new DilithiumKeyGenerationParameters(rng, DilithiumParameters.dilithium3));
        var sign = signGen.GenerateKeyPair();

        return new PqcKeyPair
        {
            KemPublic = ((KyberPublicKeyParameters)kem.Public).GetEncoded(),
            KemPrivate = ((KyberPrivateKeyParameters)kem.Private).GetEncoded(),
            SignPublic = ((DilithiumPublicKeyParameters)sign.Public).GetEncoded(),
            SignPrivate = ((DilithiumPrivateKeyParameters)sign.Private).GetEncoded()
        };
    }

    public byte[] Encrypt(byte[] plain, byte[] kemPublic, string password)
    {
        var pub = new KyberPublicKeyParameters(KyberParameters.kyber768, kemPublic);
        var kem = new KyberKEMGenerator(RandomNumberGenerator.Create());
        SecretWithEncapsulation swe = kem.GenerateEncapsulated(pub);
        byte[] dek = swe.GetSecret();          // clave aleatoria de cifrado (ML-KEM)
        byte[] enc = swe.GetEncapsulation();   // va dentro del blob

        byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] nonce = RandomNumberGenerator.GetBytes(12);
        byte[] aesKey = AesKey(dek, salt, password);

        byte[] cipher = new byte[plain.Length];
        byte[] tag = new byte[16];
        using (var aes = new AesGcm(aesKey, 16))
            aes.Encrypt(nonce, plain, cipher, tag);

        using var ms = new System.IO.MemoryStream();
        using var w = new System.IO.BinaryWriter(ms);
        w.Write(enc.Length);
        w.Write(enc);
        w.Write(salt);
        w.Write(nonce);
        w.Write(cipher);
        w.Write(tag);
        return ms.ToArray();
    }

    public byte[] Decrypt(byte[] blob, byte[] kemPrivate, string password)
    {
        using var ms = new System.IO.MemoryStream(blob);
        using var r = new System.IO.BinaryReader(ms);
        int encLen = r.ReadInt32();
        byte[] enc = r.ReadBytes(encLen);
        byte[] salt = r.ReadBytes(16);
        byte[] nonce = r.ReadBytes(12);
        int cipherLen = (int)(ms.Length - ms.Position) - 16;
        byte[] cipher = r.ReadBytes(cipherLen);
        byte[] tag = r.ReadBytes(16);

        var priv = new KyberPrivateKeyParameters(KyberParameters.kyber768, kemPrivate);
        var extractor = new KyberKEMExtractor(priv);
        byte[] dek = extractor.ExtractSecret(enc); // clave erronea => rechazo implicito => tag falla

        byte[] aesKey = AesKey(dek, salt, password);
        byte[] plain = new byte[cipher.Length];
        using (var aes = new AesGcm(aesKey, 16))
            aes.Decrypt(nonce, cipher, tag, plain); // CryptographicException si la contraseña/llave es incorrecta
        return plain;
    }

    public byte[] Sign(byte[] data, byte[] signPrivate)
    {
        var priv = new DilithiumPrivateKeyParameters(DilithiumParameters.dilithium3, signPrivate);
        var signer = new DilithiumSigner();
        signer.Init(true, priv);
        signer.BlockUpdate(data, 0, data.Length);
        return signer.GenerateSignature();
    }

    public bool Verify(byte[] data, byte[] signature, byte[] signPublic)
    {
        try
        {
            var pub = new DilithiumPublicKeyParameters(DilithiumParameters.dilithium3, signPublic);
            var signer = new DilithiumSigner();
            signer.Init(false, pub);
            signer.BlockUpdate(data, 0, data.Length);
            return signer.VerifySignature(signature);
        }
        catch { return false; }
    }

    private static byte[] AesKey(byte[] dek, byte[] salt, string password)
    {
        using var sha = SHA256.Create();
        sha.TransformBlock(dek, 0, dek.Length, null, 0);
        sha.TransformBlock(salt, 0, salt.Length, null, 0);
        var pw = Encoding.UTF8.GetBytes(password ?? "");
        sha.TransformFinalBlock(pw, 0, pw.Length);
        return sha.Hash!;
    }
}
