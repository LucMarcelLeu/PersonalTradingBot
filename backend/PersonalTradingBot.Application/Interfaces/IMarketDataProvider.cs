using PersonalTradingBot.Domain.Entities;

namespace PersonalTradingBot.Application.Interfaces;

public interface IMarketDataProvider
{
    Task<IReadOnlyList<PriceBar>> GetDailyPricesAsync(
        Instrument instrument,
        DateOnly from,
        DateOnly to,
        CancellationToken cancellationToken = default);
}