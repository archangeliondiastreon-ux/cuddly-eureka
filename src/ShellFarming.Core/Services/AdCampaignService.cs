using ShellFarming.Core.Ads;
using ShellFarming.Core.Wallet;

namespace ShellFarming.Core.Services;

/// Campanas de ads de 1 a 12h. Requieren acuerdo v1.0 firmado.
/// Los ingresos van 100% al usuario.
public class AdCampaignService
{
    private readonly CommunityAgreementService _agreements;
    private readonly WalletService _wallet;

    public AdCampaignService(CommunityAgreementService agreements, WalletService wallet)
    {
        _agreements = agreements;
        _wallet = wallet;
    }

    public (bool ok, string msg) Start(string userId, int hours, AdNetwork network, string quality, AdRevenueService ads)
    {
        try
        {
            if (hours < 1 || hours > 12) return (false, "duracion valida: 1 a 12h");
            if (!_agreements.HasAgreement(userId, CommunityAgreementService.CurrentVersion))
                return (false, "requiere acuerdo v1.0 firmado");
            var revenue = ads.GrantIfAllowed(network, quality);
            _wallet.Credit(userId, revenue); // 100% al usuario
            return (true, $"campana {hours}h activa | +{revenue} USD (100% usuario)");
        }
        catch (Exception ex) { return (false, "error: " + ex.Message); }
    }
}
