using ShellFarming.Core.Ads;
using ShellFarming.Core.AITrading;
using ShellFarming.Core.ListingHub;
using ShellFarming.Core.Motor;
using ShellFarming.Core.Services;

var svc = new ShellFarmingService();
const string user = "trader";
svc.Agreements.Sign(user, CommunityAgreementService.CurrentVersion);

Console.WriteLine("Shell Farming App - Trader CLI. Comandos: ad, adnet, velas, chart, arbbar, bot, skills, trade, firma, verificar, comprar, stake, retirar <usd> <metodo> <direccion>, holdear <asset> <monto>, enviar <usuario> <asset> <monto>, resumen, hub, history, salir");

while (true)
{
    Console.Write("> ");
    var line = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(line)) continue;
    var parts = line.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
    var cmd = parts[0].ToLowerInvariant();
    try
    {
        switch (cmd)
        {
            case "salir":
                return;
            case "ad":
            {
                var r = svc.Campaigns.Start(user, 1, AdNetwork.TikTokAds, "high", svc.Ads);
                Console.WriteLine(r.msg);
                break;
            }
            case "adnet":
                Console.WriteLine($"TikTok {AdNetwork.TikTokAds.Low}/{AdNetwork.TikTokAds.Medium}/{AdNetwork.TikTokAds.High} | Meta {AdNetwork.MetaAds.Low}/{AdNetwork.MetaAds.Medium}/{AdNetwork.MetaAds.High} (Low/Medium/High, solo si la red lo permite)");
                break;
            case "velas":
            case "indicadores":
            case "chart":
                foreach (var c in svc.Chart.Series(12))
                    Console.WriteLine($"{c.At:HH:mm} O={c.O} H={c.H} L={c.L} C={c.C}");
                break;
            case "arbbar":
                Console.WriteLine(string.Join(" | ", svc.ArbBar.Opportunities()));
                break;
            case "bot":
                Console.WriteLine(svc.Bots.Run(AgencyProfile.Pyme, 100m).msg);
                break;
            case "skills":
                Console.WriteLine(string.Join(", ", AISkillRegistry.Skills));
                break;
            case "trade":
                Console.WriteLine(svc.Ai.Signal("SHELL/USDT"));
                break;
            case "firma":
                Console.WriteLine(svc.Agreements.DeclareSerio(user, "SERIO")
                    ? "Declaracion gente seria v1.0 OK (SERIO)"
                    : "Falta escribir SERIO");
                break;
            case "verificar":
                Console.WriteLine("ledger verificable: " + svc.Ledger.VerifyChain());
                break;
            case "comprar":
                Console.WriteLine(svc.Token.CanBuyWithOwnEarnings(svc.Wallet.BalanceOf(user), 10m)
                    ? "compra SHELL solo con ganancias propias OK (ref 0.50 USD, supply fijo 1,000,000)"
                    : "sin ganancias suficientes");
                break;
            case "stake":
                Console.WriteLine(svc.Yield.Stake(user, 5m, svc.Wallet).msg);
                break;
            case "retirar":
            {
                // retiro privado sin KYC:  retirar 5 USDT-BEP20 0xTuDireccion...
                var usd = parts.Length > 1 && decimal.TryParse(parts[1], out var g) ? g : 0m;
                var metodo = parts.Length > 2 ? parts[2] : "USDT-BEP20";
                var dir = parts.Length > 3 ? parts[3] : "0x0";
                Console.WriteLine(svc.WithdrawPrivately(user, usd, metodo, dir).msg);
                break;
            }
            case "holdear":
            case "hold":
            {
                // holdear crypto self-custody sin KYC:  holdear USDT 25
                var asset = parts.Length > 1 ? parts[1] : "USDT";
                var amount = parts.Length > 2 && decimal.TryParse(parts[2], out var a) ? a : 0m;
                Console.WriteLine(svc.Hold(user, asset, amount).msg);
                break;
            }
            case "enviar":
            case "send":
            {
                // envio SIN COSTO entre usuarios:  enviar amigo USDT 10
                var to = parts.Length > 1 ? parts[1] : "amigo";
                var asset = parts.Length > 2 ? parts[2] : "USDT";
                var amount = parts.Length > 3 && decimal.TryParse(parts[3], out var a) ? a : 0m;
                Console.WriteLine(svc.SendFree(user, to, asset, amount).msg);
                break;
            }
            case "resumen":
                Console.WriteLine(svc.Dashboard.Resumen(user, svc.Wallet, svc.Withdrawals, svc.Holdings));
                break;
            case "hub":
                Console.WriteLine(string.Join(", ", ListingHubService.Entries));
                break;
            case "history":
                foreach (var e in svc.Ledger.Entries)
                    Console.WriteLine($"{e.At:HH:mm:ss} {e.Type} {e.AmountUsd} USD {e.Note}");
                break;
            default:
                Console.WriteLine("comando desconocido");
                break;
        }
    }
    catch (Exception ex) { Console.WriteLine("error: " + ex.Message); }
}
