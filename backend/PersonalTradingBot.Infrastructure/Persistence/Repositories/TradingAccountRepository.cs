using Microsoft.EntityFrameworkCore;
using PersonalTradingBot.Application.Interfaces;
using PersonalTradingBot.Domain.Entities;
using PersonalTradingBot.Infrastructure.Persistence;

namespace PersonalTradingBot.Infrastructure.Persistence.Repositories;

public class TradingAccountRepository : ITradingAccountRepository
{
    private readonly TradingDbContext _context;

    public TradingAccountRepository(TradingDbContext context)
    {
        _context = context;
    }

    public async Task<TradingAccount?> GetDefaultAsync(
        CancellationToken cancellationToken)
    {
        return await _context.TradingAccounts
            .OrderBy(x => x.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task AddAsync(
        TradingAccount account,
        CancellationToken cancellationToken)
    {
        await _context.TradingAccounts.AddAsync(
            account,
            cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);
    }
}