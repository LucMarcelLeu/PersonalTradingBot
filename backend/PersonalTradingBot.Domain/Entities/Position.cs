namespace PersonalTradingBot.Domain.Entities;

public class Position
{
    public Guid Id { get; private set; }

    public Guid InstrumentId { get; private set; }

    public decimal Quantity { get; private set; }

    public decimal EntryPrice { get; private set; }

    public DateOnly PurchaseDate { get; private set; }

    public decimal Fees { get; private set; }

    private Position()
    {
    }

    public Position(
        Guid instrumentId,
        decimal quantity,
        decimal entryPrice,
        DateOnly purchaseDate,
        decimal fees)
    {
        if (instrumentId == Guid.Empty)
            throw new ArgumentException("InstrumentId is required.");

        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.");

        if (entryPrice <= 0)
            throw new ArgumentException("EntryPrice must be greater than zero.");

        if (fees < 0)
            throw new ArgumentException("Fees cannot be negative.");

        Id = Guid.NewGuid();

        InstrumentId = instrumentId;
        Quantity = quantity;
        EntryPrice = entryPrice;
        PurchaseDate = purchaseDate;
        Fees = fees;
    }

    public void AddPurchase(
        decimal quantity,
        decimal price,
        decimal fees)
    {
        if (quantity <= 0)
            throw new ArgumentException(
                "Quantity must be greater than zero.");

        if (price <= 0)
            throw new ArgumentException(
                "Price must be greater than zero.");

        if (fees < 0)
            throw new ArgumentException(
                "Fees cannot be negative.");

        var totalQuantity = Quantity + quantity;

        EntryPrice =
            (Quantity * EntryPrice + quantity * price)
            / totalQuantity;

        Quantity = totalQuantity;
        Fees += fees;
    }

    public void Reduce(decimal quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException(
                "Quantity must be greater than zero.");

        if (quantity > Quantity)
            throw new InvalidOperationException(
                "Cannot sell more shares than currently held.");

        var feeReduction = Fees * (quantity / Quantity);

        Fees -= feeReduction;
        Quantity -= quantity;
    }

}