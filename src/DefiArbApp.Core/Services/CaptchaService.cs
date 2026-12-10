using System;

namespace DefiArbApp.Core.Services;

/// <summary>
/// Captcha matematico simple para acciones sensibles (retiros, activar AutoExecute).
/// Alternativa legitima: anuncio rewarded OPT-IN (el usuario elige ver el anuncio,
/// siempre etiquetado como anuncio; nunca disfrazado de captcha).
/// </summary>
public static class CaptchaService
{
    private static readonly Random _rng = new();

    /// <summary>Genera una pregunta tipo "7 + 5 = ?" y su respuesta.</summary>
    public static (string Question, int Answer) CreateMathCaptcha()
    {
        int a = _rng.Next(3, 15);
        int b = _rng.Next(2, 12);
        return ($"{a} + {b} = ?", a + b);
    }

    public static bool Verify(int expectedAnswer, string? input) =>
        int.TryParse(input?.Trim(), out var v) && v == expectedAnswer;
}
