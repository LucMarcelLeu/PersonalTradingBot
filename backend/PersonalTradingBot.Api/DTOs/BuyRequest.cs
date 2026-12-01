namespace PersonalTradingBot.Api.Models;

public class BuyRequest
{
    public Guid InstrumentId { get; set; }
    public decimal Quantity { get; set; }
    public decimal Price { get; set; }
    public decimal Fees { get; set; }
    public DateOnly PurchaseDate { get; set; }
}