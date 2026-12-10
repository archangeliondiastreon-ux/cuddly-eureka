using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using DefiArbApp.Core.Models;

namespace DefiArbApp.Core.Services;

/// <summary>Ver <see cref="ITradingRequestQueue"/>.</summary>
public class TradingRequestQueue : ITradingRequestQueue
{
    public string RequestsDir { get; }

    public TradingRequestQueue()
    {
        RequestsDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            ".defiarbapp", "trader", "requests");
        Directory.CreateDirectory(RequestsDir);
    }

    public TradingRequest Enqueue(TradingRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Id))
            req.Id = DateTime.UtcNow.ToString("yyyyMMddHHmmss") + "-" + Guid.NewGuid().ToString("N")[..6];
        req.Status = "pending";
        req.CreatedAtUtc = DateTime.UtcNow;
        File.WriteAllText(Path.Combine(RequestsDir, req.Id + ".json"),
            JsonSerializer.Serialize(req, new JsonSerializerOptions { WriteIndented = true }));
        return req;
    }

    public IReadOnlyList<TradingRequest> List(bool includeFinished = true) =>
        Directory.GetFiles(RequestsDir, "*.json")
            .Select(f => JsonSerializer.Deserialize<TradingRequest>(File.ReadAllText(f))!)
            .Where(r => includeFinished || r.Status is "pending" or "running")
            .OrderBy(r => r.CreatedAtUtc)
            .ToList();

    public TradingRequest? Get(string id)
    {
        var p = Path.Combine(RequestsDir, id + ".json");
        if (!File.Exists(p)) return null;
        try { return JsonSerializer.Deserialize<TradingRequest>(File.ReadAllText(p)); }
        catch { return null; }
    }

    public void UpdateStatus(string id, string status, string? note = null)
    {
        var r = Get(id);
        if (r == null) return;
        r.Status = status;
        if (note != null) r.Note = note;
        File.WriteAllText(Path.Combine(RequestsDir, id + ".json"),
            JsonSerializer.Serialize(r, new JsonSerializerOptions { WriteIndented = true }));
    }

    public bool Cancel(string id)
    {
        var r = Get(id);
        if (r == null || r.Status is "done" or "cancelled" or "rejected") return false;
        UpdateStatus(id, "cancelled", "cancelada por el usuario");
        return true;
    }

    public TradingRequest? NextDue()
    {
        var now = DateTime.UtcNow;
        return List(includeFinished: false)
            .Where(r => r.Status == "pending" && r.ScheduledForUtc <= now)
            .OrderBy(r => r.ScheduledForUtc)
            .FirstOrDefault();
    }

    public string LogPath(string id) => Path.Combine(RequestsDir, id + ".log");

    public void AppendLog(string id, string line)
    {
        try { File.AppendAllText(LogPath(id), line + Environment.NewLine); }
        catch { }
    }
}
