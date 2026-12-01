using Microsoft.AspNetCore.Mvc;
using PersonalTradingBot.Api.DTOs;
using PersonalTradingBot.Application.Interfaces;
using PersonalTradingBot.Domain.Entities;

namespace PersonalTradingBot.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PortfolioController : ControllerBase
{
    private readonly IPositionRepository _positionRepository;
    private readonly IInstrumentRepository _instrumentRepository;
    private readonly IPriceBarRepository _priceBarRepository;
    private readonly ITradingUnitOfWork _unitOfWork;
    private readonly ITradingAccountRepository _accountRepository;
    private readonly ITransactionRepository _transactionRepository;

    public PortfolioController(
        IPositionRepository positionRepository,
        IInstrumentRepository instrumentRepository,
        IPriceBarRepository priceBarRepository,
        ITradingUnitOfWork unitOfWork,
        ITradingAccountRepository accountRepository,
        ITransactionRepository transactionRepository)
    {
        _positionRepository = positionRepository;
        _instrumentRepository = instrumentRepository;
        _priceBarRepository = priceBarRepository;
        _unitOfWork = unitOfWork;
        _accountRepository = accountRepository;
        _transactionRepository = transactionRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetPortfolio(
        CancellationToken cancellationToken)
    {
        var positions = await _positionRepository.GetAllAsync(
            cancellationToken);

        var instruments = await _instrumentRepository.GetAllAsync(
            cancellationToken);

        var instrumentsById = instruments.ToDictionary(x => x.Id);

        var result = new List<PortfolioPositionResponse>();

        var latestPrices = new Dictionary<Guid, (decimal Price, DateOnly Date)?>();

        foreach (var position in positions)
        {
            if (!instrumentsById.TryGetValue(
                position.InstrumentId,
                out var instrument))
            {
                continue;
            }

            if (!latestPrices.ContainsKey(instrument.Id))
            {
                var latestDate = await _priceBarRepository.GetLatestDateAsync(
                    instrument.Id,
                    cancellationToken);

                if (latestDate.HasValue)
                {
                    var priceBars = await _priceBarRepository.GetByInstrumentAsync(
                        instrument.Id,
                        latestDate.Value,
                        latestDate.Value,
                        cancellationToken);

                    var latestBar = priceBars.FirstOrDefault();

                    latestPrices[instrument.Id] = latestBar is null
                        ? null
                        : (latestBar.Close, latestBar.Date);
                }
                else
                {
                    latestPrices[instrument.Id] = null;
                }
            }

            var costBasis =
                position.Quantity * position.EntryPrice + position.Fees;

            var latestPrice = latestPrices[instrument.Id];

            decimal? marketValue = latestPrice.HasValue
                ? position.Quantity * latestPrice.Value.Price
                : null;

            decimal? profitLoss = marketValue.HasValue
                ? marketValue.Value - costBasis
                : null;

            decimal? returnPercent = profitLoss.HasValue && costBasis > 0
                ? profitLoss.Value / costBasis * 100
                : null;

            result.Add(new PortfolioPositionResponse
            {
                PositionId = position.Id,
                InstrumentId = instrument.Id,
                Symbol = instrument.Symbol,
                Name = instrument.Name,
                Currency = instrument.Currency,
                Quantity = position.Quantity,
                EntryPrice = position.EntryPrice,
                PurchaseDate = position.PurchaseDate,
                Fees = position.Fees,
                CostBasis = costBasis,
                CurrentPrice = latestPrice?.Price,
                LatestPriceDate = latestPrice?.Date,
                MarketValue = marketValue,
                UnrealizedProfitLoss = profitLoss,
                ReturnPercent = returnPercent
            });
        }

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreatePosition(
     CreatePositionRequest request,
     CancellationToken cancellationToken)
    {
        var instruments = await _instrumentRepository.GetAllAsync(
            cancellationToken);

        if (!instruments.Any(x => x.Id == request.InstrumentId))
            return NotFound("Instrument not found.");

        var totalCost = request.Quantity * request.EntryPrice + request.Fees;

        await _unitOfWork.ExecuteAsync(async () =>
        {
            var account = await _accountRepository.GetDefaultAsync(
                cancellationToken);

            if (account is null)
                throw new InvalidOperationException("Trading account not found.");

            account.ApplyBuy(totalCost);

            var position = new Position(
                request.InstrumentId,
                request.Quantity,
                request.EntryPrice,
                request.PurchaseDate,
                request.Fees);

            await _positionRepository.AddAsync(
                position,
                cancellationToken);

            var transaction = new Transaction(
                request.InstrumentId,
                position.Id,
                TransactionType.Buy,
                request.Quantity,
                request.EntryPrice,
                request.Fees,
                request.PurchaseDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc));

            await _transactionRepository.AddAsync(
                transaction,
                cancellationToken);
        }, cancellationToken);

        return Ok();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeletePosition(
        Guid id,
        CancellationToken cancellationToken)
    {
        var deleted = false;

        await _unitOfWork.ExecuteAsync(async () =>
        {
            deleted = await _positionRepository.DeleteAsync(
                id,
                cancellationToken);
        }, cancellationToken);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}