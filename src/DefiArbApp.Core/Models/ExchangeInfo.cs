namespace DefiArbApp.Core.Models;

/// <summary>Exchangers centralizados que se integraran en la zona "Coming soon":
/// depositar/retirar fiat y crypto via sus APIs oficiales.</summary>
public class ExchangeInfo
{
    public string Name { get; set; } = "";
    public string Url { get; set; } = "";
    public string Description { get; set; } = "";
    public bool ComingSoon { get; set; } = true;

    public static List<ExchangeInfo> Defaults() => new()
    {
        new ExchangeInfo { Name = "Binance", Url = "https://www.binance.com", Description = "Depositos/retiros fiat y crypto via API oficial (con KYC)." },
        new ExchangeInfo { Name = "Bybit", Url = "https://www.bybit.com", Description = "API REST/WebSocket para mover fondos entre el bot y el CEX." },
        new ExchangeInfo { Name = "OKX", Url = "https://www.okx.com", Description = "Retiros on-chain y conversion fiat via API." },
        new ExchangeInfo { Name = "Coinbase", Url = "https://www.coinbase.com", Description = "Integracion con Coinbase Advanced API." },
        new ExchangeInfo { Name = "Kraken", Url = "https://www.kraken.com", Description = "API de Kraken para transferencias y conversion." }
    };
}
