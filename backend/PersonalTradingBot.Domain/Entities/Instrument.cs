namespace PersonalTradingBot.Domain.Entities;

public class Instrument
{
    public Guid Id { get; private set; }

    public string Symbol { get; private set; }

    public string Name { get; private set; }

    public string Exchange { get; private set; }

    public string Currency { get; private set; }

    public bool IsActive { get; private set; }

    private Instrument()
    {
        Symbol = string.Empty;
        Name = string.Empty;
        Exchange = string.Empty;
        Currency = string.Empty;
    }

    public Instrument(
        string symbol,
        string name,
        string exchange,
        string currency)
    {
        Id = Guid.NewGuid();

        Symbol = symbol;
        Name = name;
        Exchange = exchange;
        Currency = currency;

        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}