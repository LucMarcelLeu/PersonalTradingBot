using Microsoft.EntityFrameworkCore;
using PersonalTradingBot.Application.DTOs;
using PersonalTradingBot.Application.Interfaces;
using PersonalTradingBot.Domain.Entities;

namespace PersonalTradingBot.Infrastructure.Persistence.Repositories;

public class TransactionRepository : ITransactionRepository
{
    private readonly TradingDbContext _context;
    private readonly ITradingAccountRepository _accountRepository;

    public TransactionRepository(
        TradingDbContext context,
        ITradingAccountRepository accountRepository)
    {
        _context = context;
        _accountRepository = accountRepository;
    }

    public async Task<List<Transaction>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        return await _context.Transactions
            .OrderByDescending(x => x.ExecutedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        Transaction transaction,
        CancellationToken cancellationToken)
    {
        await _context.Transactions.AddAsync(
            transaction,
            cancellationToken);
    }

    public async Task<decimal> GetRealizedProfitLossAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Transactions
            .Where(x => x.Type == TransactionType.Sell)
            .SumAsync(x => x.RealizedProfitLoss ?? 0m, cancellationToken);
    }

    public async Task<List<TransactionDto>> GetAllWithInstrumentAsync(
        CancellationToken cancellationToken)
    {
        var account = await _accountRepository.GetDefaultAsync(
            cancellationToken);

        if (account == null)
            return new List<TransactionDto>();

        var transactions = await (
            from transaction in _context.Transactions
            join instrument in _context.Instruments
                on transaction.InstrumentId equals instrument.Id
            orderby transaction.ExecutedAt
            select new TransactionDto
            {
                Id = transaction.Id,
                InstrumentId = transaction.InstrumentId,
                Symbol = instrument.Symbol,
                Name = instrument.Name,
                Type = (int)transaction.Type,
                Quantity = transaction.Quantity,
                Price = transaction.Price,
                Fees = transaction.Fees,
                RealizedProfitLoss = transaction.RealizedProfitLoss,
                ExecutedAt = transaction.ExecutedAt
            })
            .ToListAsync(cancellationToken);

        var cashBalance = account.InitialCapital;

        foreach (var transaction in transactions)
        {
            if (transaction.Type == (int)TransactionType.Buy)
            {
                cashBalance -= transaction.Quantity * transaction.Price
                               + transaction.Fees;
            }
            else
            {
                cashBalance += transaction.Quantity * transaction.Price
                               - transaction.Fees;
            }

            transaction.CashBalanceAfter = cashBalance;
        }

        return transactions
            .OrderByDescending(x => x.ExecutedAt)
            .ToList();
    }

}