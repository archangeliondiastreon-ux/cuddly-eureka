using System;
using System.Net;
using System.Net.Mail;

namespace DefiArbApp.Core.Services;

/// <summary>
/// Envio real de emails por SMTP (produccion). Las credenciales llegan ya descifradas:
/// la contraseña SMTP se guarda cifrada con la contraseña maestra y se descifra al
/// configurar (ver AppServices.ConfigureEmailSender). Si el envio falla devuelve false
/// y loguea el error; nunca tumba la app.
/// </summary>
public class SmtpEmailSender : IEmailSender
{
    private readonly string _host;
    private readonly int _port;
    private readonly string _user;
    private readonly string _password;
    private readonly string _from;
    private readonly bool _useSsl;

    public SmtpEmailSender(string host, int port, string user, string password, string from, bool useSsl)
    {
        _host = host ?? "";
        _port = port;
        _user = user ?? "";
        _password = password ?? "";
        _from = from ?? "";
        _useSsl = useSsl;
    }

    public bool SendVerificationCode(string toEmail, string code)
    {
        try
        {
            using var client = new SmtpClient(_host, _port)
            {
                EnableSsl = _useSsl,
                Credentials = string.IsNullOrWhiteSpace(_user)
                    ? CredentialCache.DefaultNetworkCredentials
                    : new NetworkCredential(_user, _password)
            };
            var from = string.IsNullOrWhiteSpace(_from)
                ? (_user.Contains('@') ? _user : "no-reply@defi-arb-app.local")
                : _from;
            using var msg = new MailMessage(from, toEmail)
            {
                Subject = "DeFi Arb App - codigo de verificacion",
                Body = $"Tu codigo de verificacion es: {code}\n\nValido 10 minutos. " +
                       "Si no lo pediste, ignorá este email.",
                IsBodyHtml = false
            };
            client.Send(msg);
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[EMAIL SMTP] fallo el envio a {toEmail}: {ex.Message}");
            return false;
        }
    }
}
