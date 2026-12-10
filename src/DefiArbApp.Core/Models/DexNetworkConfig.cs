using System.Text.Json;

namespace DefiArbApp.Core.Models;

/// <summary>
/// Entrada de un exchanger DeFi (DEX) en el catalogo multi-chain (config/dexs.example.json).
/// Coincide 1:1 con lo que se registra on-chain en contracts/dex/DexRegistry.sol.
/// </summary>
public class DexEntry
{
    /// <summary>Id normalizado, ej. "pancakeswap-v2" (on-chain: keccak256 del id).</summary>
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    /// <summary>V2 (router estilo Uniswap V2, ejecutable por SmartMaster) | V3 | Solidly | Aggregator.</summary>
    public string Type { get; set; } = "V2";
    public string Router { get; set; } = "";
    public string Factory { get; set; } = "";
    public string Quoter { get; set; } = "";
    /// <summary>Fee por salto en bps para DEX V2 (25 = 0.25%); 0 si usa tiers.</summary>
    public int FeeBps { get; set; }
    /// <summary>Fee tier default en V3 (100/500/3000/10000); 0 si no aplica.</summary>
    public int FeeTier { get; set; }
    public bool Active { get; set; } = true;
    public string Note { get; set; } = "";
}

/// <summary>Provider de flash loans en una red (Aave V3 Pool, pool V3, etc.).</summary>
public class LenderEntry
{
    public string Provider { get; set; } = "";
    /// <summary>aave-v3 | pancake-v3-pool | venus | otro.</summary>
    public string Kind { get; set; } = "";
    public bool Active { get; set; } = true;
    public string Note { get; set; } = "";
}

/// <summary>DEXs y lenders de una red EVM dentro del catalogo.</summary>
public class ChainDexCatalog
{
    public long ChainId { get; set; }
    public string Name { get; set; } = "";
    public string WrappedNative { get; set; } = "";
    public List<DexEntry> Dexs { get; set; } = new();
    public List<LenderEntry> Lenders { get; set; } = new();
}

/// <summary>Catalogo completo de exchangers DeFi por red (config/dexs.example.json).</summary>
public class DexCatalog
{
    public string Comment { get; set; } = "";
    public List<ChainDexCatalog> Chains { get; set; } = new();

    public ChainDexCatalog? ForChain(long chainId) => Chains.FirstOrDefault(c => c.ChainId == chainId);

    /// <summary>Carga el catalogo desde un JSON (ruta absoluta o relativa al directorio de la app).
    /// Si el archivo no existe o falla, devuelve un catalogo vacio (nunca rompe el arranque).</summary>
    public static DexCatalog Load(string path)
    {
        try
        {
            var full = Path.IsPathRooted(path) ? path : Path.Combine(AppContext.BaseDirectory, path);
            if (!File.Exists(full)) return new DexCatalog();
            return JsonSerializer.Deserialize<DexCatalog>(File.ReadAllText(full)) ?? new DexCatalog();
        }
        catch { return new DexCatalog(); }
    }
}

/// <summary>Una red EVM registrada en la red SmartMaster (config/networks.example.json).
/// Coincide 1:1 con lo que se registra on-chain en contracts/networks/ChainRegistry.sol (hub).</summary>
public class NetworkEntry
{
    public long ChainId { get; set; }
    public string Name { get; set; } = "";
    public string WrappedNative { get; set; } = "";
    public string Rpc { get; set; } = "";
    public string SmartMaster { get; set; } = "";   // contrato desplegado en esa chain (vacio = pendiente)
    public string DexRegistry { get; set; } = "";   // DexRegistry desplegado en esa chain
    public string ChainRegistry { get; set; } = ""; // hub ChainRegistry (normalmente solo en la chain hub)
    public string ReynaToken { get; set; } = "";    // REYNA desplegado en esa chain
    public string SantToken { get; set; } = "";     // SANT desplegado en esa chain
    public bool Active { get; set; }
    public bool Testnet { get; set; }
}

/// <summary>Catalogo de redes EVM de la red SmartMaster (config/networks.example.json).</summary>
public class NetworkCatalog
{
    public string Comment { get; set; } = "";
    /// <summary>Chain donde esta desplegado el hub ChainRegistry (ej. 56 = BSC mainnet).</summary>
    public long HubChainId { get; set; } = 56;
    public List<NetworkEntry> Networks { get; set; } = new();

    public NetworkEntry? ForChain(long chainId) => Networks.FirstOrDefault(n => n.ChainId == chainId);

    public static NetworkCatalog Load(string path)
    {
        try
        {
            var full = Path.IsPathRooted(path) ? path : Path.Combine(AppContext.BaseDirectory, path);
            if (!File.Exists(full)) return new NetworkCatalog();
            return JsonSerializer.Deserialize<NetworkCatalog>(File.ReadAllText(full)) ?? new NetworkCatalog();
        }
        catch { return new NetworkCatalog(); }
    }
}
