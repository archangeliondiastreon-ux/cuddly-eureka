namespace ShellFarming.Core.Motor;

public class EnterpriseAutomationService
{
    public string Plan(AgencyProfile p) =>
        $"plan {p.Kind}: tope {p.MaxUnitsPerRun} unidades y {p.MaxSharePerRun * 100}% por corrida (solo tesoreria)";
}
