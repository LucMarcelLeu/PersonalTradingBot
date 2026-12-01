using PersonalTradingBot.Domain.Entities;

namespace PersonalTradingBot.Application.Interfaces;

public interface ITradingAccountRepository
{
    Task<TradingAccount?> GetDefaultAsync(
        CancellationToken cancellationToken);

    Task AddAsync(
        TradingAccount account,
        CancellationToken cancellationToken);
}