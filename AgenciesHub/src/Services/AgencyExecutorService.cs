using System.Text.Json;
using DefiArbApp.Agencies.Models;

namespace DefiArbApp.Agencies.Services;

/// <summary>
/// Servicio off-chain de agencias ejecutivas. Persiste ordenes en agency-orders.json.
/// La ejecucion on-chain va via AgencyExecutor.executeOrder (EXECUTOR_ROLE en SmartMaster).
/// </summary>
public class AgencyExecutorService : IAgencyExecutorService
{
    private readonly string _statePath;
    private readonly Dictionary<string, AgencyOrder> _orders = new();
    private readonly object _lock = new();

    public AgencyExecutorService(string statePath)
    {
        _statePath = statePath;
        if (File.Exists(statePath))
        {
            var doc = JsonDocument.Parse(File.ReadAllText(statePath));
            if (doc.RootElement.TryGetProperty("orders", out var arr))
                foreach (var o in arr.EnumerateArray())
                {
                    var order = new AgencyOrder
                    {
                        Id = o.GetProperty("id").GetString() ?? "",
                        Strategy = o.GetProperty("strategy").GetString() ?? "",
                        DexA = o.GetProperty("dexA").GetString() ?? "",
                        DexB = o.GetProperty("dexB").GetString() ?? "",
                        AmountIn = o.GetProperty("amountIn").GetDecimal(),
                        MinProfit = o.GetProperty("minProfit").GetDecimal(),
                        AgencyAddress = o.GetProperty("agencyAddress").GetString() ?? "",
                        Executed = o.GetProperty("executed").GetBoolean()
                    };
                    _orders[order.Id] = order;
                }
        }
    }

    public string PlaceOrder(string agencyAddress, string strategy, string dexA, string dexB, decimal amountIn, decimal minProfit)
    {
        lock (_lock)
        {
            var order = new AgencyOrder
            {
                AgencyAddress = agencyAddress,
                Strategy = strategy,
                DexA = dexA,
                DexB = dexB,
                AmountIn = amountIn,
                MinProfit = minProfit
            };
            _orders[order.Id] = order;
            Persist();
            return order.Id;
        }
    }

    public bool ExecuteOrder(string orderId)
    {
        lock (_lock)
        {
            if (!_orders.TryGetValue(orderId, out var order)) return false;
            if (order.Executed) return false;
            // Aca se llamaria a AgencyExecutor.executeOrder on-chain; en paper mode solo marcamos.
            order.Executed = true;
            Persist();
            return true;
        }
    }

    public IReadOnlyList<AgencyOrder> ListOrders()
    {
        lock (_lock) { return _orders.Values.OrderBy(o => o.PlacedAt).ToList(); }
    }

    public AgencyOrder? GetOrder(string orderId)
    {
        lock (_lock) { return _orders.TryGetValue(orderId, out var o) ? o : null; }
    }

    public string GetAgencyReport(string agencyAddress)
    {
        lock (_lock)
        {
            var mine = _orders.Values.Where(o => o.AgencyAddress == agencyAddress).ToList();
            var lines = new List<string>
            {
                $"Agencia: {agencyAddress}",
                $"Ordenes totales: {mine.Count}, ejecutadas: {mine.Count(o => o.Executed)}",
                $"Volumen total: {mine.Sum(o => o.AmountIn)}"
            };
            foreach (var o in mine)
                lines.Add($"  - {o.Id[..8]}... {o.Strategy} {o.DexA}->{o.DexB} amount={o.AmountIn} executed={o.Executed}");
            return string.Join(Environment.NewLine, lines);
        }
    }

    private void Persist()
    {
        var state = new { orders = _orders.Values };
        File.WriteAllText(_statePath, JsonSerializer.Serialize(state, new JsonSerializerOptions { WriteIndented = true }));
    }
}
