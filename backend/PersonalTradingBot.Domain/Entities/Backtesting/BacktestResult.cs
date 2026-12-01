namespace PersonalTradingBot.Domain.Entities.Backtesting;

public class BacktestResult
{
    public Guid Id { get; private set; }

    public Guid InstrumentId { get; private set; }

    public DateOnly StartDate { get; private set; }

    public DateOnly EndDate { get; private set; }

    public decimal InitialCapital { get; private set; }

    public decimal FinalCapital { get; private set; }

    public int TotalTrades { get; private set; }

    public int WinningTrades { get; private set; }

    public int LosingTrades { get; private set; }

    public decimal TotalReturnPercent { get; private set; }

    public decimal MaxDrawdownPercent { get; private set; }

    public int BreakEvenTrades { get; private set; }

    public IReadOnlyList<BacktestTrade> Trades { get; private set; } = Array.Empty<BacktestTrade>();

    private BacktestResult()
    {
    }

    public BacktestResult(
        Guid instrumentId,
        DateOnly startDate,
        DateOnly endDate,
        decimal initialCapital)
    {
        if (instrumentId == Guid.Empty)
            throw new ArgumentException(
                "Instrument ID is required.");

        if (endDate <= startDate)
            throw new ArgumentException(
                "End date must be after start date.");

        if (initialCapital <= 0)
            throw new ArgumentException(
                "Initial capital must be greater than zero.");

        Id = Guid.NewGuid();
        InstrumentId = instrumentId;
        StartDate = startDate;
        EndDate = endDate;
        InitialCapital = initialCapital;
        FinalCapital = initialCapital;
    }

    public void SetResults(
        decimal finalCapital,
        int totalTrades,
        int winningTrades,
        int losingTrades,
        int breakEvenTrades,
        decimal maxDrawdownPercent)
    {
        if (finalCapital < 0)
            throw new ArgumentException(
                "Final capital cannot be negative.");

        if (totalTrades < 0 || winningTrades < 0 || losingTrades < 0 || breakEvenTrades < 0)
            throw new ArgumentException(
                "Trade counts cannot be negative.");

        if (winningTrades + losingTrades + breakEvenTrades != totalTrades)
            throw new ArgumentException(
                "Winning and losing trades must equal total trades.");

        if (maxDrawdownPercent < 0 || maxDrawdownPercent > 100)
            throw new ArgumentException(
                "Maximum drawdown must be between 0 and 100 percent.");

        FinalCapital = finalCapital;
        TotalTrades = totalTrades;
        WinningTrades = winningTrades;
        LosingTrades = losingTrades;
        BreakEvenTrades = breakEvenTrades;

        TotalReturnPercent =
            (FinalCapital - InitialCapital) / InitialCapital * 100m;

        MaxDrawdownPercent = maxDrawdownPercent;
    }

    public void SetTrades(IReadOnlyList<BacktestTrade> trades)
    {
        Trades = trades.ToList();
    }
}