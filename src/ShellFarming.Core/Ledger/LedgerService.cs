using System.Security.Cryptography;
using System.Text;

namespace ShellFarming.Core.Ledger;

/// Entrada del ledger: hash-chain SHA-256 (PrevHash/Hash), montos en USD con 6 decimales.
public record LedgerEntry(string UserId, string Type, decimal AmountUsd, string Note, string PrevHash, string Hash, DateTime At);

public class LedgerService
{
    private readonly List<LedgerEntry> _entries = new();
    public IReadOnlyList<LedgerEntry> Entries => _entries;

    public LedgerEntry Append(string userId, string type, decimal amountUsd, string note)
    {
        var prev = _entries.Count == 0 ? "GENESIS" : _entries[^1].Hash;
        var amount = Math.Round(amountUsd, 6);
        var at = DateTime.UtcNow;
        var hash = Sha256($"{prev}|{userId}|{type}|{amount:0.000000}|{note}|{at:O}");
        var e = new LedgerEntry(userId, type, amount, note, prev, hash, at);
        _entries.Add(e);
        return e;
    }

    public bool VerifyChain()
    {
        try
        {
            var prev = "GENESIS";
            foreach (var e in _entries)
            {
                if (e.PrevHash != prev) return false;
                var recomputed = Sha256($"{e.PrevHash}|{e.UserId}|{e.Type}|{e.AmountUsd:0.000000}|{e.Note}|{e.At:O}");
                if (recomputed != e.Hash) return false;
                prev = e.Hash;
            }
            return true;
        }
        catch { return false; }
    }

    private static string Sha256(string s)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(s));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
