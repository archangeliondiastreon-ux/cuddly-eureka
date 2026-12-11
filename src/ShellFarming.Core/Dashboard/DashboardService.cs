using ShellFarming.Core.Hold;
using ShellFarming.Core.Wallet;

namespace ShellFarming.Core.Dashboard;

/// Resumen del usuario: saldo self-custody SIN KYC, retiro privado, holdings y envios sin costo.
public class DashboardService
{
    public string Resumen(string userId, WalletService wallet, WithdrawalService withdrawals, CryptoHoldService holdings) =>
        $"saldo {wallet.BalanceOf(userId)} USD (self-custody, sin KYC) | " +
        $"retiro min {WithdrawalService.MinWithdrawUsd} USD | metodos: {string.Join(", ", WithdrawalService.Methods)} | " +
        $"fee {WithdrawalService.FeeShare * 100}% (min {WithdrawalService.MinFeeUsd} USD) a tesoreria, resto 100% usuario | " +
        $"envios internos SIN COSTO (fee 0) | holdings: {string.Join(", ", holdings.Of(userId).Select(kv => kv.Key + " x" + kv.Value))}";
}
