using PersonalTradingBot.Domain.Entities.Backtesting;

namespace PersonalTradingBot.Tests;

public class BacktestTradeTests
{
    [Fact]
    public void Constructor_CreatesOpenTrade()
    {
        var trade = new BacktestTrade(
            Guid.NewGuid(),
            new DateOnly(2026, 1, 5),
            100m,
            90m,
            5m);

        Assert.True(trade.IsOpen);
        Assert.Null(trade.ExitDate);
        Assert.Null(trade.ProfitLoss);
    }

    [Fact]
    public void Close_CalculatesProfitCorrectly()
    {
        var trade = new BacktestTrade(
            Guid.NewGuid(),
            new DateOnly(2026, 1, 5),
            100m,
            90m,
            5m);

        trade.Close(
            new DateOnly(2026, 1, 10),
            110m);

        Assert.False(trade.IsOpen);
        Assert.Equal(50m, trade.ProfitLoss);
    }

    [Fact]
    public void Close_CalculatesLossCorrectly()
    {
        var trade = new BacktestTrade(
            Guid.NewGuid(),
            new DateOnly(2026, 1, 5),
            100m,
            90m,
            5m);

        trade.Close(
            new DateOnly(2026, 1, 10),
            95m);

        Assert.Equal(-25m, trade.ProfitLoss);
    }

    [Fact]
    public void Close_ThrowsWhenTradeIsAlreadyClosed()
    {
        var trade = new BacktestTrade(
            Guid.NewGuid(),
            new DateOnly(2026, 1, 5),
            100m,
            90m,
            5m);

        trade.Close(
            new DateOnly(2026, 1, 10),
            110m);

        Assert.Throws<InvalidOperationException>(() =>
            trade.Close(
                new DateOnly(2026, 1, 11),
                115m));
    }
}