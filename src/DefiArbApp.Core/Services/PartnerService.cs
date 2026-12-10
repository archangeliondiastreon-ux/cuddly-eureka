using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using DefiArbApp.Core.Models;

namespace DefiArbApp.Core.Services;

/// <summary>Ver <see cref="IPartnerService"/>.</summary>
public class PartnerService : IPartnerService
{
    private static string LedgerPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "DefiArbApp", "partners.json");

    private sealed class Store
    {
        public string ReferralCode { get; set; } = "";
        public List<PartnerInfo> Partners { get; set; } = new();
        public List<ReferralEntry> Ledger { get; set; } = new();
    }

    private readonly List<PartnerInfo> _partners;

    public PartnerService()
    {
        _partners = DefaultPartners();
        var st = Load();
        if (!string.IsNullOrWhiteSpace(st.ReferralCode))
            _myCode = st.ReferralCode;
        foreach (var p in st.Partners)
            if (_partners.All(x => !x.Name.Equals(p.Name, StringComparison.OrdinalIgnoreCase)))
                _partners.Add(p);
        _ledger = st.Ledger;
    }

    /// <summary>Partners precargados: DEX del ecosistema, feeds de precios y la red de ads propia.</summary>
    public static List<PartnerInfo> DefaultPartners() => new()
    {
        new PartnerInfo
        {
            Name = "PancakeSwap", Kind = "dex",
            ApiBaseUrl = "https://api.pancakeswap.info", ReferralUrl = "https://pancakeswap.finance/?ref=defiarbapp",
            CommissionBps = 0, Notes = "DEX por defecto en BSC (router/factory preconfigurados en settings)."
        },
        new PartnerInfo
        {
            Name = "Aave V3", Kind = "dex",
            ApiBaseUrl = "https://aave.com/docs/aave-v3/guides/flash-loans", ReferralUrl = "https://app.aave.com/?referral=defiarbapp",
            CommissionBps = 0, Notes = "Fuente de flash loans (premium 0.05%) usada por SmartMaster."
        },
        new PartnerInfo
        {
            Name = "CoinGecko", Kind = "pricefeed",
            ApiBaseUrl = "https://api.coingecko.com/api/v3", ReferralUrl = "",
            CommissionBps = 0, Notes = "Feed de precios extra para el escaneo multi-par (opt-in, sin API key en free tier)."
        },
        new PartnerInfo
        {
            Name = "Piperer Net Master", Kind = "ads",
            ApiBaseUrl = "", ReferralUrl = "",
            CommissionBps = 2000, Notes = "Red de publicidad propia (ver docs/piperer-net-master-mindmap.md): 20% de lo que recauda va a la tesoreria del ecosistema."
        },
    };

    private string _myCode = "";
    private List<ReferralEntry> _ledger = new();

    public IReadOnlyList<PartnerInfo> Partners => _partners;

    public string MyReferralCode
    {
        get
        {
            if (string.IsNullOrWhiteSpace(_myCode))
            {
                // Codigo derivado de un GUID local + hash; no contiene datos del usuario.
                var raw = Guid.NewGuid().ToString("N") + DateTime.UtcNow.Ticks;
                _myCode = "DARB-" + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(raw)))[..12];
                Persist();
            }
            return _myCode;
        }
    }

    public string ReferralLink(string partnerName)
    {
        var p = Find(partnerName);
        if (p == null || string.IsNullOrWhiteSpace(p.ReferralUrl)) return "";
        var sep = p.ReferralUrl.Contains('?') ? "&" : "?";
        return $"{p.ReferralUrl}{sep}ref={MyReferralCode}";
    }

    public void RegisterPartner(PartnerInfo p)
    {
        _partners.RemoveAll(x => x.Name.Equals(p.Name, StringComparison.OrdinalIgnoreCase));
        _partners.Add(p);
        Persist();
    }

    public PartnerInfo? Find(string name) =>
        _partners.FirstOrDefault(x => x.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

    public void RecordReferral(string partnerName, string referredUserHash, decimal commissionAmount)
    {
        _ledger.Add(new ReferralEntry
        {
            Utc = DateTime.UtcNow,
            ReferredUserHash = referredUserHash,
            PartnerName = partnerName,
            CommissionAmount = commissionAmount,
            Currency = "REYNA",
            Settled = false
        });
        Persist();
    }

    public IReadOnlyList<ReferralEntry> ReferralLedger => _ledger;

    public decimal PendingCommissions => _ledger.Where(e => !e.Settled).Sum(e => e.CommissionAmount);

    private static Store Load()
    {
        try
        {
            if (File.Exists(LedgerPath))
                return JsonSerializer.Deserialize<Store>(File.ReadAllText(LedgerPath)) ?? new Store();
        }
        catch { }
        return new Store();
    }

    private void Persist()
    {
        try
        {
            var dir = Path.GetDirectoryName(LedgerPath)!;
            Directory.CreateDirectory(dir);
            var st = new Store { ReferralCode = _myCode, Partners = _partners, Ledger = _ledger };
            File.WriteAllText(LedgerPath, JsonSerializer.Serialize(st, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch { /* sin disco: queda en memoria */ }
    }
}
