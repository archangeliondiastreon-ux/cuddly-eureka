namespace ShellFarming.Core.Community;

public class CommunityService
{
    private readonly List<string> _posts = new();

    public void Post(string userId, string text)
    {
        try { _posts.Add($"{userId}: {text}"); } catch { }
    }

    public IReadOnlyList<string> Feed() => _posts;
}
