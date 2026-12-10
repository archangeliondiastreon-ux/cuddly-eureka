namespace DefiArbApp.Core.Models;

/// <summary>
/// Registro del track record. Cuando el modulo este activo, cada entrada
/// corresponde a una transaccion real verificable on-chain (tx hash + chainId).
/// </summary>
public class TrackRecordEntry
{
    public System.DateTime DateUtc { get; set; }
    public string Type { get; set; } = "";        // arbitraje | p2p | pago_reyna | ad_share
    public string Description { get; set; } = "";
    public string TxHash { get; set; } = "";      // verificable en el explorador de bloques
    public long ChainId { get; set; }
    public bool VerifiedOnChain { get; set; }
}
