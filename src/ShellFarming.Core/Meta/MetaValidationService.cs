namespace ShellFarming.Core.Meta;

/// Meta-validacion: cordura de los datos antes de mostrarlos.
public class MetaValidationService
{
    public bool IsSaneUsd(decimal usd) => usd >= 0m && usd < 1_000_000_000m;
}
