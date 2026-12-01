using PersonalTradingBot.Application.DTOs;
using PersonalTradingBot.Application.Interfaces;
using PersonalTradingBot.Domain.Entities;

namespace PersonalTradingBot.Application.Services;

public class TradingService
{
    private readonly ITradingAccountRepository _accountRepository;
    private readonly IPositionRepository _positionRepository;
    private readonly ITransactionRepository _transactionRepository;
    private readonly ITradingUnitOfWork _unitOfWork;

    public TradingService(
        ITradingAccountRepository accountRepository,
        IPositionRepository positionRepository,
        ITransactionRepository transactionRepository,
        ITradingUnitOfWork unitOfWork)
    {
        _accountRepository = accountRepository;
        _positionRepository = positionRepository;
        _transactionRepository = transactionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task BuyAsync(
        Guid instrumentId,
        decimal quantity,
        decimal price,
        decimal fees,
        DateOnly purchaseDate,
        CancellationToken cancellationToken = default)
    {
        var totalCost = quantity * price + fees;

        await _unitOfWork.ExecuteAsync(async () =>
        {
            var account = await _accountRepository.GetDefaultAsync(
                cancellationToken);

            if (account is null)
                throw new InvalidOperationException("Trading account not found.");

            account.ApplyBuy(totalCost);

            var position = await _positionRepository.GetByInstrumentIdAsync(
                instrumentId,
                cancellationToken);

            if (position is null)
            {
                position = new PersonalTradingBot.Domain.Entities.Position(
                    instrumentId,
                    quantity,
                    price,
                    purchaseDate,
                    fees);

                await _positionRepository.AddAsync(
                    position,
                    cancellationToken);
            }
            else
            {
                position.AddPurchase(quantity, price, fees);

                await _positionRepository.UpdateAsync(
                    position,
                    cancellationToken);
            }

            var transaction = new PersonalTradingBot.Domain.Entities.Transaction(
                instrumentId,
                position.Id,
                PersonalTradingBot.Domain.Entities.TransactionType.Buy,
                quantity,
                price,
                fees,
                DateTime.UtcNow);

            await _transactionRepository.AddAsync(
                transaction,
                cancellationToken);
        }, cancellationToken);
    }

    public async Task SellAsync(
        Guid positionId,
        decimal quantity,
        decimal price,
        decimal fees,
        CancellationToken cancellationToken = default)
    {
        var proceeds = quantity * price - fees;

        await _unitOfWork.ExecuteAsync(async () =>
        {
            var account = await _accountRepository.GetDefaultAsync(
                cancellationToken);

            if (account is null)
                throw new InvalidOperationException("Trading account not found.");

            var position = await _positionRepository.GetByIdAsync(
                positionId,
                cancellationToken);

            if (position is null)
                throw new InvalidOperationException("Position not found.");

            if (quantity > position.Quantity)
                throw new InvalidOperationException(
                    "Cannot sell more shares than currently held.");

            if (proceeds < 0)
                throw new InvalidOperationException(
                    "Fees cannot exceed the sale value.");

            account.ApplySell(proceeds);

            var allocatedPurchaseFees = position.Fees * (quantity / position.Quantity);

            var realizedProfitLoss =
                quantity * (price - position.EntryPrice)
                - allocatedPurchaseFees
                - fees;

            position.Reduce(quantity);

            if (position.Quantity == 0)
            {
                await _positionRepository.DeleteAsync(
                    position.Id,
                    cancellationToken);
            }
            else
            {
                await _positionRepository.UpdateAsync(
                    position,
                    cancellationToken);
            }

            var transaction = new PersonalTradingBot.Domain.Entities.Transaction(
                position.InstrumentId,
                position.Id,
                PersonalTradingBot.Domain.Entities.TransactionType.Sell,
                quantity,
                price,
                fees,
                DateTime.UtcNow);

            transaction.SetRealizedProfitLoss(realizedProfitLoss);

            await _transactionRepository.AddAsync(
                transaction,
                cancellationToken);

        }, cancellationToken);
    }

    public async Task<TradingSummary> GetSummaryAsync(
        CancellationToken cancellationToken = default)
    {
        var realizedProfitLoss =
            await _transactionRepository.GetRealizedProfitLossAsync(cancellationToken);

        var unrealizedProfitLoss =
            await _positionRepository.GetUnrealizedProfitLossAsync(cancellationToken);

        return new TradingSummary
        {
            RealizedProfitLoss = realizedProfitLoss,
            UnrealizedProfitLoss = unrealizedProfitLoss
        };
    }

    public async Task<List<TransactionDto>> GetTransactionsAsync(
        CancellationToken cancellationToken = default)
    {
        return await _transactionRepository
            .GetAllWithInstrumentAsync(cancellationToken);
    }
}