namespace ShellFarming.Core.Captcha;

public class CaptchaService
{
    public (string code, string question) New()
    {
        var a = new Random().Next(1, 9);
        var b = new Random().Next(1, 9);
        return ($"{a + b}", $"{a}+{b} = ?");
    }

    public bool Check(string code, string answer) => code == answer?.Trim();
}
