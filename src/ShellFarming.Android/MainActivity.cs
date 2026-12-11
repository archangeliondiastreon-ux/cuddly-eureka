using Android.App;
using Android.OS;
using Android.Widget;
using ShellFarming.Core.Ads;
using ShellFarming.Core.Hold;
using ShellFarming.Core.Services;
using ShellFarming.Core.Wallet;

namespace ShellFarming.Android;

[Activity(Label = "Shell Farming", MainLauncher = true)]
public class MainActivity : Activity
{
    private readonly ShellFarmingService _svc = new();
    private const string User = "mobile-user";

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        SetContentView(Resource.Layout.activity_main);
        _svc.Agreements.Sign(User, CommunityAgreementService.CurrentVersion);

        var txtTitle = FindViewById<TextView>(Resource.Id.txtTitle)!;
        var txtEstandarte = FindViewById<TextView>(Resource.Id.txtEstandarte)!;
        var txtBalance = FindViewById<TextView>(Resource.Id.txtBalance)!;
        var edtAmount = FindViewById<EditText>(Resource.Id.edtAmount)!;
        var spnMethod = FindViewById<Spinner>(Resource.Id.spnMethod)!;
        var edtAddress = FindViewById<EditText>(Resource.Id.edtAddress)!;
        var btnWithdraw = FindViewById<Button>(Resource.Id.btnWithdraw)!;
        var txtWithdraw = FindViewById<TextView>(Resource.Id.txtWithdraw)!;
        var btnAds = FindViewById<Button>(Resource.Id.btnAds)!;
        var txtAds = FindViewById<TextView>(Resource.Id.txtAds)!;
        var btnFirma = FindViewById<Button>(Resource.Id.btnFirma)!;
        var btnResumen = FindViewById<Button>(Resource.Id.btnResumen)!;
        var txtOut = FindViewById<TextView>(Resource.Id.txtOut)!;
        var spnAsset = FindViewById<Spinner>(Resource.Id.spnAsset)!;
        var edtHoldAmount = FindViewById<EditText>(Resource.Id.edtHoldAmount)!;
        var btnHold = FindViewById<Button>(Resource.Id.btnHold)!;
        var txtHold = FindViewById<TextView>(Resource.Id.txtHold)!;
        var edtSendTo = FindViewById<EditText>(Resource.Id.edtSendTo)!;
        var edtSendAmount = FindViewById<EditText>(Resource.Id.edtSendAmount)!;
        var btnSendFree = FindViewById<Button>(Resource.Id.btnSendFree)!;
        var txtSend = FindViewById<TextView>(Resource.Id.txtSend)!;

        txtTitle.Text = "Shell Farming App";
        txtEstandarte.Text = "Grulla = precision | Tigre = bots (solo tesoreria) | 100% ganancias tuyas";

        spnMethod.Adapter = new ArrayAdapter<string>(this,
            Android.Resource.Layout.SimpleSpinnerItem, WithdrawalService.Methods);
        spnMethod.SetSelection(1); // USDT-BEP20
        spnAsset.Adapter = new ArrayAdapter<string>(this,
            Android.Resource.Layout.SimpleSpinnerItem, CryptoHoldService.Assets);
        spnAsset.SetSelection(2); // USDT

        void Refresh() => txtBalance.Text = _svc.Wallet.BalanceOf(User).ToString("0.000000") + " USD (self-custody, sin KYC)";
        Refresh();

        btnAds.Click += (_, _) =>
        {
            var r = _svc.Campaigns.Start(User, 1, AdNetwork.MetaAds, "medium", _svc.Ads);
            txtAds.Text = r.msg;
            Refresh();
        };

        btnFirma.Click += (_, _) =>
            txtOut.Text = _svc.Agreements.DeclareSerio(User, "SERIO")
                ? "Declaracion gente seria v1.0 OK (SERIO)"
                : "Falta escribir SERIO";

        btnResumen.Click += (_, _) =>
        {
            txtOut.Text = _svc.Dashboard.Resumen(User, _svc.Wallet, _svc.Withdrawals, _svc.Holdings)
                + " | ledger verificable: " + _svc.Ledger.VerifyChain();
        };

        btnWithdraw.Click += (_, _) =>
        {
            var gross = decimal.TryParse(edtAmount.Text, out var g) ? g : 0m;
            var method = spnMethod.SelectedItem?.ToString() ?? "USDT-BEP20";
            var dst = string.IsNullOrWhiteSpace(edtAddress.Text) ? "0x" + new string('a', 40) : edtAddress.Text!;
            var r = _svc.WithdrawPrivately(User, gross, method, dst); // retiro privado SIN KYC
            txtWithdraw.Text = r.msg;
            Refresh();
        };

        btnHold.Click += (_, _) =>
        {
            var asset = spnAsset.SelectedItem?.ToString() ?? "USDT";
            var amount = decimal.TryParse(edtHoldAmount.Text, out var a) ? a : 0m;
            txtHold.Text = _svc.Hold(User, asset, amount).msg; // holdear crypto self-custody
        };

        btnSendFree.Click += (_, _) =>
        {
            var to = string.IsNullOrWhiteSpace(edtSendTo.Text) ? "amigo" : edtSendTo.Text!;
            var asset = spnAsset.SelectedItem?.ToString() ?? "USDT";
            var amount = decimal.TryParse(edtSendAmount.Text, out var a) ? a : 0m;
            var r = _svc.SendFree(User, to, asset, amount); // envio SIN COSTO (fee 0)
            txtSend.Text = r.msg;
            Refresh();
        };
    }
}
