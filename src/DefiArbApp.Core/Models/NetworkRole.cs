namespace DefiArbApp.Core.Models;

/// <summary>Roles de la red SmartMaster (los mismos que el access control on-chain).</summary>
public enum NetworkRoleKind { Advertiser, Lender, Seller, Executor, Administrator }

/// <summary>
/// Entrada del registro de roles de la red. En SmartMaster.sol viven on-chain
/// (ADMIN/EXECUTOR/ADVERTISER/LENDER/SELLER); acá queda el registro local legible
/// con direcciones y notas (persistido en roles.json, cifrable via vault).
/// </summary>
public class NetworkRoleEntry
{
    public NetworkRoleKind Kind { get; set; }
    public string Name { get; set; } = "";
    /// <summary>Dirección on-chain del rol (vacía = configurar).</summary>
    public string Address { get; set; } = "";
    public string Notes { get; set; } = "";
}
