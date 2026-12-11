namespace ShellFarming.Core.Trading;

public record Candle(DateTime At, decimal O, decimal H, decimal L, decimal C);

public class ChartService
{
    public List<Candle> Series(int n = 24)
    {
        var list = new List<Candle>();
        var rnd = new Random(7);
        var p = 0.50m;
        for (var i = 0; i < n; i++)
        {
            var o = p;
            var c = Math.Round(o + (decimal)(rnd.NextDouble() - 0.5) * 0.02m, 6);
            list.Add(new Candle(DateTime.UtcNow.AddHours(-n + i), o, Math.Max(o, c), Math.Min(o, c), c));
            p = c;
        }
        return list;
    }

    public decimal Sma(List<Candle> s, int k)
    {
        if (s.Count == 0 || k <= 0) return 0m;
        var take = Math.Min(k, s.Count);
        decimal sum = 0m;
        for (var i = s.Count - take; i < s.Count; i++) sum += s[i].C;
        return Math.Round(sum / take, 6);
    }
}
