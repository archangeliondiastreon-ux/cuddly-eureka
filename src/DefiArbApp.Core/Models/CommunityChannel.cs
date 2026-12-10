namespace DefiArbApp.Core.Models;

/// <summary>
/// Canal de la comunidad: la red social del proyecto (foro in-app, Discord, Telegram, X)
/// y la newsletter por email. La suscripción es local-first: queda registrada en
/// community.json y, si el canal tiene URL, se abre en el navegador/app externa.
/// </summary>
public class CommunityChannel
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    /// <summary>app | discord | telegram | x | rss | newsletter</summary>
    public string Kind { get; set; } = "";
    public string Url { get; set; } = "";
    public string Description { get; set; } = "";
    public bool Subscribed { get; set; }
}
