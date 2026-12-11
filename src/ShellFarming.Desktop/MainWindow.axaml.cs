using Avalonia.Controls;
using ShellFarming.Core.Ads;
using ShellFarming.Core.Hold;
using ShellFarming.Core.Services;
using ShellFarming.Core.Wallet;

namespace ShellFarming.Desktop;

public partial class MainWindow : Window
{
    private readonly ShellFarmingService _svc = new();
    private const string User = "desktop-user";

    public MainWindow()
    {
        InitializeComponent();
        _svc.Agreements.Sign(User, CommunityAgreementService.CurrentVersion);

        var txtBalance = this.FindControl<TextBlock>("TxtBalance");
        var btnAds = this.FindControl<Button>("BtnAds");
        var txtAds = this.FindControl<TextBlock>("TxtAds");
        var btnFirma = this.FindControl<Button>("BtnFirma");
        var txtFirma = this.FindControl<TextBlock>("TxtFirma");
        var btnResumen = this.FindControl<Button>("BtnResumen");
        var txtResumen = this.FindControl<TextBlock>("TxtResumen");
        var withdrawAmount = this.FindControl<TextBox>("WithdrawAmount");
        var withdrawMethod = this.FindControl<ComboBox>("WithdrawMethod");
        var withdrawAddress = this.FindControl<TextBox>("WithdrawAddress");
        var btnWithdraw = this.FindControl<Button>("BtnWithdraw");
        var withdrawStatus = this.FindControl<TextBlock>("WithdrawStatus");
        var holdAsset = this.FindControl<ComboBox>("HoldAsset");
        var holdAmount = this.FindControl<TextBox>("HoldAmount");
        var btnHold = this.FindControl<Button>("BtnHold");
        var holdStatus = this.FindControl<TextBlock>("HoldStatus");
        var sendTo = this.FindControl<TextBox>("SendTo");
        var sendAsset = this.FindControl<ComboBox>("SendAsset");
        var sendAmount = this.FindControl<TextBox>("SendAmount");
        var btnSendFree = this.FindControl<Button>("BtnSendFree");
        var sendStatus = this.FindControl<TextBlock>("SendStatus");
        var txtOut = this.FindControl<TextBlock>("TxtOut");

        withdrawMethod!.ItemsSource = WithdrawalService.Methods;
        withdrawMethod.SelectedIndex = 1; // USDT-BEP20
        holdAsset!.ItemsSource = CryptoHoldService.Assets;
        holdAsset.SelectedIndex = 2; // USDT
        sendAsset!.ItemsSource = CryptoHoldService.Assets;
        sendAsset.SelectedIndex = 2; // USDT

        void Refresh() => txtBalance!.Text = _svc.Wallet.BalanceOf(User).ToString("0.000000") + " USD (self-custody, sin KYC)";
        Refresh();

        btnAds!.Click += (_, _) =>
        {
            var r = _svc.Campaigns.Start(User, 1, AdNetwork.MetaAds, "medium", _svc.Ads);
            txtAds!.Text = r.msg;
            Refresh();
        };

        btnFirma!.Click += (_, _) =>
            txtFirma!.Text = _svc.Agreements.DeclareSerio(User, "SERIO")
                ? "Declaracion gente seria v1.0 OK (SERIO)"
                : "Falta escribir SERIO";

        btnResumen!.Click += (_, _) =>
        {
            txtResumen!.Text = _svc.Dashboard.Resumen(User, _svc.Wallet, _svc.Withdrawals, _svc.Holdings)
                + " | ledger verificable: " + _svc.Ledger.VerifyChain();
        };

        btnWithdraw!.Click += (_, _) =>
        {
            var gross = decimal.TryParse(withdrawAmount!.Text, out var g) ? g : 0m;
            var method = withdrawMethod.SelectedItem?.ToString() ?? "USDT-BEP20";
            var dst = string.IsNullOrWhiteSpace(withdrawAddress!.Text)
                ? "0x" + new string('a', 40)
                : withdrawAddress!.Text!;
            var r = _svc.WithdrawPrivately(User, gross, method, dst); // retiro privado SIN KYC
            withdrawStatus!.Text = r.msg;
            Refresh();
            txtOut!.Text = "ultimo hash del ledger: " + _svc.Ledger.Entries[^1].Hash[..16] + "... verificable=" + _svc.Ledger.VerifyChain();
        };

        btnHold!.Click += (_, _) =>
        {
            var asset = holdAsset.SelectedItem?.ToString() ?? "USDT";
            var amount = decimal.TryParse(holdAmount!.Text, out var a) ? a : 0m;
            holdStatus!.Text = _svc.Hold(User, asset, amount).msg; // holdear crypto self-custody
        };

        btnSendFree!.Click += (_, _) =>
        {
            var to = string.IsNullOrWhiteSpace(sendTo!.Text) ? "amigo" : sendTo!.Text!;
            var asset = sendAsset.SelectedItem?.ToString() ?? "USDT";
            var amount = decimal.TryParse(sendAmount!.Text, out var a) ? a : 0m;
            var r = _svc.SendFree(User, to, asset, amount); // envio SIN COSTO (fee 0)
            sendStatus!.Text = r.msg;
            Refresh();
        };
    }
}
