namespace PersonalTradingBot.Application.DTOs;

public class TradingSummary
{
    public decimal RealizedProfitLoss { get; set; }

    public decimal UnrealizedProfitLoss { get; set; }

    public decimal TotalProfitLoss =>
        RealizedProfitLoss + UnrealizedProfitLoss;
}