using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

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

    /// Soporte y resistencia tecnicos: min de los bajos y max de los altos recientes.
    public (decimal support, decimal resistance) Levels(List<Candle> s, int window = 10)
    {
        try
        {
            if (s == null || s.Count < 3) return (0m, 0m);
            var w = s.Skip(Math.Max(0, s.Count - Math.Min(window, s.Count))).ToList();
            return (Math.Round(w.Min(c => c.L), 6), Math.Round(w.Max(c => c.H), 6));
        }
        catch { return (0m, 0m); }
    }

    /// Medidor de miedo/codicia: 0 = miedo extremo (rojo), 100 = codicia extrema (verde).
    public int FearGreed(List<Candle> s)
    {
        try
        {
            if (s == null || s.Count < 2) return 50;
            var first = s[0].C; var last = s[s.Count - 1].C;
            if (first <= 0m) return 50;
            var chg = (last - first) / first; // negativo = rojo
            var score = 50 + (int)Math.Round(chg * 1000); // -5% => 0, +5% => 100
            return Math.Clamp(score, 0, 100);
        }
        catch { return 50; }
    }

    /// Velas en texto: verde si C >= O, rojo si C < O.
    public string Render(List<Candle> s)
    {
        try
        {
            var sb = new StringBuilder();
            foreach (var c in s)
            {
                var up = c.C >= c.O;
                sb.Append(up ? "verde " : "rojo ").Append(c.C.ToString("0.######")).Append(' ');
            }
            return sb.ToString().Trim();
        }
        catch { return ""; }
    }
}
