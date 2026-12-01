using PersonalTradingBot.Application.Interfaces;
using PersonalTradingBot.Domain.Entities;

namespace PersonalTradingBot.Tests.Backtesting;

public class FakePriceBarRepository : IPriceBarRepository
{
    private readonly IReadOnlyList<PriceBar> _priceBars;

    public FakePriceBarRepository(
        IReadOnlyList<PriceBar> priceBars)
    {
        _priceBars = priceBars;
    }

    public Task<IReadOnlyList<PriceBar>> GetByInstrumentAsync(
        Guid instrumentId,
        DateOnly from,
        DateOnly to,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<PriceBar> result = _priceBars
            .Where(x =>
                x.InstrumentId == instrumentId &&
                x.Date >= from &&
                x.Date <= to)
            .OrderBy(x => x.Date)
            .ToList();

        return Task.FromResult(result);
    }

    public Task SaveAsync(
        IReadOnlyList<PriceBar> priceBars,
        CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<DateOnly?> GetLatestDateAsync(
        Guid instrumentId,
        CancellationToken cancellationToken = default)
    {
        var date = _priceBars
            .Where(x => x.InstrumentId == instrumentId)
            .Select(x => (DateOnly?)x.Date)
            .Max();

        return Task.FromResult(date);
    }

    public Task<DateOnly?> GetEarliestDateAsync(
        Guid instrumentId,
        CancellationToken cancellationToken = default)
    {
        var date = _priceBars
            .Where(x => x.InstrumentId == instrumentId)
            .Select(x => (DateOnly?)x.Date)
            .Min();

        return Task.FromResult(date);
    }
}