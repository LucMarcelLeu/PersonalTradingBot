using PersonalTradingBot.Domain.Entities;

namespace PersonalTradingBot.Application.Interfaces;

public interface IPriceBarRepository
{
    Task<IReadOnlyList<PriceBar>> GetByInstrumentAsync(
        Guid instrumentId,
        DateOnly from,
        DateOnly to,
        CancellationToken cancellationToken = default);

    Task SaveAsync(
        IReadOnlyList<PriceBar> priceBars,
        CancellationToken cancellationToken = default);

    Task<DateOnly?> GetLatestDateAsync(
        Guid instrumentId,
        CancellationToken cancellationToken = default);

    Task<DateOnly?> GetEarliestDateAsync(
        Guid instrumentId,
        CancellationToken cancellationToken = default);
}