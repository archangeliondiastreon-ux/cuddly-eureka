namespace ShellFarming.Core.Dex;

public class PriceFeedService
{
    /// Referencia de SHELL en USD.
    public const decimal ShellRefUsd = 0.50m;
    public decimal ShellUsd() => ShellRefUsd;
}
