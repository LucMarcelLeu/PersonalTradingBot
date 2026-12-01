namespace PersonalTradingBot.Domain.Entities;

public class TradingAccount
{
    public Guid Id { get; private set; }

    public string Name { get; private set; }

    public string Currency { get; private set; }

    public decimal InitialCapital { get; private set; }

    public decimal CashBalance { get; private set; }

    public DateTime CreatedAt { get; private set; }

    private TradingAccount()
    {
        Name = string.Empty;
        Currency = string.Empty;
    }

    public TradingAccount(
        string name,
        string currency,
        decimal initialCapital)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.");

        if (string.IsNullOrWhiteSpace(currency) || currency.Length != 3)
            throw new ArgumentException("A valid currency code is required.");

        if (initialCapital <= 0)
            throw new ArgumentException(
                "Initial capital must be greater than zero.");

        Id = Guid.NewGuid();
        Name = name;
        Currency = currency.ToUpperInvariant();
        InitialCapital = initialCapital;
        CashBalance = initialCapital;
        CreatedAt = DateTime.UtcNow;
    }

    public void ApplyBuy(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException(
                "Amount must be greater than zero.");

        if (amount > CashBalance)
            throw new InvalidOperationException(
                "Insufficient cash balance.");

        CashBalance -= amount;
    }

    public void ApplySell(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException(
                "Amount must be greater than zero.");

        CashBalance += amount;
    }
}