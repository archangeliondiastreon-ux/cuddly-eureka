using System.Diagnostics;
using System.Text.Json;
using DefiArbApp.Core.Models;
using DefiArbApp.Core.Services;

namespace DefiArbApp.Trader;

/// <summary>
/// Manifest de una estrategia instalada en el store local (estilo ~/.ollama/models).
/// </summary>
public record StrategyManifest(
    string Name,
    string Kind,
    string Version,
    string Description,
    DateTime PulledAtUtc,
    Dictionary<string, object> Parameters);

/// <summary>
/// Entrada de estado de una estrategia corriendo (para `trader ps` entre procesos).
/// </summary>
public record RunningEntry(string Name, bool Live, int Pid, DateTime SinceUtc);

/// <summary>
/// CLI del trader local estilo Ollama:
///   trader list                              lista estrategias (instaladas y disponibles)
///   trader pull &lt;estrategia&gt;              registra la estrategia en el store local
///   trader run &lt;estrategia&gt; [--paper|--live]  corre la estrategia y streamea senales hasta Ctrl+C
///   trader ps                                estrategias corriendo ahora
///   trader stop &lt;estrategia|all&gt;            frena la corrida (flag de stop)
///   trader rm &lt;estrategia&gt;                desinstala la estrategia del store local
///   trader show &lt;estrategia&gt;              muestra el manifest
/// Store local: ~/.defiarbapp/trader/models/*.json   (estilo ~/.ollama/models)
/// Estado:      ~/.defiarbapp/trader/running.json + stop.flag
/// Seguridad: por defecto TODO es PAPER (solo senales). El modo --live solo se permite
/// para arbitraje, con AutoExecute=true y ContractAddress configurado; la ejecucion
/// live va siempre via contrato propio (FlashArbitrage/SmartMaster), nunca con claves
/// en el proceso del trader.
/// </summary>
public static class TraderCli
{
    private static string TraderDir => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".defiarbapp", "trader");
    private static string StoreDir => Path.Combine(TraderDir, "models");
    private static string RunningFile => Path.Combine(TraderDir, "running.json");
    private static string StopFile => Path.Combine(TraderDir, "stop.flag");

    private static readonly Dictionary<string, StrategyKind> Catalog = new(StringComparer.OrdinalIgnoreCase)
    {
        ["arbitrage"] = StrategyKind.Arbitrage,
        ["grid"] = StrategyKind.Grid,
        ["dca"] = StrategyKind.Dca,
        ["momentum"] = StrategyKind.Momentum,
        ["newsreview"] = StrategyKind.NewsReview,
    };

    private static readonly Dictionary<StrategyKind, string> Descriptions = new()
    {
        [StrategyKind.Arbitrage] = "Spread entre los dos pools V2 configurados; en live ejecuta via contrato propio (flash loan).",
        [StrategyKind.Grid] = "Compra cerca del minimo reciente y vende cerca del maximo reciente.",
        [StrategyKind.Dca] = "Compra periodica (cada 24h) del token A con monto fijo.",
        [StrategyKind.Momentum] = "Cruce de medias moviles (SMA 5 vs SMA 20) del precio medio.",
        [StrategyKind.NewsReview] = "Experto maestro en noticias: sentiment de RSS de los tokens monitoreados (lexicon simple, no IA). Solo paper; cada senal imprime su hash para anclar on-chain.",
    };

    public static async Task<int> RunAsync(string[] args)
    {
        if (args.Length == 0) { PrintHelp(); return 0; }
        EnsurePreconfigured(); // preconfig: instala en el store local las estrategias integradas que falten

        // Rendimiento: todos los nucleos/hilos + JIT/GC afinados apenas arranca el CLI.
        AppServices.Initialize();
        AppServices.Performance.ApplyRuntimeTuning();

        var cmd = args[0].ToLowerInvariant();
        return cmd switch
        {
            "list" or "ls" => CmdList(),
            "pull" => args.Length > 1 ? CmdPull(args[1]) : Usage("pull <estrategia>"),
            "run" => args.Length > 1 ? await CmdRunAsync(args[1], args.Skip(2).Any(a => a == "--live")) : Usage("run <estrategia> [--paper|--live]"),
            "ps" => CmdPs(),
            "stop" => args.Length > 1 ? CmdStop(args[1]) : Usage("stop <estrategia|all>"),
            "rm" => args.Length > 1 ? CmdRm(args[1]) : Usage("rm <estrategia>"),
            "show" => args.Length > 1 ? CmdShow(args[1]) : Usage("show <estrategia>"),
            "perf" => CmdPerf(args.Skip(1).ToArray()),
            "partners" => CmdPartners(args.Skip(1).ToArray()),
            "vip" => CmdVip(),
            "privacy" => CmdPrivacy(args.Skip(1).ToArray()),
            "news" => await CmdNews(args.Skip(1).ToArray()),
            "risk" => await CmdRisk(args.Skip(1).ToArray()),
            "community" => await CmdCommunity(args.Skip(1).ToArray()),
            "ads" => CmdAds(args.Skip(1).ToArray()),
            "request" => CmdRequest(args.Skip(1).ToArray()),
            "requests" => CmdRequests(args.Skip(1).ToArray()),
            "cancel" => args.Length > 1 ? CmdCancel(args[1]) : Usage("cancel <id>"),
            "serve" => await CmdServeAsync(args.Skip(1).ToArray()),
            "roles" => CmdRoles(args.Skip(1).ToArray()),
            "sponsors" => CmdSponsors(args.Skip(1).ToArray()),
            "dexs" => CmdDexs(args.Skip(1).ToArray()),
            "networks" => CmdNetworks(args.Skip(1).ToArray()),
            "help" or "--help" or "-h" => PrintHelp(),
            _ => Unknown(cmd),
        };
    }

    private static int Usage(string u) { Console.Error.WriteLine($"uso: trader {u}"); return 2; }
    private static int Unknown(string cmd) { Console.Error.WriteLine($"comando desconocido: {cmd}"); PrintHelp(); return 2; }

    private static void PrintHelp()
    {
        Console.WriteLine("""
        trader - motor de trading 100% local (estilo Ollama)

          list                          lista estrategias instaladas y disponibles
          pull <estrategia>             instala la estrategia en el store local
          run <estrategia> [--paper|--live]   corre y streamea senales (Ctrl+C para frenar)
          ps                            estrategias corriendo ahora
          stop <estrategia|all>         frena la corrida
          rm <estrategia>               desinstala del store local
          show <estrategia>             manifest de la estrategia
          perf [set <auto|cpu|apu> [n]]  CPU/nucleos/hilos, DOP, GC, JIT y perfil de hardware (CPU pura vs APU; n = hilos reservados a la iGPU)
          partners [mylink <partner>]   lista partners; mylink imprime tu link de referido
          vip                           planes VIP, tier actual y modo cero riesgo
          privacy [status|export|delete]  privacidad local-first: estado, exportar o borrar datos locales
          news [--vip] [n]              digest de noticias (lexicon simple, no IA); --vip usa feeds extra del tier
          risk list [cat]               foro de riesgos: lista publicaciones (Scam, ContractRisk, ExchangeRisk, Legal, MarketRisk, Other)
          risk add <cat> <titulo> <cuerpo> [evidenciaUrl]   publica un riesgo (Scam exige evidencia)
          risk vote <id> <up|down>      vota una publicación (un voto por instalación)
          risk report <id> <motivo>     reporta una publicación (9 reportes = oculta local)
          risk export                   exporta el foro como JSON
          risk sync                     sync opt-in desde RiskBoardRemoteUrl
          community list                canales de la comunidad y suscripciones
          community sub <canal>         suscribe (abre la red social externa si tiene URL)
          community unsub <canal>       desuscribe
          ads status                    política de ads: cooldown, banner, no invasiva
          request <estrategia> [--paper|--live] [--in <min>] [--max-minutes N] [--param k=v]...
                                        encola una solicitud de trading algoritmico (cola en ~/.defiarbapp/trader/requests)
          requests [--pending]          lista solicitudes (estado, horario)
          cancel <id>                   cancela una solicitud pendiente o en curso
          serve [--poll <ms>]           proceso MASTER: consume la cola y ejecuta las solicitudes con el motor
          roles [set <rol> <direccion>]  roles de la red (advertiser/lender/seller/executor/administrator) + redes que faltan on-chain
          sponsors                      proyectos patrocinados, fees y cashback de anunciantes
          sponsors pay <id> <usd>       registra el pago del fee de un patrocinado (acredita cashback al anunciante)
          dexs [chainId]                catalogo de exchangers DeFi (DEX) por red; sin chainId usa la red configurada
          networks                      redes EVM de la red SmartMaster (hub ChainRegistry + contratos desplegados por chain)

        estrategias: arbitrage, grid, dca, momentum, newsreview
        por defecto todo corre en PAPER (ZeroRiskMode ON); --live solo arbitraje + AutoExecute + contrato desplegado.
        store: ~/.defiarbapp/trader/models
        """);
    }

    private static void EnsureStore() => Directory.CreateDirectory(StoreDir);

    /// <summary>Preconfiguración: en el primer arranque instala en el store local todas las
    /// estrategias integradas que todavía no estén (equivalente a `pull` automático).</summary>
    private static void EnsurePreconfigured()
    {
        EnsureStore();
        foreach (var kv in Catalog)
            if (!File.Exists(ManifestPath(kv.Key)))
                PullOne(kv.Key, kv.Value);
    }

    private static void PullOne(string name, StrategyKind kind)
    {
        var manifest = new StrategyManifest(
            name.ToLowerInvariant(), kind.ToString().ToLowerInvariant(), "1.0.0",
            Descriptions[kind], DateTime.UtcNow,
            new Dictionary<string, object> { ["pollIntervalMs"] = 2000, ["paperOnly"] = true });
        File.WriteAllText(ManifestPath(name), JsonSerializer.Serialize(manifest, new JsonSerializerOptions { WriteIndented = true }));
    }

    private static string ManifestPath(string name) => Path.Combine(StoreDir, name.ToLowerInvariant() + ".json");

    private static int CmdList()
    {
        EnsureStore();
        Console.WriteLine($"{'NOMBRE',-14}{'ESTADO',-14}{'KIND',-12}DESCRIPCION");
        foreach (var kv in Catalog)
        {
            var installed = File.Exists(ManifestPath(kv.Key));
            Console.WriteLine($"{kv.Key,-14}{(installed ? "instalada" : "disponible"),-14}{kv.Value.ToString().ToLowerInvariant(),-12}{Descriptions[kv.Value]}");
        }
        return 0;
    }

    private static int CmdPull(string name)
    {
        if (!Catalog.TryGetValue(name, out var kind))
        {
            Console.Error.WriteLine($"estrategia desconocida: {name}. Disponibles: {string.Join(", ", Catalog.Keys)}");
            return 1;
        }
        EnsureStore();
        PullOne(name, kind);
        Console.WriteLine($"pulled {name}: {kind} v1.0.0 (store local)");
        return 0;
    }

    private static int CmdShow(string name)
    {
        EnsureStore();
        var path = ManifestPath(name);
        if (!File.Exists(path)) { Console.Error.WriteLine($"no instalada: {name} (probá `trader pull {name}`)"); return 1; }
        Console.WriteLine(JsonSerializer.Serialize(JsonSerializer.Deserialize<StrategyManifest>(File.ReadAllText(path)),
            new JsonSerializerOptions { WriteIndented = true }));
        return 0;
    }

    private static int CmdRm(string name)
    {
        EnsureStore();
        var path = ManifestPath(name);
        if (!File.Exists(path)) { Console.Error.WriteLine($"no instalada: {name}"); return 1; }
        File.Delete(path);
        Console.WriteLine($"removed {name}");
        return 0;
    }

    private static async Task<int> CmdRunAsync(string name, bool live)
    {
        if (!Catalog.TryGetValue(name, out var kind))
        {
            Console.Error.WriteLine($"estrategia desconocida: {name}. Disponibles: {string.Join(", ", Catalog.Keys)}");
            return 1;
        }

        // AppServices ya se inicializo en RunAsync (con tuning de rendimiento multi-core).
        var s = AppServices.Settings;

        if (live)
        {
            if (kind != StrategyKind.Arbitrage)
            {
                Console.Error.WriteLine("live solo se permite para 'arbitrage' (via contrato propio con flash loan)");
                return 1;
            }
            if (AppServices.Membership.ZeroRiskMode)
            {
                Console.Error.WriteLine("ZeroRiskMode=ON en settings.json: live bloqueado (modo cero riesgo), corre en PAPER");
                return 1;
            }
            if (!s.AutoExecute)
            {
                Console.Error.WriteLine("AutoExecute=false en settings.json: live bloqueado, corre en PAPER");
                return 1;
            }
            if (string.IsNullOrWhiteSpace(s.ContractAddress))
            {
                Console.Error.WriteLine("ContractAddress vacio: sin contrato desplegado no hay live");
                return 1;
            }
            if (s.AcceptedTermsVersion < 1)
            {
                Console.Error.WriteLine("Términos y riesgos no aceptados (AcceptedTermsVersion=0): live bloqueado");
                return 1;
            }
            Console.WriteLine("ADVERTENCIA: modo LIVE. Solo arbitraje via contrato; las claves jamas estan en este proceso (vault cifrado). Ctrl+C para frenar.");
        }

        var engine = AppServices.Engine;
        foreach (var st in engine.Strategies)
            st.Enabled = st.Kind == kind;

        engine.OnSignal += sig =>
        {
            // hash keccak256 de la senal: la app (owner del contrato) puede anclarlo on-chain
            // via SmartMaster.publishSignalAttestation(hash, meta) para track record verificable
            var meta = $"{sig.Strategy}|{sig.Action}|{sig.Score:0.00}|{sig.AtUtc:yyyy-MM-ddTHH:mm:ssZ}";
            var hash = Nethereum.Utils.Sha3Keccak.Current.CalculateHash(meta + "|" + sig.Description);
            Console.WriteLine(
                $"[{sig.AtUtc:yyyy-MM-dd HH:mm:ss}Z] {(sig.Paper ? "PAPER" : "LIVE ")} {sig.Strategy,-10} {sig.Action,-5} score={sig.Score:0.00} {sig.Description}" +
                (sig.TxHash is null ? "" : $" tx={sig.TxHash}") +
                $" hash=0x{hash}");
        };

        Directory.CreateDirectory(TraderDir);
        if (File.Exists(StopFile)) File.Delete(StopFile);
        WriteRunning(name, live);

        Console.WriteLine($">>> corriendo '{name}' en modo {(live ? "LIVE" : "PAPER")} (Ctrl+C o `trader stop all` para detener)");
        engine.Start(paperOnly: !live);

        var tcs = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        Console.CancelKeyPress += (_, e) => { e.Cancel = true; tcs.TrySetResult(); };
        using var poll = new Timer(_ => { if (File.Exists(StopFile)) tcs.TrySetResult(); }, null, 500, 500);
        await tcs.Task;

        engine.Stop();
        ClearRunning(name);
        if (File.Exists(StopFile)) File.Delete(StopFile);
        Console.WriteLine($"detenido '{name}'.");
        return 0;
    }

    private static int CmdPerf(string[] args)
    {
        var s = AppServices.Settings;
        if (args.Length >= 1 && args[0].Equals("set", StringComparison.OrdinalIgnoreCase))
        {
            // trader perf set <auto|cpu|apu> [reservedN]
            if (args.Length >= 2)
            {
                var p = args[1].ToLowerInvariant();
                if (p is "auto" or "cpu" or "apu")
                {
                    s.HardwareProfile = p switch { "cpu" => "CpuOnly", "apu" => "Apu", _ => "Auto" };
                    if (args.Length >= 3 && int.TryParse(args[2], out var reserved) && reserved is >= 0 and <= 64)
                        s.ApuReservedThreads = reserved;
                    AppServices.SaveSettings();
                    Console.WriteLine($"perfil de hardware guardado: {s.HardwareProfile} (ApuReservedThreads={s.ApuReservedThreads})");
                    Console.WriteLine("(override por env: DEFARB_HW_PROFILE=apu|cpu)");
                }
                else Console.Error.WriteLine("uso: trader perf set <auto|cpu|apu> [reservedN]");
            }
            else Console.Error.WriteLine("uso: trader perf set <auto|cpu|apu> [reservedN]");
            return 0;
        }
        Console.WriteLine(AppServices.Performance.Describe());
        Console.WriteLine($"Roles del silicio: {HardwareProfileResolver.RoleMap()}");
        Console.WriteLine($"JIT: tiered compilation ON, TieredPGO ON, ReadyToRun (publish) ON en el csproj del CLI.");
        Console.WriteLine($"DOP para Parallel.ForEachAsync: {AppServices.Performance.EffectiveDegreeOfParallelism} hilo(s) de trabajo.");
        return 0;
    }

    private static int CmdPartners(string[] args)
    {
        var partners = AppServices.Partners;
        if (args.Length >= 2 && args[0].Equals("mylink", StringComparison.OrdinalIgnoreCase))
        {
            var link = partners.ReferralLink(args[1]);
            Console.WriteLine(string.IsNullOrWhiteSpace(link)
                ? $"el partner '{args[1]}' no tiene ReferralUrl configurado"
                : link);
            return 0;
        }
        Console.WriteLine($"mi codigo de referido: {partners.MyReferralCode}");
        Console.WriteLine($"{'PARTNER',-22}{'TIPO',-10}{'COMISION',-10}NOTAS");
        foreach (var p in partners.Partners)
            Console.WriteLine($"{p.Name,-22}{p.Kind,-10}{p.CommissionBps + " bps",-10}{p.Notes}");
        Console.WriteLine($"comisiones pendientes (ledger local, {partners.ReferralLedger.Count} entradas): {partners.PendingCommissions} REYNA (paper, settlement on-chain coming soon)");
        Console.WriteLine("uso: trader partners mylink <partner>");
        return 0;
    }

    private static int CmdVip()
    {
        var m = AppServices.Membership;
        Console.WriteLine(m.DescribePerks());
        Console.WriteLine();
        Console.WriteLine($"{'TIER',-10}{'PRECIO USD/mes',-16}BENEFICIOS");
        foreach (var p in m.Plans)
            Console.WriteLine($"{p.Tier,-10}{p.MonthlyPriceUsd,-16}{string.Join("; ", p.Benefits)}");
        Console.WriteLine();
        Console.WriteLine("Ningun plan promete ganancias: los beneficios son del servicio (sin ads, mas pares, alertas, cashback).");
        return 0;
    }

    private static int CmdPrivacy(string[] args)
    {
        var p = AppServices.Privacy;
        var sub = args.Length > 0 ? args[0].ToLowerInvariant() : "status";
        switch (sub)
        {
            case "export":
                Console.WriteLine(p.ExportLocalData());
                return 0;
            case "delete":
                p.DeleteLocalData();
                Console.WriteLine("datos locales borrados (la boveda cifrada de claves NO se toca).");
                return 0;
            case "status":
            default:
                Console.WriteLine(p.Describe());
                return 0;
        }
    }

    private static async Task<int> CmdNews(string[] args)
    {
        var vip = args.Any(a => a == "--vip");
        var n = args.FirstOrDefault(a => int.TryParse(a, out _));
        var max = int.TryParse(n, out var v) ? v : AppServices.Membership.MaxNewsItems;
        if (vip && !AppServices.Membership.VipNewsEnabled)
            Console.WriteLine("nota: tier Free no incluye feeds VIP extra (NewsFeedsVip); muestro feeds base.");
        var items = await AppServices.News.ReviewDigestAsync(max);
        if (items.Count == 0) { Console.WriteLine("sin noticias recientes que mencionen los tokens monitoreados"); return 0; }
        foreach (var r in items)
            Console.WriteLine($"[{r.PublishedUtc:yyyy-MM-dd HH:mm}Z] {r.Source,-20} {r.MatchedToken,-6} sent={r.Sentiment:+0.00} conf={r.Confidence:0.00}  {r.Title}\n    {r.Url}");
        Console.WriteLine("Honestidad: sentiment por lexicón EN/ES simple, NO es IA ni predice nada; verificá la fuente.");
        return 0;
    }

    private static async Task<int> CmdRisk(string[] args)
    {
        var board = AppServices.RiskBoard;
        var sub = args.Length > 0 ? args[0].ToLowerInvariant() : "list";
        switch (sub)
        {
            case "list":
            {
                DefiArbApp.Core.Models.RiskCategory? cat = null;
                if (args.Length > 1 && Enum.TryParse<DefiArbApp.Core.Models.RiskCategory>(args[1], true, out var c)) cat = c;
                var posts = board.List(cat, "top");
                if (posts.Count == 0) { Console.WriteLine("foro vacío: sé el primero en publicar un riesgo (`trader risk add ...`)"); return 0; }
                foreach (var p in posts)
                    Console.WriteLine($"{p.Id} [{p.Category}] score={p.Score} {p.Title}\n    {p.Body[..Math.Min(140, p.Body.Length)]}{(p.Body.Length > 140 ? "…" : "")}" +
                        (string.IsNullOrWhiteSpace(p.EvidenceUrl) ? "" : $"\n    evidencia: {p.EvidenceUrl}"));
                return 0;
            }
            case "add":
            {
                if (args.Length < 4) { Console.Error.WriteLine("uso: trader risk add <Scam|ContractRisk|ExchangeRisk|Legal|MarketRisk|Other> <titulo> <cuerpo> [evidenciaUrl]"); return 2; }
                if (!Enum.TryParse<DefiArbApp.Core.Models.RiskCategory>(args[1], true, out var cat))
                { Console.Error.WriteLine($"categoría inválida: {args[1]}"); return 2; }
                try
                {
                    var p = board.AddPost(args[2], string.Join(" ", args.Skip(3).Take(args.Length - 4)), cat, args.Length > 4 ? args[^1] : "");
                    Console.WriteLine($"publicado {p.Id} en [{cat}] (autor seudónimo {p.AuthorHash})");
                    return 0;
                }
                catch (ArgumentException ex) { Console.Error.WriteLine(ex.Message); return 2; }
            }
            case "vote":
            {
                if (args.Length < 3) return Usage("risk vote <id> <up|down>");
                var delta = args[2].ToLowerInvariant() == "up" ? 1 : -1;
                Console.WriteLine(board.Vote(args[1], delta) ? "voto registrado" : "ya votaste esa publicación o no existe");
                return 0;
            }
            case "report":
            {
                if (args.Length < 3) return Usage("risk report <id> <motivo>");
                board.Report(args[1], string.Join(" ", args.Skip(2)));
                Console.WriteLine($"reporte registrado sobre {args[1]} (9 reportes ocultan la publicación localmente; fraude grave = denuncia penal)");
                return 0;
            }
            case "export":
                Console.WriteLine(board.ExportJson());
                return 0;
            case "sync":
            {
                var added = await board.SyncRemoteAsync(null);
                Console.WriteLine(added > 0 ? $"sync OK: {added} publicaciones nuevas desde {AppServices.Settings.RiskBoardRemoteUrl}" : "sync sin novedades (o URL remota vacía/caída)");
                return 0;
            }
            default:
                Console.Error.WriteLine($"subcomando desconocido: {sub}");
                return 2;
        }
    }

    private static Task<int> CmdCommunity(string[] args)
    {
        var community = AppServices.Community;
        var sub = args.Length > 0 ? args[0].ToLowerInvariant() : "list";
        switch (sub)
        {
            case "list":
                Console.WriteLine($"suscripciones activas: {community.SubscriptionsCount}");
                foreach (var c in community.Channels)
                    Console.WriteLine($"  {(c.Subscribed ? "[x]" : "[ ]")} {c.Id,-12} {c.Name,-38} {c.Description}");
                Console.WriteLine($"newsletter: {(community.NewsletterEmail ?? "no suscripto")}");
                return Task.FromResult(0);
            case "sub" when args.Length > 1:
                community.Subscribe(args[1]);
                Console.WriteLine($"suscripto a {args[1]}");
                return Task.FromResult(0);
            case "unsub" when args.Length > 1:
                community.Unsubscribe(args[1]);
                Console.WriteLine($"desuscripto de {args[1]}");
                return Task.FromResult(0);
            default:
                Console.Error.WriteLine("uso: trader community [list|sub <canal>|unsub <canal>]");
                return Task.FromResult(2);
        }
    }

    private static int CmdAds(string[] args)
    {
        Console.WriteLine(AppServices.Ads.Describe());
        return 0;
    }

    private static ITradingRequestQueue NewQueue() => new TradingRequestQueue();

    /// <summary>trader request arbitrage --paper --in 10 --max-minutes 60 --param pollIntervalMs=1000</summary>
    private static int CmdRequest(string[] args)
    {
        if (args.Length == 0) return Usage("request <estrategia> [--paper|--live] [--in <min>] [--max-minutes N] [--param k=v]...");
        var name = args[0].ToLowerInvariant();
        if (!Catalog.ContainsKey(name))
        {
            Console.Error.WriteLine($"estrategia desconocida: {name}. Disponibles: {string.Join(", ", Catalog.Keys)}");
            return 1;
        }
        var live = args.Any(a => a == "--live");
        var paper = args.Any(a => a == "--paper") || !live; // default PAPER (cero riesgo)
        var req = new TradingRequest
        {
            Strategy = name,
            PaperOnly = paper,
            MaxMinutes = 0
        };
        for (var i = 1; i < args.Length; i++)
        {
            var a = args[i];
            if (a == "--in" && i + 1 < args.Length && int.TryParse(args[i + 1], out var mins))
            { req.ScheduledForUtc = DateTime.UtcNow.AddMinutes(mins); i++; }
            else if (a == "--max-minutes" && i + 1 < args.Length && int.TryParse(args[i + 1], out var mm))
            { req.MaxMinutes = mm; i++; }
            else if (a == "--param" && i + 1 < args.Length)
            {
                var kv = args[i + 1].Split('=', 2);
                if (kv.Length == 2) req.Params[kv[0]] = kv[1];
                i++;
            }
        }
        if (live && !AppServices.Membership.CanRunLive)
            Console.WriteLine("AVISO: pediste --live pero CanRunLive=false (ZeroRiskMode/AutoExecute/contrato/términos): la solicitud quedará PAPER o será rechazada por el dispatcher.");
        var saved = NewQueue().Enqueue(req);
        Console.WriteLine($"solicitud encolada: id={saved.Id} estrategia={saved.Strategy} modo={(saved.PaperOnly ? "PAPER" : "LIVE")} horario(UTC)={saved.ScheduledForUtc:u} maxMinutes={saved.MaxMinutes}");
        Console.WriteLine($"cola: {NewQueue().RequestsDir}  log: {NewQueue().LogPath(saved.Id)}");
        Console.WriteLine("para ejecutarla: `trader serve` (proceso master) y ver estado con `trader requests`");
        return 0;
    }

    private static int CmdRequests(string[] args)
    {
        var pendingOnly = args.Any(a => a == "--pending");
        var list = NewQueue().List(includeFinished: !pendingOnly);
        if (list.Count == 0) { Console.WriteLine("cola vacía"); return 0; }
        Console.WriteLine($"{'ID',-24}{'ESTRATEGIA',-12}{'MODO',-7}{'ESTADO',-10}{'HORARIO UTC',-22}NOTA");
        foreach (var r in list)
            Console.WriteLine($"{r.Id,-24}{r.Strategy,-12}{(r.PaperOnly ? "PAPER" : "LIVE"),-7}{r.Status,-10}{r.ScheduledForUtc:yyyy-MM-dd HH:mm:ss,-22}{r.Note ?? ""}");
        return 0;
    }

    private static int CmdCancel(string id)
    {
        Console.WriteLine(NewQueue().Cancel(id) ? $"solicitud {id} cancelada" : $"no se pudo cancelar {id} (no existe o ya terminó)");
        return 0;
    }

    /// <summary>trader serve: proceso master que consume la cola de solicitudes y las ejecuta.</summary>
    private static async Task<int> CmdServeAsync(string[] args)
    {
        var pollMs = 2000;
        var pi = Array.IndexOf(args, "--poll");
        if (pi >= 0 && pi + 1 < args.Length && int.TryParse(args[pi + 1], out var p)) pollMs = Math.Max(250, p);

        AppServices.Initialize();
        AppServices.Performance.ApplyRuntimeTuning();
        var queue = NewQueue();
        var dispatcher = new RequestDispatcher(queue, AppServices.Engine);
        Console.WriteLine($"MASTER trader serve: cola en {queue.RequestsDir} (poll {pollMs} ms). Ctrl+C para frenar.");
        Console.WriteLine("en cola ahora: " + string.Join(", ", queue.List(includeFinished: false).Select(r => r.Id + ":" + r.Status)));

        dispatcher.Start(pollMs);
        var tcs = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        Console.CancelKeyPress += (_, e) => { e.Cancel = true; tcs.TrySetResult(); };
        using var poll = new Timer(_ => { if (File.Exists(StopFile)) tcs.TrySetResult(); }, null, 500, 500);
        await tcs.Task;

        dispatcher.Stop();
        if (File.Exists(StopFile)) File.Delete(StopFile);
        Console.WriteLine("serve detenido. Solicitudes ejecutadas quedan en la cola con su log.");
        return 0;
    }

    /// <summary>trader roles: registro de roles de la red + redes que faltan on-chain.</summary>
    private static int CmdRoles(string[] args)
    {
        if (args.Length >= 3 && args[0].Equals("set", StringComparison.OrdinalIgnoreCase)
            && Enum.TryParse<NetworkRoleKind>(args[1], true, out var kind))
        {
            AppServices.Roles.SetAddress(kind, args[2]);
            Console.WriteLine($"rol {kind} actualizado: {args[2]}");
            return 0;
        }
        Console.WriteLine("ROLES DE LA RED (SmartMaster, access control on-chain):");
        foreach (var r in AppServices.Roles.Roles)
            Console.WriteLine($"  {r.Kind,-14} {r.Name,-32} addr={(string.IsNullOrWhiteSpace(r.Address) ? "(configurar)" : r.Address)}");
        Console.WriteLine();
        Console.WriteLine("Redes que faltan agregar on-chain (roadmap):");
        foreach (var m in AppServices.Roles.MissingNetworks)
            Console.WriteLine($"  - {m}");
        Console.WriteLine();
        Console.WriteLine($"Modo sostenibilidad: {(AppServices.Settings.SustainabilityMode ? "ON (sin retiros a privados; fees a tesorería/cashback/quema/gas BNB)" : "OFF")}");
        return 0;
    }

    /// <summary>trader sponsors: patrocinados, fees y cashback de anunciantes.</summary>
    private static int CmdSponsors(string[] args)
    {
        var sp = AppServices.Sponsored;
        _ = sp.ReloadAsync().Wait(5000);
        if (args.Length >= 3 && args[0].Equals("pay", StringComparison.OrdinalIgnoreCase)
            && double.TryParse(args[2], out var fee))
        {
            sp.RecordFeePayment(args[1], fee);
            var p = sp.GetActive().FirstOrDefault(x => x.Id == args[1]);
            Console.WriteLine($"fee registrado: {args[1]} +USD {fee}. Cashback del anunciante acreditado ({AppServices.Settings.AdvertiserCashbackBps} bps, settlement en REYNA).");
            return 0;
        }
        Console.WriteLine($"{'ID',-10}{'PROYECTO',-28}{'FEE USD',-9}{'ANUNCIANTE',-16}{'CB ACUM USD',-11}VERIFICADO");
        foreach (var p in sp.GetActive())
            Console.WriteLine($"{p.Id[..8],-10}{p.Name[..Math.Min(26, p.Name.Length)],-28}{p.FeePaidUsd,-9}{p.AdvertiserId[..Math.Min(14, p.AdvertiserId.Length)],-16}{sp.AdvertiserCashbackBalance(p.AdvertiserId),-11}{p.Verified}");
        Console.WriteLine($"fees totales: USD {sp.TotalFeesUsd}. Cashback de anunciantes: {AppServices.Settings.AdvertiserCashbackBps} bps sobre cada fee (ledger advertiser-cashback.json).");
        return 0;
    }

    /// <summary>trader dexs: catalogo multi-DEX (config/dexs.example.json) filtrado por red.</summary>
    private static int CmdDexs(string[] args)
    {
        var s = AppServices.Settings;
        long chainId = args.Length > 0 && long.TryParse(args[0], out var c) ? c : s.ChainId;
        var cat = DexCatalog.Load(s.DexCatalogPath);
        var chain = cat.ForChain(chainId);
        Console.WriteLine($"CATALOGO DE EXCHANGERS DeFi para chainId {chainId} ({(chain?.Name ?? s.NetworkName)})");
        Console.WriteLine($"archivo: {s.DexCatalogPath}  |  DexRegistry on-chain: {(string.IsNullOrWhiteSpace(s.DexRegistryAddress) ? "(configurar)" : s.DexRegistryAddress)}");
        if (chain == null)
        {
            Console.WriteLine("sin DEX cargados para esa chain en el catalogo");
            return 0;
        }
        Console.WriteLine($"wrapped native: {chain.WrappedNative}");
        Console.WriteLine();
        Console.WriteLine($"{'ID',-20}{'NOMBRE',-24}{'TIPO',-11}{'FEE',-10}{'ROUTER',-44}ACTIVO");
        foreach (var d in chain.Dexs)
        {
            var fee = d.FeeBps > 0 ? d.FeeBps + " bps" : (d.FeeTier > 0 ? "tier " + d.FeeTier : "-");
            var name = d.Name.Length <= 23 ? d.Name : d.Name[..23];
            Console.WriteLine($"{d.Id,-20}{name,-24}{d.Type,-11}{fee,-10}{(string.IsNullOrWhiteSpace(d.Router) ? "-" : d.Router),-44}{(d.Active ? "si" : "no")}");
        }
        Console.WriteLine();
        Console.WriteLine($"LENDERS (flash loans) en chainId {chainId}:");
        foreach (var l in chain.Lenders)
            Console.WriteLine($"  - {l.Kind,-18} provider={(string.IsNullOrWhiteSpace(l.Provider) ? "(elegir por par)" : l.Provider)} activo={(l.Active ? "si" : "no")} {l.Note}");
        Console.WriteLine();
        Console.WriteLine("REYNA y SANT son BEP-20/ERC-20 planos (sin blacklist ni impuesto): listables en cualquiera de estos DEX.");
        Console.WriteLine("SmartMaster.startArbMultiDex* resuelve los routers V2 activos on-chain desde DexRegistry (cualquier par de DEX V2 sirve para arbitrar).");
        return 0;
    }

    /// <summary>trader networks: redes EVM de la red SmartMaster (config/networks.example.json + hub ChainRegistry).</summary>
    private static int CmdNetworks(string[] args)
    {
        var s = AppServices.Settings;
        var cat = NetworkCatalog.Load(s.NetworkCatalogPath);
        Console.WriteLine($"REDES DE LA RED SMARTMASTER (hub ChainRegistry en chainId {cat.HubChainId})");
        Console.WriteLine($"archivo: {s.NetworkCatalogPath}  |  ChainRegistry on-chain: {(string.IsNullOrWhiteSpace(s.ChainRegistryAddress) ? "(configurar)" : s.ChainRegistryAddress)}");
        Console.WriteLine();
        Console.WriteLine($"{'CHAINID',-9}{'NOMBRE',-26}{'TESTNET',-8}{'ACTIVA',-8}{'WRAPPED NATIVE',-44}SMARTMASTER");
        foreach (var n in cat.Networks)
        {
            var name = n.Name.Length <= 25 ? n.Name : n.Name[..25];
            Console.WriteLine($"{n.ChainId,-9}{name,-26}{(n.Testnet ? "si" : "no"),-8}{(n.Active ? "si" : "no"),-8}{(string.IsNullOrWhiteSpace(n.WrappedNative) ? "-" : n.WrappedNative),-44}{(string.IsNullOrWhiteSpace(n.SmartMaster) ? "(pendiente)" : n.SmartMaster)}");
        }
        Console.WriteLine();
        Console.WriteLine($"Red configurada ahora: chainId {s.ChainId} ({s.NetworkName}). El gas on-chain siempre se paga en el nativo de cada red, jamas en REYNA.");
        return 0;
    }

    private static int CmdPs()
    {
        var running = ReadRunning();
        if (running.Count == 0) { Console.WriteLine("no hay estrategias corriendo"); return 0; }
        Console.WriteLine($"{'NOMBRE',-14}{'MODO',-8}{'PID',-8}DESDE (UTC)");
        foreach (var r in running)
        {
            bool alive = IsAlive(r.Pid);
            Console.WriteLine($"{r.Name,-14}{(r.Live ? "LIVE" : "PAPER"),-8}{(alive ? r.Pid.ToString() : "muerto"),-8}{r.SinceUtc:yyyy-MM-dd HH:mm:ss}");
        }
        return 0;
    }

    private static int CmdStop(string name)
    {
        Directory.CreateDirectory(TraderDir);
        File.WriteAllText(StopFile, name);
        Console.WriteLine(name.Equals("all", StringComparison.OrdinalIgnoreCase)
            ? "flag de stopwritten: se detienen todas las corridas"
            : $"flag de stop para '{name}' (el proceso la frena en el proximo tick)");
        return 0;
    }

    private static bool IsAlive(int pid)
    {
        try { return Process.GetProcessById(pid).HasExited == false; }
        catch { return false; }
    }

    private static List<RunningEntry> ReadRunning()
    {
        try
        {
            if (!File.Exists(RunningFile)) return new List<RunningEntry>();
            return JsonSerializer.Deserialize<List<RunningEntry>>(File.ReadAllText(RunningFile)) ?? new List<RunningEntry>();
        }
        catch { return new List<RunningEntry>(); }
    }

    private static void WriteRunning(string name, bool live)
    {
        var list = ReadRunning().Where(r => IsAlive(r.Pid) && r.Name != name).ToList();
        list.Add(new RunningEntry(name, live, Environment.ProcessId, DateTime.UtcNow));
        File.WriteAllText(RunningFile, JsonSerializer.Serialize(list));
    }

    private static void ClearRunning(string name)
    {
        var list = ReadRunning().Where(r => r.Name != name).ToList();
        File.WriteAllText(RunningFile, JsonSerializer.Serialize(list));
    }
}
