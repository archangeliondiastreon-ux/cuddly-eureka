namespace DefiArbApp.Core.Services;

/// <summary>
/// Almacena secretos (clave privada) cifrados con AES-256-GCM.
/// La clave de cifrado se deriva de una contraseña maestra con PBKDF2.
/// Nunca se guarda la contraseña ni la clave en texto plano.
/// </summary>
public interface ICryptoStorage
{
    /// <summary>Guarda un secreto cifrado. Si ya existe, lo reemplaza.</summary>
    void SaveSecret(string key, string secretPlain, string masterPassword);

    /// <summary>Lee y descifra un secreto. Devuelve null si no existe.</summary>
    string? LoadSecret(string key, string masterPassword);

    bool HasSecret(string key);
}
