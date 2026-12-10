namespace DefiArbApp.Core.Models;

/// <summary>
/// Registro de un contrato (Uniswap / PancakeSwap / propio) guardado en el vault
/// cifrado con PQC hibrido y firmado con ML-DSA-3.
/// </summary>
public class ContractRecord
{
    public string Id { get; set; } = System.Guid.NewGuid().ToString("N");
    public string Name { get; set; } = "";
    public long ChainId { get; set; }
    public string Address { get; set; } = "";
    public string Dex { get; set; } = "";               // Uniswap / PancakeSwap / propio
    public string SourceHashSha256 { get; set; } = "";  // hash del .sol desplegado
    public System.DateTime CreatedAtUtc { get; set; } = System.DateTime.UtcNow;
    public byte[] Signature { get; set; } = System.Array.Empty<byte>(); // ML-DSA-3 sobre el JSON (sin este campo)
}
