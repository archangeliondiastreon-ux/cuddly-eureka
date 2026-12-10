using DefiArbApp.Core.Models;

namespace DefiArbApp.Core.Services;

/// <summary>
/// Suscripción a la red social de la comunidad: canales del proyecto (foro in-app,
/// Discord, Telegram, X, RSS) y newsletter por email. Local-first: se persiste en
/// community.json; si el canal tiene URL se abre con el navegador del sistema.
/// Privacidad: el email de la newsletter solo se guarda si el usuario lo confirma
/// (verificación con código por EmailSender); nunca se comparte con terceros.
/// </summary>
public interface ICommunityService
{
    IReadOnlyList<CommunityChannel> Channels { get; }
    int SubscriptionsCount { get; }
    bool IsSubscribed(string channelId);
    /// <summary>Suscribe al canal (abre su URL si tiene) y lo marca activo.</summary>
    void Subscribe(string channelId);
    void Unsubscribe(string channelId);
    string? NewsletterEmail { get; }
    /// <summary>Newsletter: guarda el email localmente y manda el código de verificación.</summary>
    Task<bool> SetNewsletterAsync(string email);
    /// <summary>Confirma el código recibido por email.</summary>
    bool ConfirmNewsletter(string code);
}
