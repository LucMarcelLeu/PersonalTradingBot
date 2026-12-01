using PersonalTradingBot.Application.Strategies;

namespace PersonalTradingBot.Tests;

public class TrendPullbackStrategyTests
{
    private readonly TrendPullbackStrategy _strategy = new();

    [Fact]
    public void IsEntrySignal_ReturnsTrue_WhenRsiCrossesAbove40AfterPullback()
    {
        var result = _strategy.IsEntrySignal(
            previousRsi: 38m,
            currentRsi: 42m,
            pullbackDetected: true);

        Assert.True(result);
    }

    [Fact]
    public void IsEntrySignal_ReturnsFalse_WhenNoPullbackWasDetected()
    {
        var result = _strategy.IsEntrySignal(
            previousRsi: 38m,
            currentRsi: 42m,
            pullbackDetected: false);

        Assert.False(result);
    }

    [Fact]
    public void IsEntrySignal_ReturnsFalse_WhenRsiDoesNotCrossAbove40()
    {
        var result = _strategy.IsEntrySignal(
            previousRsi: 39m,
            currentRsi: 40m,
            pullbackDetected: true);

        Assert.False(result);
    }

    [Fact]
    public void CalculatePositionSize_ReturnsCorrectNumberOfShares()
    {
        var result = _strategy.CalculatePositionSize(
            riskAmount: 50m,
            entryPrice: 100m,
            stopLoss: 90m);

        Assert.Equal(5m, result);
    }

    [Fact]
    public void CalculatePositionSize_RoundsDownToWholeShares()
    {
        var result = _strategy.CalculatePositionSize(
            riskAmount: 50m,
            entryPrice: 100m,
            stopLoss: 85m);

        Assert.Equal(3m, result);
    }

    [Fact]
    public void CalculatePositionSize_ThrowsWhenStopLossIsAboveEntryPrice()
    {
        Assert.Throws<ArgumentException>(() =>
            _strategy.CalculatePositionSize(
                riskAmount: 50m,
                entryPrice: 100m,
                stopLoss: 105m));
    }
}