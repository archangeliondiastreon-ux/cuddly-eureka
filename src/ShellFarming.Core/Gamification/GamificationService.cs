namespace ShellFarming.Core.Gamification;

public class GamificationService
{
    public int Points(decimal earnedUsd) => (int)Math.Round(earnedUsd * 10m, 0);
}
