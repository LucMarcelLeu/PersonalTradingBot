using PersonalTradingBot.Domain.Entities;

namespace PersonalTradingBot.Tests;

public class PositionTests
{
    [Fact]
    public void Reduce_ReducesQuantityAndFeesProportionally()
    {
        var position = new Position(
            Guid.NewGuid(),
            10m,
            100m,
            new DateOnly(2026, 1, 1),
            10m);

        position.Reduce(2m);

        Assert.Equal(8m, position.Quantity);
        Assert.Equal(8m, position.Fees);
        Assert.Equal(100m, position.EntryPrice);
    }
}