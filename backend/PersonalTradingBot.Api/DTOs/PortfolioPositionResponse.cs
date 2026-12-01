namespace PersonalTradingBot.Api.DTOs;

public class PortfolioPositionResponse
{
    public Guid PositionId { get; init; }

    public Guid InstrumentId { get; init; }

    public string Symbol { get; init; } = string.Empty;

    public string Name { get; init; } = string.Empty;

    public string Currency { get; init; } = string.Empty;

    public decimal Quantity { get; init; }

    public decimal EntryPrice { get; init; }

    public DateOnly PurchaseDate { get; init; }

    public decimal Fees { get; init; }

    public decimal CostBasis { get; init; }

    public decimal? CurrentPrice { get; init; }

    public DateOnly? LatestPriceDate { get; init; }

    public decimal? MarketValue { get; init; }

    public decimal? UnrealizedProfitLoss { get; init; }

    public decimal? ReturnPercent { get; init; }
}