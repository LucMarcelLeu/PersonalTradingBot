namespace PersonalTradingBot.Application.DTOs;

public class TradingSignal
{
    public bool ShouldBuy { get; set; }

    public string Reason { get; set; } = string.Empty;

    public decimal? EntryPrice { get; set; }

    public decimal? StopLoss { get; set; }
}