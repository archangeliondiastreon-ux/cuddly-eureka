using ShellFarming.Core.Services;

namespace ShellFarming.Win;

/// <summary>
/// App de Windows nativa (WinForms, SIN Avalonia). Mismas reglas de oro:
/// 100% de las ganancias al usuario; retiro privado SIN KYC; envíos sin costo;
/// holdear crypto self-custody; ledger verificable; bots solo tesorería,
/// autoExecute = false. Todo con try/catch.
/// </summary>
public class MainForm : Form
{
    private readonly ShellFarmingService _svc = new();
    private readonly TextBox _txtUser = new() { Text = "win-user", Width = 120 };
    private readonly TextBox _txtAmount = new() { Width = 100 };
    private readonly ComboBox _cmbMethod = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 140 };
    private readonly TextBox _txtAddress = new() { Width = 220 };
    private readonly ComboBox _cmbAsset = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 100 };
    private readonly TextBox _txtTo = new() { Width = 120 };
    private readonly TextBox _txtFirma = new() { Width = 120 };
    private readonly TextBox _txtOut = new() { Multiline = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill, ReadOnly = true, Font = new Font("Consolas", 9F) };

    public MainForm()
    {
        try
        {
            Text = "Shell Farming App - Windows (WinForms, sin Avalonia)";
            Width = 760; Height = 560;
            StartPosition = FormStartPosition.CenterScreen;

            _cmbMethod.Items.AddRange(ShellFarming.Core.Wallet.WithdrawalService.Methods);
            _cmbMethod.SelectedIndex = 0;
            _cmbAsset.Items.AddRange(ShellFarming.Core.Hold.CryptoHoldService.Assets);
            _cmbAsset.SelectedIndex = 2; // USDT

            var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 110, FlowDirection = FlowDirection.LeftToRight, WrapContents = true };
            top.Controls.Add(Lbl("Usuario:")); top.Controls.Add(_txtUser);
            top.Controls.Add(Btn("Resumen", OnResumen));
            top.Controls.Add(Btn("Ad demo (+100% usuario)", OnAdDemo));
            top.Controls.Add(Btn("Verificar ledger", OnVerify));
            top.Controls.Add(Lbl("Firma:")); top.Controls.Add(_txtFirma); top.Controls.Add(Btn("Declarar SERIO", OnFirma));

            var mid = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 110, FlowDirection = FlowDirection.LeftToRight, WrapContents = true };
            mid.Controls.Add(Lbl("Monto USD:")); mid.Controls.Add(_txtAmount);
            mid.Controls.Add(Lbl("Método:")); mid.Controls.Add(_cmbMethod);
            mid.Controls.Add(Lbl("Dirección destino (sin KYC):")); mid.Controls.Add(_txtAddress);
            mid.Controls.Add(Btn("RETIRAR (min 5 USD, fee 2% a tesorería)", OnWithdraw));
            mid.Controls.Add(Lbl("Asset:")); mid.Controls.Add(_cmbAsset);
            mid.Controls.Add(Btn("HOLDEAR (self-custody)", OnHold));
            mid.Controls.Add(Lbl("Enviar a:")); mid.Controls.Add(_txtTo);
            mid.Controls.Add(Btn("ENVIAR SIN COSTO (fee 0)", OnSendFree));

            var panel = new Panel { Dock = DockStyle.Fill };
            panel.Controls.Add(_txtOut);
            Controls.Add(panel);
            Controls.Add(mid);
            Controls.Add(top);

            Log("Listo. Reglas de oro: 100% de las ganancias tuyas; retiro privado sin KYC; envíos sin costo.");
            OnResumen(this, EventArgs.Empty);
        }
        catch (Exception ex) { MessageBox.Show("error: " + ex.Message); }
    }

    private static Label Lbl(string t) => new() { Text = t, AutoSize = true, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(8, 8, 0, 0) };

    private Button Btn(string t, EventHandler h)
    {
        var b = new Button { Text = t, AutoSize = true, Padding = new Padding(6) };
        b.Click += h;
        return b;
    }

    private void Log(string s) => _txtOut.AppendText(s + Environment.NewLine);

    private string User => string.IsNullOrWhiteSpace(_txtUser.Text) ? "win-user" : _txtUser.Text.Trim();

    private void OnResumen(object? s, EventArgs e)
    {
        try
        {
            Log(_svc.Dashboard.Resumen(User, _svc.Wallet, _svc.Withdrawals, _svc.Holdings));
            Log($"Saldo: {_svc.Wallet.BalanceOf(User)} USD | Tesorería: {_svc.Treasury.BalanceOf("treasury")} USD");
        }
        catch (Exception ex) { Log("error: " + ex.Message); }
    }

    private void OnAdDemo(object? s, EventArgs e)
    {
        try
        {
            var usd = _svc.Ads.GrantIfAllowed(ShellFarming.Core.Ads.AdNetwork.MetaAds, "medium");
            if (usd > 0m)
            {
                _svc.Wallet.Credit(User, usd);
                _svc.Ledger.Append(User, "ad", usd, "MetaAds medium -> 100% usuario");
            }
            Log($"Ad demo: +{usd} USD (100% tuyo). Saldo: {_svc.Wallet.BalanceOf(User)} USD");
            OnResumen(s, e);
        }
        catch (Exception ex) { Log("error: " + ex.Message); }
    }

    private void OnWithdraw(object? s, EventArgs e)
    {
        try
        {
            if (!decimal.TryParse(_txtAmount.Text, out var gross)) { Log("Monto inválido"); return; }
            var r = _svc.WithdrawPrivately(User, gross, _cmbMethod.Text, _txtAddress.Text.Trim());
            Log(r.msg);
            OnResumen(s, e);
        }
        catch (Exception ex) { Log("error: " + ex.Message); }
    }

    private void OnHold(object? s, EventArgs e)
    {
        try
        {
            if (!decimal.TryParse(_txtAmount.Text, out var amount)) { Log("Monto inválido"); return; }
            var r = _svc.Hold(User, _cmbAsset.Text, amount);
            Log(r.msg);
            OnResumen(s, e);
        }
        catch (Exception ex) { Log("error: " + ex.Message); }
    }

    private void OnSendFree(object? s, EventArgs e)
    {
        try
        {
            if (!decimal.TryParse(_txtAmount.Text, out var amount)) { Log("Monto inválido"); return; }
            var r = _svc.SendFree(User, _txtTo.Text.Trim(), _cmbAsset.Text, amount);
            Log(r.msg);
        }
        catch (Exception ex) { Log("error: " + ex.Message); }
    }

    private void OnFirma(object? s, EventArgs e)
    {
        try
        {
            var ok = _svc.Agreements.DeclareSerio(User, _txtFirma.Text);
            if (ok) _svc.Agreements.Sign(User, CommunityAgreementService.CurrentVersion);
            Log(ok ? "Declaración gente seria v1.0 OK" : "Escribí SERIO");
        }
        catch (Exception ex) { Log("error: " + ex.Message); }
    }

    private void OnVerify(object? s, EventArgs e)
    {
        try { Log("Ledger VerifyChain: " + (_svc.Ledger.VerifyChain() ? "OK" : "ROTO")); }
        catch (Exception ex) { Log("error: " + ex.Message); }
    }
}
