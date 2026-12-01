using PersonalTradingBot.Application.Interfaces;
using PersonalTradingBot.Domain.Entities;

namespace PersonalTradingBot.Application.Services;

public class TradingAccountService
{
    private readonly ITradingAccountRepository _repository;

    public TradingAccountService(ITradingAccountRepository repository)
    {
        _repository = repository;
    }

    public async Task<TradingAccount> GetOrCreateDefaultAsync(
        CancellationToken cancellationToken = default)
    {
        var account = await _repository.GetDefaultAsync(cancellationToken);

        if (account is not null)
            return account;

        account = new TradingAccount(
            "Mein Trading-Konto",
            "USD",
            10_000m);

        await _repository.AddAsync(account, cancellationToken);

        return account;
    }
}