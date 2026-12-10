namespace DefiArbApp.Core.Models;

public class LogEntry
{
    public DateTime Time { get; set; } = DateTime.Now;
    public string Level { get; set; } = "INFO";
    public string Message { get; set; } = "";

    public override string ToString() => $"[{Time:HH:mm:ss}] {Level}: {Message}";
}
