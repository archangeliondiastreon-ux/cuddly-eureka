using ShellFarming.Core.Hold;
using ShellFarming.Core.Ledger;
using ShellFarming.Core.Services;
using ShellFarming.Core.Trading;
using ShellFarming.Core.Wallet;
using Xunit;

namespace ShellFarming.Tests;

/// Tests de las reglas de oro: ledger verificable, retiro sin KYC con fee 2% (mín 0.10 USD),
/// envíos sin costo, hold self-custody, bots solo tesorería con autoExecute = false.

public class LedgerTests
{
    [Fact]
    public void VerifyChain_ok_tras_appends()
    {
        var l = new LedgerService();
        l.Append("u1", "ad", 0.025m, "MetaAds medium");
        l.Append("u1", "withdraw", 5m, "P2P -> 0xabc");
        Assert.True(l.VerifyChain());
        Assert.Equal(2, l.Entries.Count);
        Assert.Equal("GENESIS", l.Entries[0].PrevHash);
        Assert.Equal(l.Entries[0].Hash, l.Entries[1].PrevHash);
    }
}

public class WithdrawalTests
{
    [Fact]
    public void Minimo_5_USD()
    {
        var w = new WithdrawalService(new LedgerService());
        Assert.False(w.Withdraw("u", 4.99m, "P2P", "0xabc").ok);
        Assert.True(w.Withdraw("u", 5m, "P2P", "0xabc").ok);
    }

    [Fact]
    public void Fee_2_por_ciento_en_retiro_grande()
    {
        var w = new WithdrawalService(new LedgerService());
        var r = w.Withdraw("u", 100m, "USDT-BEP20", "0xabc");
        Assert.True(r.ok);
        Assert.Equal(2m, r.fee);
        Assert.Equal(98m, r.net); // resto 100% usuario
    }

    [Fact]
    public void Fee_minimo_0_10_en_retiro_chico()
    {
        var w = new WithdrawalService(new LedgerService());
        var r = w.Withdraw("u", 5m, "USDT-TRC20", "Txxx");
        Assert.True(r.ok);
        Assert.Equal(0.10m, r.fee);
        Assert.Equal(4.90m, r.net);
    }

    [Fact]
    public void Sin_direccion_falla_sin_KYC_solo_address()
    {
        var w = new WithdrawalService(new LedgerService());
        Assert.False(w.Withdraw("u", 10m, "P2P", "").ok);
        Assert.False(w.Withdraw("u", 10m, "P2P", "   ").ok);
    }

    [Fact]
    public void Metodo_invalido_falla()
    {
        var w = new WithdrawalService(new LedgerService());
        Assert.False(w.Withdraw("u", 10m, "EFECTIVO", "0xabc").ok);
    }

    [Fact]
    public void El_retiro_queda_en_el_ledger()
    {
        var ledger = new LedgerService();
        var w = new WithdrawalService(ledger);
        w.Withdraw("u", 10m, "P2P", "0xabc");
        Assert.Single(ledger.Entries);
        Assert.Equal("withdraw", ledger.Entries[0].Type);
        Assert.True(ledger.VerifyChain());
    }
}

public class TransferTests
{
    [Fact]
    public void SendFree_fee_0_mueve_saldo()
    {
        var ledger = new LedgerService();
        var wallet = new WalletService();
        wallet.Credit("a", 10m);
        var t = new TransferService(ledger, wallet);
        var r = t.SendFree("a", "b", "USDT", 3m);
        Assert.True(r.ok);
        Assert.Equal(7m, wallet.BalanceOf("a"));
        Assert.Equal(3m, wallet.BalanceOf("b"));
        Assert.Contains("fee 0", r.msg);
    }

    [Fact]
    public void No_puede_enviarse_a_si_mismo()
    {
        var t = new TransferService(new LedgerService(), new WalletService());
        Assert.False(t.SendFree("a", "a", "USDT", 1m).ok);
    }

    [Fact]
    public void Saldo_insuficiente_falla()
    {
        var wallet = new WalletService();
        var t = new TransferService(new LedgerService(), wallet);
        Assert.False(t.SendFree("a", "b", "USDT", 1m).ok);
    }
}

public class HoldTests
{
    [Fact]
    public void Asset_invalido_falla()
    {
        var h = new CryptoHoldService(new LedgerService());
        Assert.False(h.Hold("u", "DOGE", 1m).ok);
    }

    [Fact]
    public void Monto_debe_ser_positivo()
    {
        var h = new CryptoHoldService(new LedgerService());
        Assert.False(h.Hold("u", "BTC", 0m).ok);
    }

    [Fact]
    public void Acumula_holds_por_asset()
    {
        var h = new CryptoHoldService(new LedgerService());
        Assert.True(h.Hold("u", "BTC", 0.5m).ok);
        Assert.True(h.Hold("u", "BTC", 0.25m).ok);
        Assert.Equal(0.75m, h.Of("u")["BTC"]);
    }
}

public class TradingTests
{
    [Fact]
    public void AutoExecute_es_siempre_false()
    {
        Assert.False(TradingBotService.autoExecute);
        Assert.Equal(97, TradingBotService.BscTestnetChainId);
    }

    [Fact]
    public void La_senal_siempre_dice_solo_tesoreria_y_sin_autoexecute()
    {
        var chart = new ChartService();
        var bot = new TradingBotService();
        var s = bot.BuyTheDipSignal(chart.Series(24), chart);
        Assert.Contains("tesoreria", s);
        Assert.Contains("autoExecute", s);
    }
}

public class ChartTests
{
    [Fact]
    public void FearGreed_en_rango_0_100()
    {
        var chart = new ChartService();
        var f = chart.FearGreed(chart.Series(24));
        Assert.InRange(f, 0, 100);
    }

    [Fact]
    public void Soporte_no_supera_resistencia()
    {
        var chart = new ChartService();
        var (sup, res) = chart.Levels(chart.Series(24));
        Assert.True(sup <= res);
    }
}

public class AgreementTests
{
    [Fact]
    public void Solo_vale_SERIO_exacto()
    {
        var a = new CommunityAgreementService();
        Assert.True(a.DeclareSerio("u", "SERIO"));
        Assert.False(a.DeclareSerio("u", "serio"));
        Assert.False(a.DeclareSerio("u", "otro"));
    }
}
