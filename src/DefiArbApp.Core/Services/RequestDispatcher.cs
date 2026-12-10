using System;
using System.Linq;
using System.Threading;
using DefiArbApp.Core.Models;

namespace DefiArbApp.Core.Services;

/// <summary>Ver <see cref="IRequestDispatcher"/>.</summary>
public class RequestDispatcher : IRequestDispatcher
{
    private readonly ITradingRequestQueue _queue;
    private readonly ITradingEngine _engine;
    private Timer? _timer;
    private TradingRequest? _current;
    private DateTime _currentStartedUtc;
    private int _prevPollMs;

    public bool IsRunning { get; private set; }
    public string? CurrentRequestId => _current?.Id;

    public RequestDispatcher(ITradingRequestQueue queue, ITradingEngine engine)
    {
        _queue = queue;
        _engine = engine;
    }

    public void Start(int pollMs = 2000)
    {
        if (IsRunning) return;
        IsRunning = true;
        _timer = new Timer(_ => Tick(), null, 0, pollMs);
    }

    public void Stop()
    {
        IsRunning = false;
        _timer?.Dispose();
        _timer = null;
        FinalizeCurrent("cancelled", "dispatcher detenido");
    }

    private void Tick()
    {
        try
        {
            if (_current != null)
            {
                // ¿Se canceló o se cumplió el tiempo máximo?
                var fresh = _queue.Get(_current.Id);
                var maxElapsed = _current.MaxMinutes > 0 && DateTime.UtcNow - _currentStartedUtc > TimeSpan.FromMinutes(_current.MaxMinutes);
                if (fresh == null || fresh.Status == "cancelled" || maxElapsed)
                {
                    FinalizeCurrent(fresh?.Status == "cancelled" ? "cancelled" : "done",
                        maxElapsed ? "tiempo máximo cumplido" : null);
                    return;
                }
                return; // hay una corrida activa: se espera a que termine
            }

            var req = _queue.NextDue();
            if (req == null) return;

            // Gate de live: ZeroRiskMode / AutoExecute / contrato / términos (MembershipService.CanRunLive)
            if (!req.PaperOnly && !AppServices.Membership.CanRunLive)
            {
                _queue.UpdateStatus(req.Id, "rejected",
                    "live bloqueado: ZeroRiskMode ON o falta AutoExecute/contrato/términos (ver MembershipService.CanRunLive)");
                _queue.AppendLog(req.Id, $"[dispatcher] RECHAZADA: live no permitido ({DateTime.UtcNow:u})");
                return;
            }

            // Habilitar SOLO la estrategia pedida y aplicar parámetros soportados.
            foreach (var st in _engine.Strategies)
                st.Enabled = st.Kind.ToString().Equals(req.Strategy, StringComparison.OrdinalIgnoreCase);
            _prevPollMs = AppServices.Settings.PollIntervalMs;
            if (req.Params.TryGetValue("pollIntervalMs", out var p) && int.TryParse(p, out var pms) && pms >= 250)
                AppServices.Settings.PollIntervalMs = pms;

            _engine.OnSignal += OnRequestSignal;
            _engine.Start(paperOnly: req.PaperOnly);
            _current = req;
            _currentStartedUtc = DateTime.UtcNow;
            _queue.UpdateStatus(req.Id, "running", req.PaperOnly ? "paper" : "LIVE");
            _queue.AppendLog(req.Id,
                $"[dispatcher] INICIO {req.Strategy} modo={(req.PaperOnly ? "PAPER" : "LIVE")} params={string.Join(",", req.Params.Select(kv => kv.Key + "=" + kv.Value))} ({DateTime.UtcNow:u})");
        }
        catch (Exception ex)
        {
            if (_current != null)
            {
                _queue.AppendLog(_current.Id, $"[dispatcher] ERROR: {ex.Message}");
                FinalizeCurrent("done", "error: " + ex.Message);
            }
        }
    }

    private void OnRequestSignal(TradeSignal sig)
    {
        if (_current == null) return;
        var meta = $"{sig.Strategy}|{sig.Action}|{sig.Score:0.00}|{sig.AtUtc:yyyy-MM-ddTHH:mm:ssZ}";
        var hash = Nethereum.Utils.Sha3Keccak.Current.CalculateHash(meta + "|" + sig.Description);
        _queue.AppendLog(_current.Id,
            $"[{sig.AtUtc:yyyy-MM-dd HH:mm:ss}Z] {(sig.Paper ? "PAPER" : "LIVE ")} {sig.Strategy,-10} {sig.Action,-5} score={sig.Score:0.00} {sig.Description} hash=0x{hash}");
    }

    private void FinalizeCurrent(string status, string? note)
    {
        if (_current == null) return;
        _engine.OnSignal -= OnRequestSignal;
        _engine.Stop();
        AppServices.Settings.PollIntervalMs = _prevPollMs;
        // restaurar estrategias por defecto (todas habilitadas)
        foreach (var st in _engine.Strategies) st.Enabled = true;
        _queue.UpdateStatus(_current.Id, status, note);
        _queue.AppendLog(_current.Id, $"[dispatcher] FIN status={status} ({DateTime.UtcNow:u})");
        _current = null;
    }
}
