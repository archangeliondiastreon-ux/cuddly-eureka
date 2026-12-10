namespace DefiArbApp.Core.Models;

public class BotStats
{
    public int OpportunitiesFound { get; set; }
    public int TradesAttempted { get; set; }
    public int TradesSucceeded { get; set; }
    public int TradesReverted { get; set; }
    public decimal TotalProfit { get; set; }      // en token base
    public decimal TotalGasSpent { get; set; }    // en token nativo (BNB/ETH)
    public DateTime? StartedAt { get; set; }
    public string LastError { get; set; } = "";
}
