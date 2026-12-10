using System;
using System.Threading;
using System.Threading.Tasks;
using DefiArbApp.Core.Models;

namespace DefiArbApp.Core.Services;

public interface IArbitrageScanner
{
    event Action<LogEntry>? OnLog;
    event Action<ArbOpportunity>? OnOpportunity;
    bool IsRunning { get; }
    BotStats Stats { get; }
    Task StartAsync(BotSettings settings, CancellationToken ct);
    void Stop();
}
