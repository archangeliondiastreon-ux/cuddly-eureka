using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;
using DefiArbApp.Core.Models;

namespace DefiArbApp.Core.Services;

/// <summary>Ver <see cref="IRiskBoardService"/>.</summary>
public class RiskBoardService : IRiskBoardService
{
    private static string BoardPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "DefiArbApp", "riskboard.json");

    private sealed class Store
    {
        public List<RiskPost> Posts { get; set; } = new();
        public HashSet<string> Voted { get; set; } = new();
    }

    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(10) };
    private Store _store;
    private readonly string _authorHash;

    public RiskBoardService()
    {
        _store = Load();
        _authorHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(InstallId())))[..16];
    }

    private static string InstallId()
    {
        // install-id local: GUID persistido aparte de cualquier cuenta (seudónimo del foro).
        var p = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "DefiArbApp", "install-id.txt");
        try
        {
            if (File.Exists(p)) return File.ReadAllText(p).Trim();
            var id = Guid.NewGuid().ToString("N");
            Directory.CreateDirectory(Path.GetDirectoryName(p)!);
            File.WriteAllText(p, id);
            return id;
        }
        catch { return Guid.NewGuid().ToString("N"); }
    }

    public int ReportThreshold => 9;

    public RiskPost AddPost(string title, string body, RiskCategory category, string evidenceUrl = "", string tags = "")
    {
        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(body)) throw new ArgumentException("Título y cuerpo son obligatorios");
        // Regla: las afirmaciones de estafa exigen evidencia verificable.
        if (category == RiskCategory.Scam && string.IsNullOrWhiteSpace(evidenceUrl))
            throw new ArgumentException("Las publicaciones de estafa (Scam) requieren EvidenceUrl con prueba verificable (tx, contrato o dominio).");
        var post = new RiskPost
        {
            Id = Guid.NewGuid().ToString("N")[..12],
            Title = title.Trim(),
            Body = body.Trim(),
            Category = category,
            AuthorHash = _authorHash,
            CreatedUtc = DateTime.UtcNow,
            EvidenceUrl = evidenceUrl.Trim(),
            Tags = tags.Trim()
        };
        _store.Posts.Add(post);
        Persist();
        return post;
    }

    public bool Vote(string postId, int delta)
    {
        if (delta is not (1 or -1)) return false;
        var post = _store.Posts.FirstOrDefault(p => p.Id == postId);
        if (post == null || post.Hidden) return false;
        var key = postId + ":" + delta;
        if (_store.Voted.Contains(key)) return false; // un voto por publicación
        _store.Voted.Add(key);
        if (delta > 0) post.UpVotes++; else post.DownVotes++;
        Persist();
        return true;
    }

    public bool Report(string postId, string reason)
    {
        var post = _store.Posts.FirstOrDefault(p => p.Id == postId);
        if (post == null) return false;
        post.ReportCount++;
        if (post.ReportCount >= ReportThreshold)
            post.Hidden = true; // 9 strikes: se oculta localmente (el fraude grave va a denuncia penal, no a "multas privadas")
        Persist();
        return true;
    }

    public IReadOnlyList<RiskPost> List(RiskCategory? category = null, string sort = "top") =>
        _store.Posts
            .Where(p => !p.Hidden && (category == null || p.Category == category))
            .OrderByDescending(p => sort == "new" ? p.CreatedUtc.Ticks : p.Score)
            .ToList();

    public string ExportJson() => JsonSerializer.Serialize(_store.Posts, new JsonSerializerOptions { WriteIndented = true });

    public string ExportRss()
    {
        var items = string.Join("\n", _store.Posts.Where(p => !p.Hidden).Select(p =>
            $"    <item><title>{SecurityElement.Escape(p.Title)}</title>" +
            $"<description>{SecurityElement.Escape(p.Category + ": " + p.Body)}</description>" +
            $"<link>{SecurityElement.Escape(p.EvidenceUrl)}</link>" +
            $"<pubDate>{p.CreatedUtc:R}</pubDate></item>"));
        return $"<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n<rss version=\"2.0\">\n  <channel>\n    <title>DeFi Arb App - Foro de riesgos</title>\n{items}\n  </channel>\n</rss>";
    }

    public async Task<int> SyncRemoteAsync(string? url = null)
    {
        var target = url ?? AppServices.Settings.RiskBoardRemoteUrl;
        if (string.IsNullOrWhiteSpace(target)) return 0;
        try
        {
            var json = await _http.GetStringAsync(target);
            var remote = JsonSerializer.Deserialize<List<RiskPost>>(json) ?? new List<RiskPost>();
            var known = _store.Posts.Select(p => p.Id).ToHashSet();
            var added = 0;
            foreach (var r in remote)
                if (!known.Contains(r.Id)) { _store.Posts.Add(r); added++; }
            if (added > 0) Persist();
            return added;
        }
        catch { return 0; } // remoto caído: se reintenta en el próximo sync
    }

    private static Store Load()
    {
        try
        {
            if (File.Exists(BoardPath))
                return JsonSerializer.Deserialize<Store>(File.ReadAllText(BoardPath)) ?? new Store();
        }
        catch { }
        return new Store();
    }

    private void Persist()
    {
        try
        {
            var dir = Path.GetDirectoryName(BoardPath)!;
            Directory.CreateDirectory(dir);
            File.WriteAllText(BoardPath, JsonSerializer.Serialize(_store, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch { }
    }
}
