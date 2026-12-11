using Microsoft.Extensions.FileProviders;
using ShellFarming.Core.Ads;
using ShellFarming.Core.Ledger;
using ShellFarming.Core.Services;
using ShellFarming.Core.Trading;

// ============================================================
// Shell Farming API - back end del "piloto y copiloto".
// Sirve la landing (wwwroot = /landing) y expone la API REST.
// Reglas de oro: 100% ganancias al usuario; retiro privado SIN KYC;
// envios internos SIN COSTO; bots/IA solo tesoreria, testnet 97,
// autoExecute = false. Todo con try/catch: la API nunca se cae.
// ============================================================

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<ShellFarmingService>();
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p
    .AllowAnyOrigin()   // demo local; en produccion, restringir al dominio de la landing
    .AllowAnyHeader()
    .AllowAnyMethod()));

var app = builder.Build();
app.UseCors();

// Estatico: la landing enlazada desde /landing (wwwroot)
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/health", () =>
    Results.Ok(new { ok = true, name = "Shell Farming API", utc = DateTime.UtcNow }));

app.MapGet("/api/resumen/{userId}", (string userId, ShellFarmingService svc) =>
{
    try
    {
        return Results.Ok(new
        {
            resumen = svc.Dashboard.Resumen(userId, svc.Wallet, svc.Withdrawals, svc.Holdings),
            saldoUsd = svc.Wallet.BalanceOf(userId),
            tesoreriaUsd = svc.Treasury.BalanceOf("treasury"),
            holdings = svc.Holdings.Of(userId),
            ledgerOk = svc.Ledger.VerifyChain()
        });
    }
    catch (Exception ex) { return Results.Ok(new { error = ex.Message }); }
});

// Ads: solo si la red lo permite; 100% del ingreso al usuario.
app.MapPost("/api/ad/grant", (AdGrantRequest req, ShellFarmingService svc) =>
{
    try
    {
        var net = req.network.Equals("tiktok", StringComparison.OrdinalIgnoreCase)
            ? AdNetwork.TikTokAds : AdNetwork.MetaAds;
        var usd = svc.Ads.GrantIfAllowed(net, req.quality);
        if (usd > 0m)
        {
            svc.Wallet.Credit(req.userId, usd);
            svc.Ledger.Append(req.userId, "ad", usd,
                $"{net.Name} {req.quality} -> 100% usuario (banner auto-cierre {AdRevenueService.BannerAutoCloseSeconds}s/X, sin popups)");
        }
        return Results.Ok(new { ok = usd > 0m, usd, red = net.Name, saldoUsd = svc.Wallet.BalanceOf(req.userId), ledgerOk = svc.Ledger.VerifyChain() });
    }
    catch (Exception ex) { return Results.Ok(new { ok = false, error = ex.Message }); }
});

// Retiro PRIVADO sin KYC: min 5 USD, fee 2% (min 0.10 USD) a tesoreria, resto 100% usuario.
app.MapPost("/api/withdraw", (WithdrawRequest req, ShellFarmingService svc) =>
{
    try
    {
        var r = svc.WithdrawPrivately(req.userId, req.amountUsd, req.method, req.address);
        return Results.Ok(new
        {
            r.ok, r.fee, r.net, r.msg,
            saldoUsd = svc.Wallet.BalanceOf(req.userId),
            ledgerOk = svc.Ledger.VerifyChain()
        });
    }
    catch (Exception ex) { return Results.Ok(new { ok = false, error = ex.Message }); }
});

// Envio entre usuarios SIN COSTO (P2P interno, fee 0).
app.MapPost("/api/send", (SendRequest req, ShellFarmingService svc) =>
{
    try
    {
        var r = svc.SendFree(req.from, req.to, req.asset, req.amount);
        return Results.Ok(new { r.ok, r.msg, ledgerOk = svc.Ledger.VerifyChain() });
    }
    catch (Exception ex) { return Results.Ok(new { ok = false, error = ex.Message }); }
});

// Holdear crypto (BTC/ETH/USDT/SHELL) en self-custody, sin KYC.
app.MapPost("/api/hold", (HoldRequest req, ShellFarmingService svc) =>
{
    try
    {
        var r = svc.Hold(req.userId, req.asset, req.amount);
        return Results.Ok(new { r.ok, r.msg, holdings = svc.Holdings.Of(req.userId) });
    }
    catch (Exception ex) { return Results.Ok(new { ok = false, error = ex.Message }); }
});

// Declaracion gente seria v1.0: hay que escribir exactamente "SERIO".
app.MapPost("/api/firma", (FirmaRequest req, ShellFarmingService svc) =>
{
    try
    {
        var serio = svc.Agreements.DeclareSerio(req.userId, req.text);
        if (serio) svc.Agreements.Sign(req.userId, CommunityAgreementService.CurrentVersion);
        return Results.Ok(new { ok = serio, version = CommunityAgreementService.CurrentVersion });
    }
    catch (Exception ex) { return Results.Ok(new { ok = false, error = ex.Message }); }
});

// Chart: velas verde/rojo, soportes/resistencias, medidor de miedo y senal buy-the-dip.
// SOLO tesoreria, testnet 97, autoExecute = false.
app.MapGet("/api/chart", async (ShellFarmingService svc) =>
{
    try
    {
        var candles = svc.Chart.Series(24);
        var (support, resistance) = svc.Chart.Levels(candles);
        var fear = svc.Chart.FearGreed(candles);
        var signal = svc.Bots.BuyTheDipSignal(candles, svc.Chart);
        // Señal de la grulla con IA (Mistral si hay key, si no Ollama local, si no local)
        var aiSignal = await svc.Ai.SignalAsync("SHELL/USDT",
            $"fear={fear}/100 soporte={support} resistencia={resistance} velas={candles.Count}");
        return Results.Ok(new
        {
            velas = candles.Select(c => new { c.At, c.O, c.H, c.L, c.C, verde = c.C >= c.O }),
            support, resistance, fear, signal, aiSignal,
            autoExecute = TradingBotService.autoExecute,
            chainId = TradingBotService.BscTestnetChainId
        });
    }
    catch (Exception ex) { return Results.Ok(new { error = ex.Message }); }
});

// Ledger hash-chain SHA-256 verificable.
app.MapGet("/api/ledger", (ShellFarmingService svc) =>
{
    try
    {
        return Results.Ok(new
        {
            ok = svc.Ledger.VerifyChain(),
            count = svc.Ledger.Entries.Count,
            entries = svc.Ledger.Entries.Select(e => new
            {
                e.UserId, e.Type, e.AmountUsd, e.Note, e.PrevHash, e.Hash, e.At
            })
        });
    }
    catch (Exception ex) { return Results.Ok(new { ok = false, error = ex.Message }); }
});

// SPA fallback: cualquier ruta desconocida devuelve la landing.
app.MapFallbackToFile("index.html");

app.Run();

public record AdGrantRequest(string userId, string network, string quality);
public record WithdrawRequest(string userId, decimal amountUsd, string method, string address);
public record SendRequest(string from, string to, string asset, decimal amount);
public record HoldRequest(string userId, string asset, decimal amount);
public record FirmaRequest(string userId, string text);
