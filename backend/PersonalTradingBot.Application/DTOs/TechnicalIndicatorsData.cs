namespace PersonalTradingBot.Application.DTOs;

public class TechnicalIndicatorsData
{
    public string Symbol { get; set; } = string.Empty;

    public DateOnly Date { get; set; }

    public decimal Close { get; set; }

    public decimal? Sma50 { get; set; }

    public decimal? Sma200 { get; set; }

    public decimal? Rsi14 { get; set; }

    public decimal? Atr14 { get; set; }
}