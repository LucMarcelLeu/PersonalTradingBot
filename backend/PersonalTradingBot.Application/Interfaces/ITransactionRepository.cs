using PersonalTradingBot.Application.DTOs;
using PersonalTradingBot.Domain.Entities;

namespace PersonalTradingBot.Application.Interfaces;

public interface ITransactionRepository
{
    Task<List<Transaction>> GetAllAsync(CancellationToken cancellationToken);

    Task AddAsync(Transaction transaction, CancellationToken cancellationToken);

    Task<decimal> GetRealizedProfitLossAsync(CancellationToken cancellationToken = default);

    Task<List<TransactionDto>> GetAllWithInstrumentAsync(CancellationToken cancellationToken);
}