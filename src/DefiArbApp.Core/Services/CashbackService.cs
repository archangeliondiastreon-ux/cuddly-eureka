using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace DefiArbApp.Core.Services;

public class CashbackService : ICashbackService
{
    private static string LedgerPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "DefiArbApp", "cashback.json");

    public decimal Balance => Load().Sum(e => e.CashbackAmount);
    public IReadOnlyList<CashbackEntry> Entries => Load();

    /// <summary>Calcula el cashback: bps sobre el ingreso de publicidad (2000 bps = 20%).</summary>
    public static decimal ComputeCashback(decimal adRevenueEstimated, int bps) =>
        adRevenueEstimated * bps / 10000m;

    public void Accrue(decimal adRevenueEstimated, string source)
    {
        var bps = AppServices.Settings.CashbackBps;
        var amount = ComputeCashback(adRevenueEstimated, bps);
        if (amount <= 0) return;
        var entries = Load();
        entries.Add(new CashbackEntry
        {
            Utc = DateTime.UtcNow,
            AdRevenueEstimated = adRevenueEstimated,
            CashbackAmount = amount,
            Bps = bps,
            Source = source
        });
        var dir = Path.GetDirectoryName(LedgerPath)!;
        Directory.CreateDirectory(dir);
        File.WriteAllText(LedgerPath, JsonSerializer.Serialize(entries, new JsonSerializerOptions { WriteIndented = true }));
    }

    private static List<CashbackEntry> Load()
    {
        try
        {
            if (File.Exists(LedgerPath))
                return JsonSerializer.Deserialize<List<CashbackEntry>>(File.ReadAllText(LedgerPath)) ?? new();
        }
        catch { }
        return new List<CashbackEntry>();
    }
}
