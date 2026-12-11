using ShellFarming.Core.Ledger;

namespace ShellFarming.Core.Wallet;

/// <summary>
/// Envios SIN COSTO entre usuarios de la app: P2P interno, fee 0 USD, instantaneo,
/// asentado en el ledger hash-chain. (On-chain, USDT-TRC20 tiene fee de red casi cero;
/// el envio interno directamente no tiene ningun fee ni gas.)
/// </summary>
public class TransferService
{
    public const decimal FeeUsd = 0m;

    private readonly LedgerService _ledger;
    private readonly WalletService _wallet; // saldos USD (USDT) de usuarios

    public TransferService(LedgerService ledger, WalletService wallet)
    {
        _ledger = ledger;
        _wallet = wallet;
    }

    public (bool ok, string msg) SendFree(string from, string to, string asset, decimal amount)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(to))
                return (false, "emisor y destino requeridos");
            if (from == to) return (false, "no podes enviarte a vos mismo");
            if (amount <= 0m) return (false, "monto > 0");

            if (asset.Trim().Equals("USDT", StringComparison.OrdinalIgnoreCase))
            {
                if (!_wallet.Debit(from, amount)) return (false, "saldo USDT insuficiente");
                _wallet.Credit(to, amount);
            }

            _ledger.Append(from, "send-free", amount,
                $"{amount} {asset.Trim().ToUpperInvariant()} -> {to} (P2P interno, fee {FeeUsd} USD, sin costo)");

            return (true, $"{amount} {asset.ToUpperInvariant()} enviados a {to} SIN COSTO (fee {FeeUsd} USD, ledger asentado)");
        }
        catch (Exception ex) { return (false, "error: " + ex.Message); }
    }
}
