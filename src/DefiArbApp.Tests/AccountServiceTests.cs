using DefiArbApp.Core.Services;
using Xunit;

namespace DefiArbApp.Tests;

/// <summary>Tests del numero de seguridad de 9 digitos (codigo de verificacion de email).</summary>
public class AccountServiceTests
{
    [Fact]
    public void EmailCode_SiempreTiene9Digitos()
    {
        for (int i = 0; i < 200; i++)
        {
            var code = AccountService.GenerateEmailCode();
            Assert.Equal(9, code.Length);
            Assert.All(code, c => Assert.True(char.IsDigit(c)));
            Assert.InRange(long.Parse(code), 0, 999_999_999);
        }
    }
}
