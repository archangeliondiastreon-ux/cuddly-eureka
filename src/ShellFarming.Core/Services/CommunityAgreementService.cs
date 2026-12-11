namespace ShellFarming.Core.Services;

/// Acuerdo de comunidad v1.0 y Declaracion de gente seria v1.0:
/// hay que escribir exactamente "SERIO".
public class CommunityAgreementService
{
    public const string CurrentVersion = "v1.0";
    private readonly HashSet<string> _signed = new();

    public bool Sign(string userId, string version)
    {
        try { return _signed.Add(userId + ":" + version); }
        catch { return false; }
    }

    public bool HasAgreement(string userId, string version) => _signed.Contains(userId + ":" + version);

    public bool DeclareSerio(string userId, string typed) => typed.Trim() == "SERIO";
}
