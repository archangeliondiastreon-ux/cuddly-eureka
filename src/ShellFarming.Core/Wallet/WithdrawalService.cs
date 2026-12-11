using ShellFarming.Core.Ledger;

namespace ShellFarming.Core.Wallet;

/// <summary>
/// Retiros PRIVADOS sin KYC: solo la direccion destino self-custody (sin nombre, email ni DNI).
/// Metodos: USDT-TRC20, USDT-BEP20 (BSC testnet 97), USDT-ERC20 y P2P a otra wallet privada.
/// Reglas: retiro min 5 USD; fee unico 2% (min 0.10 USD) a la tesoreria; el resto 100% al usuario.
/// Cada retiro queda asentado en el ledger hash-chain (verificable).
/// </summary>
public class WithdrawalService
{
    public const decimal MinWithdrawUsd = 5m;
    public const decimal FeeShare = 0.02m;
    public const decimal MinFeeUsd = 0.10m;
    public static readonly string[] Methods = { "USDT-TRC20", "USDT-BEP20", "USDT-ERC20", "P2P" };

    private readonly LedgerService _ledger;

    public WithdrawalService(LedgerService ledger) { _ledger = ledger; }

    public (bool ok, decimal fee, decimal net, decimal netUsd, string message) Withdraw(
        string userId, decimal grossUsd, string method, string destinationAddress)
    {
        try
        {
            if (grossUsd < MinWithdrawUsd)
                return (false, 0m, 0m, 0m, $"retiro min {MinWithdrawUsd} USD");
            if (!Methods.Contains(method))
                return (false, 0m, 0m, 0m, "metodo invalido: " + string.Join(", ", Methods));
            if (string.IsNullOrWhiteSpace(destinationAddress))
                return (false, 0m, 0m, 0m, "direccion destino requerida (sin KYC: solo la address, sin datos personales)");

            var fee = Math.Max(Math.Round(grossUsd * FeeShare, 6), MinFeeUsd);
            var net = Math.Round(grossUsd - fee, 6);

            _ledger.Append(userId, "withdraw", grossUsd,
                $"fee={fee} net={net} {method} -> {destinationAddress} (sin KYC, self-custody)");

            return (true, fee, net, net,
                $"{net} USD enviados a {destinationAddress} via {method} | fee tesoreria {fee} USD | 100% del resto para vos");
        }
        catch (Exception ex)
        {
            return (false, 0m, 0m, 0m, "error: " + ex.Message);
        }
    }
}
