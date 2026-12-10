using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using DefiArbApp.Core.Models;

namespace DefiArbApp.Core.Services;

/// <summary>Ver <see cref="INetworkRolesService"/>.</summary>
public class NetworkRolesService : INetworkRolesService
{
    private static string StorePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "DefiArbApp", "roles.json");

    private readonly List<NetworkRoleEntry> _roles = Defaults();

    // Redes que faltan integrar on-chain (roadmap): cada una es un lender/router nuevo.
    public static readonly string[] Missing = new[]
    {
        "Aave V3 en otras chains (Ethereum, Arbitrum, Base, Polygon) como prestamista",
        "PancakeSwap V3 pools en otras chains EVM como prestamistas",
        "Venus (BNB Chain) como prestamista de flash loans",
        "Biswap / Thena (BNB Chain) como DEX/router adicional",
        "Uniswap V3 (Ethereum, Base, Arbitrum) como router + prestamista",
        "Curve / Ellipsis (multi-stable) para arbitraje de estables",
        "P2PEscrow desplegado con SELLER_ROLE para vendedores verificados",
        "Santuario marketplace on-chain (escrow + garantía) con rol vendedor",
    };

    public NetworkRolesService()
    {
        try
        {
            if (File.Exists(StorePath))
            {
                var saved = JsonSerializer.Deserialize<List<NetworkRoleEntry>>(File.ReadAllText(StorePath));
                if (saved != null)
                    foreach (var s in saved)
                    {
                        var d = _roles.FirstOrDefault(r => r.Kind == s.Kind);
                        if (d != null) { d.Address = s.Address; d.Notes = s.Notes; }
                    }
            }
        }
        catch { }
    }

    public static List<NetworkRoleEntry> Defaults() => new()
    {
        new NetworkRoleEntry { Kind = NetworkRoleKind.Advertiser, Name = "Publicista (vos)",
            Address = "", Notes = "Quien pone la publicidad en la app y fondea la tesorería con esos ingresos (ADVERTISER_ROLE on-chain). Recibe cashback de anunciante (AdvertiserCashbackBps)." },
        new NetworkRoleEntry { Kind = NetworkRoleKind.Lender, Name = "Prestamistas (flash loans)",
            Address = "", Notes = "Aave V3 Pool y pools V3 de PancakeSwap (LENDER_ROLE on-chain, registrar con registerLender). Su fee/premium se les paga a ellos (LPs/protocolo), no a nosotros. Verificar direcciones en app.aave.com / developer.pancakeswap.finance." },
        new NetworkRoleEntry { Kind = NetworkRoleKind.Executor, Name = "Ejecutivista (bot)",
            Address = "", Notes = "Dirección que ejecuta los arbitrajes (EXECUTOR_ROLE on-chain, startArb*). La app firma desde el vault cifrado; la clave nunca está en el proceso del trader." },
        new NetworkRoleEntry { Kind = NetworkRoleKind.Administrator, Name = "Administrador (multisig)",
            Address = "", Notes = "Owner/multisig del contrato (ADMIN_ROLE): params, pausa, roles, destinos. En modo sostenibilidad, no puede retirar reservas a privados." },
        new NetworkRoleEntry { Kind = NetworkRoleKind.Seller, Name = "Vendedores (P2P / Santuario)",
            Address = "", Notes = "Vendedores verificados con SELLER_ROLE (P2PEscrow.sol / Santuario): KYC de vendedor + garantía patrimonial 1 año." },
    };

    public IReadOnlyList<NetworkRoleEntry> Roles => _roles;
    public IReadOnlyList<string> MissingNetworks => Missing;

    public NetworkRoleEntry? Get(NetworkRoleKind kind) => _roles.FirstOrDefault(r => r.Kind == kind);

    public void SetAddress(NetworkRoleKind kind, string address, string? notes = null)
    {
        var r = Get(kind);
        if (r == null) return;
        r.Address = address?.Trim() ?? "";
        if (notes != null) r.Notes = notes;
        Persist();
    }

    private void Persist()
    {
        try
        {
            var dir = Path.GetDirectoryName(StorePath)!;
            Directory.CreateDirectory(dir);
            File.WriteAllText(StorePath, JsonSerializer.Serialize(_roles, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch { }
    }
}
