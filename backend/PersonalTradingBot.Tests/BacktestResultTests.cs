using PersonalTradingBot.Domain.Entities.Backtesting;

namespace PersonalTradingBot.Tests;

public class BacktestResultTests
{
    [Fact]
    public void Constructor_InitializesBacktestResult()
    {
        var result = new BacktestResult(
            Guid.NewGuid(),
            new DateOnly(2021, 11, 19),
            new DateOnly(2026, 11, 19),
            10000m);

        Assert.Equal(10000m, result.InitialCapital);
        Assert.Equal(10000m, result.FinalCapital);
        Assert.Equal(0m, result.TotalReturnPercent);
    }

    [Fact]
    public void SetResults_CalculatesTotalReturnCorrectly()
    {
        var result = new BacktestResult(
            Guid.NewGuid(),
            new DateOnly(2021, 11, 19),
            new DateOnly(2026, 11, 19),
            10000m);

        result.SetResults(
            finalCapital: 12000m,
            totalTrades: 10,
            winningTrades: 6,
            losingTrades: 4,
            breakEvenTrades: 0,
            maxDrawdownPercent: 8m);

        Assert.Equal(12000m, result.FinalCapital);
        Assert.Equal(10, result.TotalTrades);
        Assert.Equal(6, result.WinningTrades);
        Assert.Equal(4, result.LosingTrades);
        Assert.Equal(20m, result.TotalReturnPercent);
        Assert.Equal(8m, result.MaxDrawdownPercent);
    }

    [Fact]
    public void SetResults_ThrowsWhenTradeCountsDoNotMatch()
    {
        var result = new BacktestResult(
            Guid.NewGuid(),
            new DateOnly(2021, 11, 19),
            new DateOnly(2026, 11, 19),
            10000m);

        Assert.Throws<ArgumentException>(() =>
            result.SetResults(
                11000m,
                10,
                6,
                3,
                0,
                5m));
    }

    [Fact]
    public void SetResults_WithBreakEvenTrades_StoresBreakEvenCount()
    {
        var instrumentId = Guid.NewGuid();

        var result = new BacktestResult(
            instrumentId,
            new DateOnly(2024, 1, 1),
            new DateOnly(2024, 12, 31),
            10000m);

        result.SetResults(
            10000m,
            3,
            1,
            1,
            1,
            5m);

        Assert.Equal(3, result.TotalTrades);
        Assert.Equal(1, result.WinningTrades);
        Assert.Equal(1, result.LosingTrades);
        Assert.Equal(1, result.BreakEvenTrades);
    }
}