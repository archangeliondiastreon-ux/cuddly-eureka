namespace ShellFarming.Core.Motor;

public enum AgencyKind { Micro, Pyme, Enterprise }

/// Topes por agencia para bots: Micro 10u/10%, Pyme 100u/20%, Enterprise 500u/20%.
public record AgencyProfile(AgencyKind Kind, decimal MaxUnitsPerRun, decimal MaxSharePerRun)
{
    public static readonly AgencyProfile Micro = new(AgencyKind.Micro, 10m, 0.10m);
    public static readonly AgencyProfile Pyme = new(AgencyKind.Pyme, 100m, 0.20m);
    public static readonly AgencyProfile Enterprise = new(AgencyKind.Enterprise, 500m, 0.20m);

    public static AgencyProfile For(AgencyKind k) => k switch
    {
        AgencyKind.Micro => Micro,
        AgencyKind.Pyme => Pyme,
        _ => Enterprise
    };
}
