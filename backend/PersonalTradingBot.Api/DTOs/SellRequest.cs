namespace PersonalTradingBot.Api.Models;

public class SellRequest
{
    public Guid PositionId { get; set; }
    public decimal Quantity { get; set; }
    public decimal Price { get; set; }
    public decimal Fees { get; set; }
}