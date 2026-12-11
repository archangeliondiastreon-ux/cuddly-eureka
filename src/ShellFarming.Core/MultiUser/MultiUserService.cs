namespace ShellFarming.Core.MultiUser;

public class MultiUserService
{
    private readonly HashSet<string> _users = new();

    public bool Register(string userId)
    {
        try { return _users.Add(userId); } catch { return false; }
    }

    public int Count => _users.Count;
}
