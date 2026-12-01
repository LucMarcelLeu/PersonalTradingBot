using Microsoft.EntityFrameworkCore;
using PersonalTradingBot.Application.Interfaces;

namespace PersonalTradingBot.Infrastructure.Persistence;

public class TradingUnitOfWork : ITradingUnitOfWork
{
    private readonly TradingDbContext _context;

    public TradingUnitOfWork(TradingDbContext context)
    {
        _context = context;
    }

    public async Task ExecuteAsync(
        Func<Task> operation,
        CancellationToken cancellationToken = default)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        try
        {
            await operation();

            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}