using System;

namespace DefiArbApp.Core.Services;

/// <summary>
/// Abre URLs en el navegador del sistema. El head de cada plataforma
/// (Desktop/Android/iOS) registra AppServices.LinkOpener al iniciar.
/// </summary>
public static class LinkService
{
    public static bool Open(string? url)
    {
        if (string.IsNullOrWhiteSpace(url)) return false;
        var opener = AppServices.LinkOpener;
        return opener != null && opener(url);
    }
}
