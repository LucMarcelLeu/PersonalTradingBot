using Microsoft.EntityFrameworkCore;
using PersonalTradingBot.Application.Interfaces;
using PersonalTradingBot.Domain.Entities;
using PersonalTradingBot.Infrastructure.Persistence;

namespace PersonalTradingBot.Infrastructure.Persistence.Repositories;

public class PriceBarRepository : IPriceBarRepository
{
    private readonly TradingDbContext _context;

    public PriceBarRepository(TradingDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<PriceBar>> GetByInstrumentAsync(
        Guid instrumentId,
        DateOnly from,
        DateOnly to,
        CancellationToken cancellationToken = default)
    {
        return await _context.PriceBars
            .AsNoTracking()
            .Where(x =>
                x.InstrumentId == instrumentId &&
                x.Date >= from &&
                x.Date <= to)
            .OrderBy(x => x.Date)
            .ToListAsync(cancellationToken);
    }

    public async Task SaveAsync(
        IReadOnlyList<PriceBar> priceBars,
        CancellationToken cancellationToken = default)
    {
        if (priceBars.Count == 0)
            return;

        var instrumentId = priceBars.First().InstrumentId;

        var from = priceBars.Min(x => x.Date);
        var to = priceBars.Max(x => x.Date);

        var existingBars = await _context.PriceBars
            .Where(x =>
                x.InstrumentId == instrumentId &&
                x.Date >= from &&
                x.Date <= to)
            .ToListAsync(cancellationToken);

        var existingByDate = existingBars.ToDictionary(x => x.Date);

        foreach (var priceBar in priceBars)
        {
            if (existingByDate.TryGetValue(priceBar.Date, out var existing))
            {
                existing.UpdatePrices(
                    priceBar.Open,
                    priceBar.High,
                    priceBar.Low,
                    priceBar.Close,
                    priceBar.AdjustedClose,
                    priceBar.Volume);
            }
            else
            {
                await _context.PriceBars.AddAsync(
                    priceBar,
                    cancellationToken);
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<DateOnly?> GetLatestDateAsync(
        Guid instrumentId,
        CancellationToken cancellationToken = default)
    {
        return await _context.PriceBars
            .Where(x => x.InstrumentId == instrumentId)
            .MaxAsync(
                x => (DateOnly?)x.Date,
                cancellationToken);
    }
    public async Task<DateOnly?> GetEarliestDateAsync(
        Guid instrumentId,
        CancellationToken cancellationToken = default)
    {
        return await _context.PriceBars
            .Where(x => x.InstrumentId == instrumentId)
            .MinAsync(
                x => (DateOnly?)x.Date,
                cancellationToken);
    }
}