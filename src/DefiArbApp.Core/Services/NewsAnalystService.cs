using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using DefiArbApp.Core.Models;

namespace DefiArbApp.Core.Services;

/// <summary>
/// Analista de noticias estilo "experto maestro": baja feeds RSS/Atom de settings
/// (NewsFeeds), se queda con los headlines recientes (NewsMaxAgeMinutes) que mencionen
/// alguno de los tokens monitoreados (NewsTokens / MonitoredStables) y les asigna un
/// sentimiento en [-1,1] con un lexicón EN/ES simple. Honestidad: NO es IA ni predice
/// nada; es keyword matching + frescura. La app siempre muestra fuente, score y hora.
/// </summary>
public class NewsAnalystService : INewsAnalystService, IDisposable
{
    private static readonly (string word, double w)[] Bullish =
    {
        ("rally", 1), ("surge", 1), ("soar", 1), ("ATH", 1), ("all-time high", 1),
        ("breakout", 1), ("adoption", 0.8), ("approve", 0.9), ("approval", 0.9), ("ETF", 0.8),
        ("partnership", 0.6), ("upgrade", 0.7), ("buyback", 0.8), ("burn", 0.5),
        ("sube", 1), ("rally", 1), ("máximo histórico", 1), ("aprobación", 0.9), ("aprobado", 0.9),
        ("rotura", 0.8), ("adopción", 0.8), ("sube fuerte", 1),
    };
    private static readonly (string word, double w)[] Bearish =
    {
        ("hack", -1), ("exploit", -1), ("scam", -1), ("ban", -0.9), ("lawsuit", -0.8),
        ("crash", -1), ("dump", -1), ("plunge", -1), ("fraud", -1), ("liquidation", -0.7),
        ("cae", -1), ("hackeo", -1), ("estafa", -1), ("demanda", -0.8), ("prohibición", -0.9),
    };

    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(10) };

    public async Task<NewsReviewResult?> ReviewLatestAsync(CancellationToken ct = default)
    {
        var all = await FetchAllAsync(BaseFeeds(), Tokens(), ct);
        return all.Count == 0 ? null : all[0];
    }

    /// <summary>Digest (VIP): todos los feeds (base + VIP si el tier lo permite), top N por |sentiment|*confidence.</summary>
    public async Task<List<NewsReviewResult>> ReviewDigestAsync(int maxItems = 5, CancellationToken ct = default)
    {
        var feeds = BaseFeeds();
        var s = AppServices.Settings;
        // Noticias VIP: tiers != Free suman feeds extra configurados en NewsFeedsVip.
        if (AppServices.Membership.VipNewsEnabled && !string.IsNullOrWhiteSpace(s.NewsFeedsVip))
            feeds = feeds.Concat((s.NewsFeedsVip ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                         .Distinct().ToArray();
        var all = await FetchAllAsync(feeds, Tokens(), ct);
        return all.Take(Math.Max(1, maxItems)).ToList();
    }

    private string[] BaseFeeds() => (AppServices.Settings.NewsFeeds ?? "")
        .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    private string[] Tokens()
    {
        var s = AppServices.Settings;
        return (s.NewsTokens ?? s.MonitoredStables ?? "")
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }

    /// <summary>Descarga y parsea TODOS los feeds en paralelo (todos los cores) y ordena por relevancia.</summary>
    private async Task<List<NewsReviewResult>> FetchAllAsync(string[] feeds, string[] tokens, CancellationToken ct)
    {
        var s = AppServices.Settings;
        if (feeds.Length == 0 || tokens.Length == 0) return new List<NewsReviewResult>();

        // Descarga de feeds EN PARALELO usando todos los cores/hilos logicos (PerformanceService):
        // cada feed se baja y parsea en su propio task del pool; se junta el mejor resultado.
        var bag = new ConcurrentBag<NewsReviewResult>();
        await Parallel.ForEachAsync(feeds, AppServices.Performance.CreateParallelOptions(ct), async (feed, token) =>
        {
            token.ThrowIfCancellationRequested();
            string xml;
            try { xml = await _http.GetStringAsync(feed, token); }
            catch { return; } // feed caído: se saltea, se reintenta en el proximo tick

            XDocument doc;
            try { doc = XDocument.Parse(xml); }
            catch { return; }

            var items = doc.Descendants().Where(e => e.Name.LocalName == "item" || e.Name.LocalName == "entry");
            foreach (var item in items)
            {
                string title = item.Elements().FirstOrDefault(e => e.Name.LocalName == "title")?.Value ?? "";
                string link = item.Elements().FirstOrDefault(e => e.Name.LocalName == "link")?.Value
                              ?? item.Elements().FirstOrDefault(e => e.Name.LocalName == "link")?.Attribute("href")?.Value ?? "";
                string pub = item.Elements().FirstOrDefault(e => e.Name.LocalName == "pubDate" || e.Name.LocalName == "published" || e.Name.LocalName == "updated")?.Value ?? "";
                DateTime.TryParse(pub, out var pubUtc);

                var lower = title.ToLowerInvariant();
                var matched = tokens.FirstOrDefault(t => lower.Contains(t.ToLowerInvariant()));
                if (matched == null) continue;

                double score = 0, hits = 0;
                foreach (var (w, val) in Bullish) if (lower.Contains(w)) { score += val; hits++; }
                foreach (var (w, val) in Bearish) if (lower.Contains(w)) { score += val; hits++; }
                if (hits == 0) continue;

                double freshness = 1.0;
                if (pubUtc != default)
                {
                    var ageMin = (DateTime.UtcNow - pubUtc.ToUniversalTime()).TotalMinutes;
                    if (ageMin > s.NewsMaxAgeMinutes) continue;
                    freshness = Math.Max(0.2, 1.0 - ageMin / Math.Max(1, s.NewsMaxAgeMinutes));
                }
                double sentiment = Math.Clamp(score / Math.Max(1, hits), -1.0, 1.0);
                double confidence = Math.Clamp(hits / 3.0 * freshness, 0.0, 1.0);

                bag.Add(new NewsReviewResult
                {
                    Title = title, Url = link, Source = new Uri(feed).Host,
                    PublishedUtc = pubUtc == default ? DateTime.UtcNow : pubUtc.ToUniversalTime(),
                    Sentiment = sentiment, Confidence = confidence, MatchedToken = matched
                });
            }
        });

        return bag.OrderByDescending(r => Math.Abs(r.Sentiment) * r.Confidence).ToList();
    }

    public void Dispose() => _http.Dispose();
}
