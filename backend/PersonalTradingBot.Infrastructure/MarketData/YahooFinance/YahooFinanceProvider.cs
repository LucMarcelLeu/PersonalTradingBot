using PersonalTradingBot.Application.Interfaces;
using PersonalTradingBot.Domain.Entities;

namespace PersonalTradingBot.Infrastructure.MarketData.YahooFinance;

public class YahooFinanceProvider : IMarketDataProvider
{
    private readonly YahooFinanceProcessClient _client;

    public YahooFinanceProvider(YahooFinanceProcessClient client)
    {
        _client = client;
    }

    public async Task<IReadOnlyList<PriceBar>> GetDailyPricesAsync(
        Instrument instrument,
        DateOnly from,
        DateOnly to,
        CancellationToken cancellationToken = default)
    {
        var prices = await _client.GetDailyPricesAsync(
            instrument.Symbol,
            from,
            to,
            cancellationToken);

        return prices
            .Select(x => new PriceBar(
                instrument.Id,
                x.Date,
                x.Open,
                x.High,
                x.Low,
                x.Close,
                x.AdjustedClose,
                x.Volume))
            .ToList();
    }
}