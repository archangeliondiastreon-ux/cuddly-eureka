namespace DefiArbApp.Core.Services;

/// <summary>Par de claves post-cuanticas (ML-KEM-768 para cifrado + ML-DSA-3 para firma).</summary>
public class PqcKeyPair
{
    public byte[] KemPublic { get; set; } = System.Array.Empty<byte>();
    public byte[] KemPrivate { get; set; } = System.Array.Empty<byte>();
    public byte[] SignPublic { get; set; } = System.Array.Empty<byte>();
    public byte[] SignPrivate { get; set; } = System.Array.Empty<byte>();
}

/// <summary>
/// Cifrado "resistente a la computacion cuantica" (hybrid PQC):
/// - ML-KEM-768 (FIPS 203) encapsula una clave aleatoria (DEK)
/// - AES-256-GCM cifra el contenido con SHA-256(DEK || salt || contraseña)
/// - ML-DSA-3 (FIPS 204) firma los datos para detectar manipulaciones.
/// Nota honesta: ningun cifrado es "a prueba de todo"; el esquema hibrido PQC protege
/// datos almacenados hoy contra ataques futuros de computadoras cuanticas ("store now,
/// decrypt later"), que es el riesgo real de guardar contratos cifrados a largo plazo.
/// </summary>
public interface IQuantumSafeCrypto
{
    PqcKeyPair GenerateKeyPair();
    byte[] Encrypt(byte[] plain, byte[] kemPublic, string password);
    byte[] Decrypt(byte[] blob, byte[] kemPrivate, string password);
    byte[] Sign(byte[] data, byte[] signPrivate);
    bool Verify(byte[] data, byte[] signature, byte[] signPublic);
}
