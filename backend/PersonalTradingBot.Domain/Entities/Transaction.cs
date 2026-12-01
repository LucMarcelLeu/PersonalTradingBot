namespace PersonalTradingBot.Domain.Entities;

public enum TransactionType
{
    Buy = 1,
    Sell = 2
}

public class Transaction
{
    public Guid Id { get; private set; }

    public Guid InstrumentId { get; private set; }

    public Guid? PositionId { get; private set; }

    public TransactionType Type { get; private set; }

    public decimal Quantity { get; private set; }

    public decimal Price { get; private set; }

    public decimal Fees { get; private set; }

    public decimal? RealizedProfitLoss { get; private set; }

    public DateTime ExecutedAt { get; private set; }

    private Transaction()
    {
    }

    public Transaction(
        Guid instrumentId,
        Guid positionId,
        TransactionType type,
        decimal quantity,
        decimal price,
        decimal fees,
        DateTime executedAt)
    {
        if (instrumentId == Guid.Empty)
            throw new ArgumentException("InstrumentId is required.");

        if (positionId == Guid.Empty)
            throw new ArgumentException("PositionId is required.");

        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.");

        if (price <= 0)
            throw new ArgumentException("Price must be greater than zero.");

        if (fees < 0)
            throw new ArgumentException("Fees cannot be negative.");

        Id = Guid.NewGuid();
        InstrumentId = instrumentId;
        PositionId = positionId;
        Type = type;
        Quantity = quantity;
        Price = price;
        Fees = fees;
        ExecutedAt = executedAt;
    }

    public void SetRealizedProfitLoss(decimal value)
    {
        if (Type != TransactionType.Sell)
            throw new InvalidOperationException(
                "Realized profit or loss can only be set for sell transactions.");

        RealizedProfitLoss = value;
    }
}