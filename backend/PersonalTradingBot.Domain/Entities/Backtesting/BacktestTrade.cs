namespace PersonalTradingBot.Domain.Entities.Backtesting;

public class BacktestTrade
{
    public Guid Id { get; private set; }

    public Guid InstrumentId { get; private set; }

    public DateOnly EntryDate { get; private set; }

    public DateOnly? ExitDate { get; private set; }

    public decimal EntryPrice { get; private set; }

    public decimal? ExitPrice { get; private set; }

    public decimal StopLoss { get; private set; }

    public decimal Quantity { get; private set; }

    public decimal? ProfitLoss { get; private set; }

    public bool IsOpen => ExitDate == null;

    private BacktestTrade()
    {
    }

    public BacktestTrade(
        Guid instrumentId,
        DateOnly entryDate,
        decimal entryPrice,
        decimal stopLoss,
        decimal quantity)
    {
        if (instrumentId == Guid.Empty)
            throw new ArgumentException(
                "Instrument ID is required.");

        if (entryPrice <= 0)
            throw new ArgumentException(
                "Entry price must be greater than zero.");

        if (stopLoss <= 0 || stopLoss >= entryPrice)
            throw new ArgumentException(
                "Stop loss must be positive and below entry price.");

        if (quantity <= 0)
            throw new ArgumentException(
                "Quantity must be greater than zero.");

        Id = Guid.NewGuid();
        InstrumentId = instrumentId;
        EntryDate = entryDate;
        EntryPrice = entryPrice;
        StopLoss = stopLoss;
        Quantity = quantity;
    }

    public void Close(
        DateOnly exitDate,
        decimal exitPrice)
    {
        if (IsOpen == false)
            throw new InvalidOperationException(
                "Trade is already closed.");

        if (exitDate < EntryDate)
            throw new ArgumentException(
                "Exit date cannot be before entry date.");

        if (exitPrice <= 0)
            throw new ArgumentException(
                "Exit price must be greater than zero.");

        ExitDate = exitDate;
        ExitPrice = exitPrice;

        ProfitLoss = (exitPrice - EntryPrice) * Quantity;
    }
}