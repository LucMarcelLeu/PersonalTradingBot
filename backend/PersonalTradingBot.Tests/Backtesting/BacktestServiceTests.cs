using PersonalTradingBot.Application.Backtesting;
using PersonalTradingBot.Application.Configuration;
using PersonalTradingBot.Application.Strategies;

namespace PersonalTradingBot.Tests.Backtesting;

public class BacktestServiceTests
{
    [Fact]
    public async Task RunAsync_WithoutPriceData_ThrowsInvalidOperationException()
    {
        // Arrange
        var repository = new FakePriceBarRepository(
            Array.Empty<PersonalTradingBot.Domain.Entities.PriceBar>());

        var configuration = new TradingConfiguration();

        var strategy = new TrendPullbackStrategy();

        var service = new BacktestService(
            repository,
            configuration,
            strategy);

        var instrumentId = Guid.NewGuid();

        // Act
        var action = () => service.RunAsync(
            instrumentId,
            new DateOnly(2025, 1, 1),
            new DateOnly(2025, 12, 31));

        // Assert
        await Assert.ThrowsAsync<InvalidOperationException>(action);
    }

    [Fact]
    public async Task RunAsync_WithInvalidDateRange_ThrowsArgumentException()
    {
        // Arrange
        var repository = new FakePriceBarRepository(
            Array.Empty<PersonalTradingBot.Domain.Entities.PriceBar>());

        var configuration = new TradingConfiguration();
        var strategy = new TrendPullbackStrategy();

        var service = new BacktestService(
            repository,
            configuration,
            strategy);

        var instrumentId = Guid.NewGuid();

        // Act
        var action = () => service.RunAsync(
            instrumentId,
            new DateOnly(2025, 12, 31),
            new DateOnly(2025, 1, 1));

        // Assert
        await Assert.ThrowsAsync<ArgumentException>(action);
    }

    [Fact]
    public async Task RunAsync_WithValidPriceData_ReturnsBacktestResult()
    {
        // Arrange
        var instrumentId = Guid.NewGuid();

        var priceBars = CreatePriceBars(instrumentId, 300);

        var repository = new FakePriceBarRepository(priceBars);
        var configuration = new TradingConfiguration();
        var strategy = new TrendPullbackStrategy();

        var service = new BacktestService(
            repository,
            configuration,
            strategy);

        var startDate = priceBars[220].Date;
        var endDate = priceBars[^1].Date;

        // Act
        var result = await service.RunAsync(
            instrumentId,
            startDate,
            endDate);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(instrumentId, result.InstrumentId);
        Assert.Equal(startDate, result.StartDate);
        Assert.Equal(endDate, result.EndDate);
        Assert.Equal(10000m, result.InitialCapital);
        Assert.Equal(10000m, result.FinalCapital);
        Assert.Equal(0, result.TotalTrades);
        Assert.Equal(0, result.WinningTrades);
        Assert.Equal(0, result.LosingTrades);
        Assert.Equal(0m, result.TotalReturnPercent);
        Assert.Equal(0m, result.MaxDrawdownPercent);
    }

    [Fact]
    public async Task RunAsync_WithoutPriceDataInRequestedPeriod_ThrowsInvalidOperationException()
    {
        // Arrange
        var instrumentId = Guid.NewGuid();

        var priceBars = CreatePriceBars(instrumentId, 10);

        var repository = new FakePriceBarRepository(priceBars);
        var configuration = new TradingConfiguration();
        var strategy = new TrendPullbackStrategy();

        var service = new BacktestService(
            repository,
            configuration,
            strategy);

        // Act
        var action = () => service.RunAsync(
            instrumentId,
            new DateOnly(2025, 1, 1),
            new DateOnly(2025, 12, 31));

        // Assert
        await Assert.ThrowsAsync<InvalidOperationException>(action);
    }

    private static List<PersonalTradingBot.Domain.Entities.PriceBar>
    CreatePriceBars(Guid instrumentId, int count)
    {
        var priceBars =
            new List<PersonalTradingBot.Domain.Entities.PriceBar>();

        var startDate = new DateOnly(2024, 1, 1);
        var dayOffset = 0;

        while (priceBars.Count < count)
        {
            var date = startDate.AddDays(dayOffset);
            dayOffset++;

            // Skip weekends.
            if (date.DayOfWeek is DayOfWeek.Saturday
                or DayOfWeek.Sunday)
            {
                continue;
            }

            var close = 100m + (priceBars.Count * 0.1m);

            priceBars.Add(new PersonalTradingBot.Domain.Entities.PriceBar(
                instrumentId,
                date,
                close,
                close + 1m,
                close - 1m,
                close,
                close,
                100000));
        }

        return priceBars;
    }
}