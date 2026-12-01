using Microsoft.EntityFrameworkCore;
using PersonalTradingBot.Application.Interfaces;
using PersonalTradingBot.Domain.Entities;
using PersonalTradingBot.Infrastructure.Persistence;

namespace PersonalTradingBot.Infrastructure.Persistence.Repositories;

public class InstrumentRepository : IInstrumentRepository
{
    private readonly TradingDbContext _context;

    public InstrumentRepository(TradingDbContext context)
    {
        _context = context;
    }

    public async Task<Instrument?> GetBySymbolAsync(
        string symbol,
        CancellationToken cancellationToken = default)
    {
        return await _context.Instruments
            .FirstOrDefaultAsync(
                x => x.Symbol == symbol,
                cancellationToken);
    }

    public async Task<IReadOnlyList<Instrument>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Instruments
            .OrderBy(x => x.Symbol)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        Instrument instrument,
        CancellationToken cancellationToken = default)
    {
        await _context.Instruments.AddAsync(
            instrument,
            cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);
    }
}