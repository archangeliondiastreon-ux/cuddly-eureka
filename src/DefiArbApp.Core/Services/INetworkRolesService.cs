using DefiArbApp.Core.Models;

namespace DefiArbApp.Core.Services;

/// <summary>
/// Registro de ROLES DE LA RED (SmartMaster): publicista (advertiser = vos),
/// prestamistas (lenders: Aave V3 Pool, pools V3), vendedores (sellers: P2P/Santuario),
/// ejecutivista (executor: el bot) y administrador (admin: multisig/owner).
/// Incluye además la lista de REDES QUE FALTAN AGREGAR on-chain (para roadmap).
/// </summary>
public interface INetworkRolesService
{
    IReadOnlyList<NetworkRoleEntry> Roles { get; }
    /// <summary>Redes/integradoras que todavía no están en la blockchain (roadmap on-chain).</summary>
    IReadOnlyList<string> MissingNetworks { get; }
    NetworkRoleEntry? Get(NetworkRoleKind kind);
    void SetAddress(NetworkRoleKind kind, string address, string? notes = null);
}
