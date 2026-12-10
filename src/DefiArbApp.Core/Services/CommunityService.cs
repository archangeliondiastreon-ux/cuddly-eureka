using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using DefiArbApp.Core.Models;

namespace DefiArbApp.Core.Services;

/// <summary>Ver <see cref="ICommunityService"/>.</summary>
public class CommunityService : ICommunityService
{
    private static string StorePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "DefiArbApp", "community.json");

    private sealed class Store
    {
        public HashSet<string> Subscribed { get; set; } = new();
        public string? NewsletterEmail { get; set; }
        public bool NewsletterConfirmed { get; set; }
    }

    private readonly List<CommunityChannel> _channels = DefaultChannels();
    private Store _store;

    public CommunityService()
    {
        _store = Load();
        foreach (var c in _channels)
            c.Subscribed = _store.Subscribed.Contains(c.Id);
    }

    public static List<CommunityChannel> DefaultChannels() => new()
    {
        new CommunityChannel { Id = "foro-app", Name = "Foro de la app (riesgos + comunidad)", Kind = "app",
            Url = "", Description = "Foro local de riesgos (RiskBoard) y avisos del proyecto, dentro de la app." },
        new CommunityChannel { Id = "discord", Name = "Discord", Kind = "discord",
            Url = "", Description = "Servidor de Discord del proyecto (configurar URL en settings)." },
        new CommunityChannel { Id = "telegram", Name = "Telegram", Kind = "telegram",
            Url = "", Description = "Canal de Telegram (configurar URL en settings)." },
        new CommunityChannel { Id = "x", Name = "X (Twitter)", Kind = "x",
            Url = "", Description = "Cuenta de X del proyecto (configurar URL en settings)." },
        new CommunityChannel { Id = "newsletter", Name = "Newsletter por email", Kind = "newsletter",
            Url = "", Description = "Avisos por email con código de verificación. El email solo queda en tu dispositivo." },
    };

    public IReadOnlyList<CommunityChannel> Channels => _channels;
    public int SubscriptionsCount => _channels.Count(c => c.Subscribed);
    public string? NewsletterEmail => _store.NewsletterConfirmed ? _store.NewsletterEmail : null;

    public bool IsSubscribed(string channelId) =>
        _channels.FirstOrDefault(c => c.Id == channelId)?.Subscribed == true;

    public void Subscribe(string channelId)
    {
        var c = _channels.FirstOrDefault(x => x.Id == channelId);
        if (c == null) return;
        c.Subscribed = true;
        _store.Subscribed.Add(channelId);
        Persist();
        // Si el canal apunta a una red externa, se abre con el navegador del sistema.
        var url = c.Id switch
        {
            "discord" => AppServices.Settings.DiscordUrl,
            "telegram" => AppServices.Settings.TelegramUrl,
            "x" => AppServices.Settings.XUrl,
            _ => c.Url
        };
        if (!string.IsNullOrWhiteSpace(url)) LinkService.Open(url);
    }

    public void Unsubscribe(string channelId)
    {
        var c = _channels.FirstOrDefault(x => x.Id == channelId);
        if (c == null) return;
        c.Subscribed = false;
        _store.Subscribed.Remove(channelId);
        Persist();
    }

    private string? _pendingCode;

    public Task<bool> SetNewsletterAsync(string email)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@')) return Task.FromResult(false);
        // Código de 9 dígitos generado localmente (igual que el de la cuenta, sin KYC).
        Span<byte> buf = stackalloc byte[4];
        System.Security.Cryptography.RandomNumberGenerator.Fill(buf);
        _pendingCode = (BitConverter.ToUInt32(buf) % 900000000 + 100000000).ToString();
        var ok = AppServices.EmailSender.SendVerificationCode(email, _pendingCode);
        _store.NewsletterEmail = email;
        _store.NewsletterConfirmed = false;
        Persist();
        return Task.FromResult(ok);
    }

    public bool ConfirmNewsletter(string code)
    {
        if (_pendingCode != null && code == _pendingCode)
        {
            _store.NewsletterConfirmed = true;
            Persist();
            return true;
        }
        return false;
    }

    private static Store Load()
    {
        try
        {
            if (File.Exists(StorePath))
                return JsonSerializer.Deserialize<Store>(File.ReadAllText(StorePath)) ?? new Store();
        }
        catch { }
        return new Store();
    }

    private void Persist()
    {
        try
        {
            var dir = Path.GetDirectoryName(StorePath)!;
            Directory.CreateDirectory(dir);
            File.WriteAllText(StorePath, JsonSerializer.Serialize(_store, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch { }
    }
}
