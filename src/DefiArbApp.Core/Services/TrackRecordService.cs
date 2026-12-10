using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using DefiArbApp.Core.Models;

namespace DefiArbApp.Core.Services;

/// <summary>
/// Implementacion del track record. Estado actual: COMING SOON.
/// - Los registros on-chain se leeran con eth_getLogs de los contratos
///   P2PEscrow (eventos Created/Funded/Released/Disputed/Resolved) y ReynaToken
///   (Transfer), cada uno con txHash verificable. Mientras tanto Entries queda vacio
///   para no mostrar datos inventados.
/// - La parte de ingresos por publicidad destinada a REYNA se anota en un ledger
///   local (reyna_ads.json); el envio on-chain a la tesoreria es coming soon.
/// </summary>
public class TrackRecordService : ITrackRecordService
{
    private record AdShareRecord(DateTime Utc, string Source, decimal EstimatedRevenue, int BpsToToken);

    public bool IsComingSoon => true;

    public IReadOnlyList<TrackRecordEntry> Entries { get; } = Array.Empty<TrackRecordEntry>();

    public IReadOnlyList<ComingSoonFeature> ComingSoonFeatures { get; } = new List<ComingSoonFeature>
    {
        new() {
            Icon = "📱", Title = "Arbitraje P2P desde celular y tableta",
            Description = "Trading P2P de cripto con escrow on-chain (contracts/P2PEscrow.sol): el vendedor deposita en el contrato, el comprador paga fiat off-chain y confirma; la app nunca custodia fondos. Disponible en los heads Android e iOS."
        },
        new() {
            Icon = "🪙", Title = "Token de publicidad REYNA",
            Description = "Contrato BEP-20 propio (contracts/ReynaToken.sol). Parte de los ingresos por publicidad se destina a la tesoreria del token. No promete retorno: es un token de utilidad de alto riesgo. DYOR."
        },
        new() {
            Icon = "💸", Title = "Pagar envios de grandes sumas con REYNA",
            Description = "Transferencias de montos grandes en REYNA usando el escrow P2P (pagos entre usuarios verificables on-chain). Recorda obligaciones fiscales/KYC-AML segun tu jurisdiccion."
        },
        new() {
            Icon = "🔁", Title = "Arbitraje multi-stable entre exchangers y PancakeSwap",
            Description = "Operar con varias stablecoins (USDT, USDC, BUSD, DAI...) en PancakeSwap y otros exchangers listados, con contratos verificados y precios on-chain."
        },
        new() {
            Icon = "🧩", Title = "Captcha con anuncio (opt-in)",
            Description = "En acciones sensibles podes verificar con un captcha comun o, voluntariamente, con un anuncio rewarded siempre etiquetado como anuncio. Parte de esos ingresos va a la tesoreria de REYNA."
        },
        new() {
            Icon = "🏦", Title = "Reynas: billete DeFi fiat (ARS) 1:1 con reservas",
            Description = "Concepto 'primera divisa fiat on-chain': token referenciado a pesos con reservas fiat 1:1 en fideicomiso bankruptcy-remote (NUNCA emitido desde pools ni valorado por el patrimonio del exchanger), redencion a la par desde reservas, prueba de reservas on-chain y licencias (PSAV/CNV en AR, EMT/MiCA en UE). Ver docs/reynas-concept.md. Requiere dictamen legal antes de implementarse."
        },
        new() {
            Icon = "🌿", Title = "Productos holísticos — Terrenos Etéricos Espirituales (coming soon)",
            Description = "Página de productos holísticos en la landing (landing/index.html). Solo gente seria: email verificado en la app y, para operaciones grandes, 2FA (Google Authenticator) activo. Sin spam ni esquemas piramidales; pagos grandes via escrow on-chain con el token del ecosistema (coming soon)."
        },
        new() {
            Icon = "🛕", Title = "Santuario: mercado estilo Mercado Libre para servicios holísticos y objetos etéricos (coming soon)",
            Description = "Proyecto de diseño conceptual en docs/santuario-concept.md: marketplace con escrow, KYC de vendedores, listing papers, regulaciones estrictas anti-estafa (solo gente seria, cero homescammers), contrato legal marco, habilitación comercial (despensa) y garantía patrimonial del vendedor por 1 año registrada (ejecutable solo por vía judicial) + fondo de compensación. Los 'objetos etéricos' se publican con metadatos de 'plano dimensional elegido' como creencia declarada del vendedor, sin promesas de efectos paranormales ni magia negra. Referencia empírica internacional (EE.UU./Stargate, URSS, China, Reino Unido; magia como psicología): la revisión científica no demostró efectos paranormales replicables."
        },
        new() {
            Icon = "🪙", Title = "Receptáculo Santo (SANT) respaldado 1:1 en metales finos (coming soon)",
            Description = "Contrato borrador pionero contracts/SantoReceptacle.sol + concepto/legalidad en docs/santo-metales-finos-concept.md: token respaldado 1:1 por oro/plata físicos en fideicomiso bankruptcy-remote, emisión solo contra depósito verificado (attestationHash), redención a la par por metal físico, prueba de reservas on-chain y auditoría trimestral. El nombre 'Santo' es simbología, no respaldo sobrenatural; no promete retorno ni resultados garantizados. Requiere PSAV ante la CNV (Ley 27.739) y dictamen legal; en la UE sería ART/EMT bajo MiCA."
        }
    };

    private static string LedgerPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "DefiArbApp", "reyna_ads.json");

    public decimal TotalAdShareAccrued => Load().Sum(r => r.EstimatedRevenue * r.BpsToToken / 10000m);

    public void RecordAdRevenueShare(string source, decimal estimatedAdRevenue)
    {
        var bps = AppServices.Settings.AdRevenueToTokenBps;
        var records = Load();
        records.Add(new AdShareRecord(DateTime.UtcNow, source, estimatedAdRevenue, bps));
        var dir = Path.GetDirectoryName(LedgerPath)!;
        Directory.CreateDirectory(dir);
        File.WriteAllText(LedgerPath, JsonSerializer.Serialize(records, new JsonSerializerOptions { WriteIndented = true }));
        // el % configurado de esos ingresos se acredita como cashback a usuarios verificados
        if (AppServices.Cashback != null) AppServices.Cashback.Accrue(estimatedAdRevenue, source);
    }

    private static List<AdShareRecord> Load()
    {
        try
        {
            if (File.Exists(LedgerPath))
                return JsonSerializer.Deserialize<List<AdShareRecord>>(File.ReadAllText(LedgerPath)) ?? new();
        }
        catch { }
        return new List<AdShareRecord>();
    }
}
