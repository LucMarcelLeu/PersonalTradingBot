using PersonalTradingBot.Application.Configuration;
using PersonalTradingBot.Application.Interfaces;

namespace PersonalTradingBot.Application.Backtesting;

public class BuyAndHoldBacktestService
{
    private readonly IPriceBarRepository _priceBarRepository;
    private readonly TradingConfiguration _configuration;

    public BuyAndHoldBacktestService(
        IPriceBarRepository priceBarRepository,
        TradingConfiguration configuration)
    {
        _priceBarRepository = priceBarRepository;
        _configuration = configuration;
    }

    public async Task<(decimal FinalCapital, decimal MaxDrawdownPercent)> RunAsync(
        Guid instrumentId,
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken cancellationToken = default)
    {
        if (startDate >= endDate)
            throw new ArgumentException(
                "Start date must be before end date.");

        var priceBars = await _priceBarRepository.GetByInstrumentAsync(
            instrumentId,
            startDate,
            endDate,
            cancellationToken);

        var orderedBars = priceBars
            .Where(x => x.Date >= startDate && x.Date <= endDate)
            .OrderBy(x => x.Date)
            .ToList();

        if (orderedBars.Count < 2)
            throw new InvalidOperationException(
                "Not enough price data for backtesting.");

        var firstPrice = orderedBars[0].AdjustedClose;
        var lastPrice = orderedBars[^1].AdjustedClose;

        var quantity = decimal.Floor(
            _configuration.InitialCapital / firstPrice);

        var investedCapital = quantity * firstPrice;
        var remainingCash =
            _configuration.InitialCapital - investedCapital;

        decimal peakValue = 0m;
        decimal maxDrawdownPercent = 0m;

        foreach (var bar in orderedBars)
        {
            var portfolioValue =
                remainingCash + quantity * bar.AdjustedClose;

            if (portfolioValue > peakValue)
                peakValue = portfolioValue;

            var drawdown =
                (peakValue - portfolioValue) / peakValue * 100m;

            if (drawdown > maxDrawdownPercent)
                maxDrawdownPercent = drawdown;
        }

        var finalCapital =
            remainingCash + quantity * lastPrice;

        return (finalCapital, maxDrawdownPercent);
    }
}