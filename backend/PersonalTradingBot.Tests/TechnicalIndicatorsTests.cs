using PersonalTradingBot.Application.Indicators;
using PersonalTradingBot.Domain.Entities;

namespace PersonalTradingBot.Tests;

public class TechnicalIndicatorsTests
{
    [Fact]
    public void CalculateSma_WithThreePrices_ReturnsCorrectAverage()
    {
        // Arrange
        var instrumentId = Guid.NewGuid();

        var priceBars = new List<PriceBar>
        {
            new(instrumentId, new DateOnly(2026, 11, 16),
                100, 100, 100, 100, 100, 1000),

            new(instrumentId, new DateOnly(2026, 11, 17),
                110, 110, 110, 110, 110, 1000),

            new(instrumentId, new DateOnly(2026, 11, 18),
                120, 120, 120, 120, 120, 1000)
        };

        // Act
        var result = TechnicalIndicators.CalculateSma(
            priceBars, 3);

        // Assert
        Assert.Equal(110m, result);
    }


    [Fact]
    public void CalculateSma_WithInsufficientPrices_ReturnsNull()
    {
        // Arrange
        var instrumentId = Guid.NewGuid();

        var priceBars = new List<PriceBar>
    {
        new(instrumentId, new DateOnly(2026, 11, 17),
            100, 100, 100, 100, 100, 1000),

        new(instrumentId, new DateOnly(2026, 11, 18),
            110, 110, 110, 110, 110, 1000)
    };

        // Act
        var result = TechnicalIndicators.CalculateSma(
            priceBars, 3);

        // Assert
        Assert.Null(result);
    }


    [Fact]
    public void CalculateRsi_WithOnlyGains_Returns100()
    {
        // Arrange
        var instrumentId = Guid.NewGuid();

        var priceBars = Enumerable.Range(0, 15)
            .Select(i =>
            {
                var price = 100m + i;

                return new PriceBar(
                    instrumentId,
                    new DateOnly(2026, 10, 1).AddDays(i),
                    price,
                    price,
                    price,
                    price,
                    price,
                    1000);
            })
            .ToList();

        // Act
        var result = TechnicalIndicators.CalculateRsi(
            priceBars, 14);

        // Assert
        Assert.Equal(100m, result);
    }

    [Fact]
    public void CalculateRsi_WithOnlyLosses_ReturnsZero()
    {
        // Arrange
        var instrumentId = Guid.NewGuid();

        var priceBars = Enumerable.Range(0, 15)
            .Select(i =>
            {
                var price = 115m - i;

                return new PriceBar(
                    instrumentId,
                    new DateOnly(2026, 10, 1).AddDays(i),
                    price,
                    price,
                    price,
                    price,
                    price,
                    1000);
            })
            .ToList();

        // Act
        var result = TechnicalIndicators.CalculateRsi(
            priceBars, 14);

        // Assert
        Assert.Equal(0m, result);
    }


    [Fact]
    public void CalculateAtr_WithConstantTrueRange_ReturnsCorrectAverage()
    {
        // Arrange
        var instrumentId = Guid.NewGuid();

        var priceBars = Enumerable.Range(0, 15)
            .Select(i =>
            {
                return new PriceBar(
                    instrumentId,
                    new DateOnly(2026, 10, 1).AddDays(i),
                    100,
                    105,
                    95,
                    100,
                    100,
                    1000);
            })
            .ToList();

        // Act
        var result = TechnicalIndicators.CalculateAtr(
            priceBars, 14);

        // Assert
        Assert.Equal(10m, result);
    }

    [Fact]
    public void CalculateRsi_WithMixedPriceChanges_UsesWilderSmoothing()
    {
        // Arrange
        var instrumentId = Guid.NewGuid();

        decimal[] prices = [10m, 11m, 10m, 12m, 11m];

        var priceBars = prices
            .Select((price, i) => new PriceBar(
                instrumentId,
                new DateOnly(2026, 10, 1).AddDays(i),
                price,
                price,
                price,
                price,
                price,
                1000))
            .ToList();

        // Act
        var result = TechnicalIndicators.CalculateRsi(
            priceBars, 3);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(54.545454545454545m, result.Value, 12);
    }

    [Fact]
    public void CalculateAtr_WithChangingTrueRange_UsesWilderSmoothing()
    {
        // Arrange
        var instrumentId = Guid.NewGuid();

        var priceBars = new List<PriceBar>
    {
        new(instrumentId, new DateOnly(2026, 10, 1),
            10, 10, 10, 10, 10, 1000),

        new(instrumentId, new DateOnly(2026, 10, 2),
            10, 12, 9, 11, 11, 1000),

        new(instrumentId, new DateOnly(2026, 10, 3),
            12, 14, 10, 12, 12, 1000),

        new(instrumentId, new DateOnly(2026, 10, 4),
            12, 13, 11, 12, 12, 1000)
    };

        // Act
        var result = TechnicalIndicators.CalculateAtr(
            priceBars, 2);

        // Assert
        Assert.Equal(2.75m, result);
    }

}