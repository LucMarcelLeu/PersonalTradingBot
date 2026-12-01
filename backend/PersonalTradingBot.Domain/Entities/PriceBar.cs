namespace PersonalTradingBot.Domain.Entities;

public class PriceBar
{
    public Guid Id { get; private set; }

    public Guid InstrumentId { get; private set; }

    public DateOnly Date { get; private set; }

    public decimal Open { get; private set; }

    public decimal High { get; private set; }

    public decimal Low { get; private set; }

    public decimal Close { get; private set; }

    public decimal AdjustedClose { get; private set; }

    public long Volume { get; private set; }

    private PriceBar()
    {
    }

    public PriceBar(
        Guid instrumentId,
        DateOnly date,
        decimal open,
        decimal high,
        decimal low,
        decimal close,
        decimal adjustedClose,
        long volume)
    {
        if (instrumentId == Guid.Empty)
            throw new ArgumentException("InstrumentId is required.");

        if (open <= 0 || high <= 0 || low <= 0 || close <= 0)
            throw new ArgumentException("Prices must be greater than zero.");

        if (high < low || high < open || high < close)
            throw new ArgumentException("Invalid high price.");

        if (low > open || low > close)
            throw new ArgumentException("Invalid low price.");

        if (adjustedClose <= 0)
            throw new ArgumentException("AdjustedClose must be greater than zero.");

        if (volume < 0)
            throw new ArgumentException("Volume cannot be negative.");

        Id = Guid.NewGuid();

        InstrumentId = instrumentId;
        Date = date;
        Open = open;
        High = high;
        Low = low;
        Close = close;
        AdjustedClose = adjustedClose;
        Volume = volume;
    }

    public void UpdatePrices(
        decimal open,
        decimal high,
        decimal low,
        decimal close,
        decimal adjustedClose,
        long volume)
    {
        if (open <= 0 || high <= 0 || low <= 0 || close <= 0)
            throw new ArgumentException("Prices must be greater than zero.");

        if (high < low || high < open || high < close)
            throw new ArgumentException("Invalid high price.");

        if (low > open || low > close)
            throw new ArgumentException("Invalid low price.");

        if (adjustedClose <= 0)
            throw new ArgumentException("AdjustedClose must be greater than zero.");

        if (volume < 0)
            throw new ArgumentException("Volume cannot be negative.");

        Open = open;
        High = high;
        Low = low;
        Close = close;
        AdjustedClose = adjustedClose;
        Volume = volume;
    }
}