namespace PersonalTradingBot.Api.DTOs;

public class CreatePositionRequest
{
    public Guid InstrumentId { get; set; }

    public decimal Quantity { get; set; }

    public decimal EntryPrice { get; set; }

    public DateOnly PurchaseDate { get; set; }

    public decimal Fees { get; set; }
}