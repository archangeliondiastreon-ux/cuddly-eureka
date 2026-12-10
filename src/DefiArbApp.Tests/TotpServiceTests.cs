using DefiArbApp.Core.Services;
using Xunit;

namespace DefiArbApp.Tests;

/// <summary>Tests del TOTP RFC 6238 (compatible con Google Authenticator).</summary>
public class TotpServiceTests
{
    [Fact]
    public void GenerateSecret_Base32RoundTrip_20Bytes()
    {
        var secret = TotpService.GenerateSecret();
        var bytes = TotpService.Base32Decode(secret);
        Assert.Equal(20, bytes.Length);
        Assert.Equal(secret, TotpService.Base32Encode(bytes));
    }

    [Fact]
    public void CurrentCode_Tiene6Digitos_Y_Verifica()
    {
        var secret = TotpService.GenerateSecret();
        var code = TotpService.CurrentCode(secret);
        Assert.Equal(6, code.Length);
        Assert.All(code, c => Assert.True(char.IsDigit(c)));
        Assert.True(TotpService.Verify(secret, code));
    }

    [Fact]
    public void Verify_RechazaVacio_Nulo_Y_CodigoDistinto()
    {
        var secret = TotpService.GenerateSecret();
        Assert.False(TotpService.Verify(secret, ""));
        Assert.False(TotpService.Verify(secret, null));
        Assert.False(TotpService.Verify(secret, "abcdef"));
        var code = TotpService.CurrentCode(secret);
        var wrong = code == "000000" ? "000001" : "000000";
        Assert.False(TotpService.Verify(secret, wrong));
    }

    [Fact]
    public void GetUri_EsOtpauthValido()
    {
        var secret = TotpService.GenerateSecret();
        var uri = TotpService.GetUri(secret, "user@example.com", "DeFi Arb App");
        Assert.StartsWith("otpauth://totp/", uri);
        Assert.Contains("secret=" + secret, uri);
        Assert.Contains("digits=6", uri);
        Assert.Contains("period=30", uri);
        Assert.Contains("issuer=DeFi%20Arb%20App", uri);
    }
}
