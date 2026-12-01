using Microsoft.EntityFrameworkCore;
using PersonalTradingBot.Application.Interfaces;
using PersonalTradingBot.Domain.Entities;

namespace PersonalTradingBot.Infrastructure.Persistence.Repositories;

public class PositionRepository : IPositionRepository
{
    private readonly TradingDbContext _context;

    public PositionRepository(TradingDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Position>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Positions
            .AsNoTracking()
            .OrderByDescending(x => x.PurchaseDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<Position?> GetByInstrumentIdAsync(
        Guid instrumentId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Positions
            .FirstOrDefaultAsync(
                x => x.InstrumentId == instrumentId,
                cancellationToken);
    }

    public async Task<Position?> GetByIdAsync(
        Guid positionId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Positions
            .FirstOrDefaultAsync(
                x => x.Id == positionId,
                cancellationToken);
    }

    public async Task AddAsync(
        Position position,
        CancellationToken cancellationToken = default)
    {
        await _context.Positions.AddAsync(
            position,
            cancellationToken);
    }

    public async Task<bool> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var position = await _context.Positions
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);

        if (position is null)
            return false;

        _context.Positions.Remove(position);

        return true;
    }

    public Task UpdateAsync(
        Position position,
        CancellationToken cancellationToken = default)
    {
        _context.Positions.Update(position);
        return Task.CompletedTask;
    }

    public async Task<decimal> GetUnrealizedProfitLossAsync(
        CancellationToken cancellationToken = default)
    {
        var positions = await _context.Positions
            .ToListAsync(cancellationToken);

        decimal total = 0m;

        foreach (var position in positions)
        {
            var latestPrice = await _context.PriceBars
                .Where(x => x.InstrumentId == position.InstrumentId)
                .OrderByDescending(x => x.Date)
                .Select(x => (decimal?)x.Close)
                .FirstOrDefaultAsync(cancellationToken);

            if (latestPrice.HasValue)
            {
                total += position.Quantity * (latestPrice.Value - position.EntryPrice)
                         - position.Fees;
            }
        }

        return total;
    }
}