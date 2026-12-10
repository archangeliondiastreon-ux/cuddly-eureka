namespace DefiArbApp.Core.Services;

/// <summary>Resultado del review de una noticia por el analista maestro.</summary>
public class NewsReviewResult
{
    public string Title { get; set; } = "";
    public string Source { get; set; } = "";
    public string Url { get; set; } = "";
    public DateTime PublishedUtc { get; set; }
    /// <summary>Sentimiento en [-1, 1]: &gt;0 alcista, &lt;0 bajista. Lexicon simple, NO es IA.</summary>
    public double Sentiment { get; set; }
    /// <summary>Score de confianza del match [0,1] (cuántas keywords matchearon y frescura).</summary>
    public double Confidence { get; set; }
    public string MatchedToken { get; set; } = "";
}

/// <summary>
/// "Sabiduría de un experto maestro en revisar noticias": lee feeds RSS/Atom configurados,
/// filtra headlines que mencionen los tokens monitoreados y puntúa sentimiento con un
/// lexicón simple EN/ES. Honestidad: es un filtro de keywords + frescura, NO un modelo de
/// lenguaje ni magia; siempre se muestra la fuente y el score para verificación humana.
/// </summary>
public interface INewsAnalystService
{
    /// <summary>Revisa las noticias recientes y devuelve el mejor match (o null si no hay).</summary>
    Task<NewsReviewResult?> ReviewLatestAsync(CancellationToken ct = default);
    /// <summary>Digest VIP: devuelve los mejores N resultados. Los tiers != Free suman
    /// los feeds extra de NewsFeedsVip (ver MembershipService.VipNewsEnabled).</summary>
    Task<List<NewsReviewResult>> ReviewDigestAsync(int maxItems = 5, CancellationToken ct = default);
}
