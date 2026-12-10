namespace DefiArbApp.Core.Models;

/// <summary>Una diferencia de precio detectada entre dos pools.</summary>
public class ArbOpportunity
{
    public DateTime DetectedAt { get; set; }
    public string PairA { get; set; } = "";
    public string PairB { get; set; } = "";
    public double PriceA { get; set; }   // precio de tokenA en pairA (en tokenB)
    public double PriceB { get; set; }   // precio de tokenA en pairB (en tokenB)
    public double SpreadPct { get; set; } // (caro - barato) / barato * 100
    public double EstimatedNetPct { get; set; } // spread menos fees (0.3% x 2) menos flash fee
    public bool Executed { get; set; }
    public string Note { get; set; } = "";
}
