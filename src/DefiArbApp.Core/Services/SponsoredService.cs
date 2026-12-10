using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using DefiArbApp.Core.Models;
using Nethereum.Web3;

namespace DefiArbApp.Core.Services;

public class SponsoredService : ISponsoredService
{
    private readonly string _filePath;
    private readonly string _cashbackPath;
    private List<SponsoredProject> _items = new();
    private Dictionary<string, double> _advertiserCashback = new();

    public SponsoredService()
    {
        var dir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "DefiArbApp");
        _filePath = Path.Combine(dir, "sponsored.json");
        _cashbackPath = Path.Combine(dir, "advertiser-cashback.json");
        try
        {
            if (File.Exists(_cashbackPath))
                _advertiserCashback = JsonSerializer.Deserialize<Dictionary<string, double>>(File.ReadAllText(_cashbackPath)) ?? new();
        }
        catch { }
    }

    /// <summary>Cashback del anunciante: bps sobre el fee que pagó por anunciarse (default 10%).</summary>
    public static double ComputeAdvertiserCashback(double feeUsd, int bps) => feeUsd * bps / 10000.0;

    public IReadOnlyDictionary<string, double> AdvertiserCashbackLedger => _advertiserCashback;

    public double AdvertiserCashbackBalance(string advertiserId) =>
        _advertiserCashback.TryGetValue(advertiserId ?? "", out var v) ? v : 0;

    /// <summary>Registra el pago del fee de un proyecto y acredita cashback a su anunciante.</summary>
    public void RecordFeePayment(string projectId, double feeUsd)
    {
        Mutate(projectId, i =>
        {
            i.FeePaidUsd += feeUsd;
            if (!string.IsNullOrWhiteSpace(i.AdvertiserId))
            {
                var cb = ComputeAdvertiserCashback(feeUsd, AppServices.Settings.AdvertiserCashbackBps);
                _advertiserCashback[i.AdvertiserId] = AdvertiserCashbackBalance(i.AdvertiserId) + cb;
                SaveCashback();
                System.Diagnostics.Debug.WriteLine($"[ADVERTISER CASHBACK] {i.AdvertiserId}: +{cb} USD (fee {feeUsd})");
            }
        });
    }

    private void SaveCashback()
    {
        try
        {
            var dir = Path.GetDirectoryName(_cashbackPath)!;
            Directory.CreateDirectory(dir);
            File.WriteAllText(_cashbackPath, JsonSerializer.Serialize(_advertiserCashback, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch { }
    }

    public double TotalFeesUsd => _items.Where(i => i.Active).Sum(i => i.FeePaidUsd);

    public IReadOnlyList<SponsoredProject> GetActive() =>
        _items.Where(i => i.Active && i.Verified).ToList(); // SOLO verificados se muestran

    public async Task ReloadAsync()
    {
        try
        {
            if (File.Exists(_filePath))
            {
                _items = JsonSerializer.Deserialize<List<SponsoredProject>>(await File.ReadAllTextAsync(_filePath)) ?? new();
            }
            else
            {
                // Semilla de ejemplo (editar sponsored.json para los reales)
                _items = new()
                {
                    new SponsoredProject
                    {
                        Name = "Ejemplo: Tu proyecto aca",
                        Tagline = "Paga un fee y tu proyecto aparece aca con badge Patrocinado.",
                        Url = "https://github.com/archangeliondiastreon-ux/defi-arb-app",
                        Verified = true,
                        FeePaidUsd = 50,
                        Active = true
                    }
                };
                await SaveAsync();
            }
        }
        catch { _items = new(); }
    }

    /// <summary>Verificacion on-chain: el contrato debe existir en la chain (bytecode no vacio).</summary>
    public async Task<bool> VerifyContractAsync(string contractAddress)
    {
        try
        {
            var s = AppServices.Settings;
            var web3 = new Web3(s.RpcUrl);
            var code = await web3.Eth.GetCode.SendRequestAsync(contractAddress);
            return !string.IsNullOrEmpty(code) && code.Length > 2; // "0x" + algo de bytecode
        }
        catch { return false; }
    }

    public void RecordImpression(string id) => Mutate(id, i => i.Impressions++);
    public void RecordClick(string id) => Mutate(id, i => i.Clicks++);

    public void Report(string id, string reason)
    {
        // En produccion: enviar a un endpoint propio. Aca queda en el log local.
        Mutate(id, i => i.Active = false); // se desactiva hasta revision manual
        System.Diagnostics.Debug.WriteLine($"[SPONSORED REPORT] {id}: {reason}");
    }

    private void Mutate(string id, Action<SponsoredProject> action)
    {
        var item = _items.FirstOrDefault(i => i.Id == id);
        if (item != null)
        {
            action(item);
            _ = SaveAsync();
        }
    }

    private Task SaveAsync() =>
        File.WriteAllTextAsync(_filePath, JsonSerializer.Serialize(_items, new JsonSerializerOptions { WriteIndented = true }));
}
