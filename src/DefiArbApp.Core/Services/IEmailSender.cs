namespace DefiArbApp.Core.Services;

/// <summary>
/// Envio de emails (codigo de verificacion). En desarrollo se usa NullEmailSender
/// (el codigo queda en el log/pantalla). En produccion se configura SMTP en
/// Configuracion (SmtpHost no vacío) y se usa SmtpEmailSender con la contraseña
/// cifrada con la contraseña maestra (ver AppServices.ConfigureEmailSender).
/// </summary>
public interface IEmailSender
{
    /// <summary>Envia el codigo de verificacion. Devuelve true si se "envio".</summary>
    bool SendVerificationCode(string toEmail, string code);
}

/// <summary>Implementacion de desarrollo: no envia nada, el codigo se muestra en pantalla/log.</summary>
public class NullEmailSender : IEmailSender
{
    public static string? LastCode { get; private set; }
    public static string? LastTo { get; private set; }

    public bool SendVerificationCode(string toEmail, string code)
    {
        LastTo = toEmail;
        LastCode = code;
        System.Diagnostics.Debug.WriteLine($"[EMAIL DEV] codigo para {toEmail}: {code}");
        return true;
    }
}
