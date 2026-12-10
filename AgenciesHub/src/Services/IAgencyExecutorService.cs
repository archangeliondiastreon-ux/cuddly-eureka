using DefiArbApp.Agencies.Models;

namespace DefiArbApp.Agencies.Services;

/// <summary>Servicio de agencias ejecutivas (AgenciesHub): coloca y ejecuta ordenes de arbitraje.</summary>
public interface IAgencyExecutorService
{
    string PlaceOrder(string agencyAddress, string strategy, string dexA, string dexB, decimal amountIn, decimal minProfit);
    bool ExecuteOrder(string orderId);
    IReadOnlyList<AgencyOrder> ListOrders();
    AgencyOrder? GetOrder(string orderId);
    string GetAgencyReport(string agencyAddress);
}
