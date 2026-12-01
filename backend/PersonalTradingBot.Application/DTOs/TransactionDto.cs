namespace PersonalTradingBot.Application.DTOs;

public class TransactionDto
{
    public Guid Id { get; set; }

    public Guid InstrumentId { get; set; }

    public string Symbol { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public int Type { get; set; }

    public decimal Quantity { get; set; }

    public decimal Price { get; set; }

    public decimal Fees { get; set; }

    public decimal CashBalanceAfter { get; set; }

    public decimal? RealizedProfitLoss { get; set; }

    public DateTime ExecutedAt { get; set; }
}