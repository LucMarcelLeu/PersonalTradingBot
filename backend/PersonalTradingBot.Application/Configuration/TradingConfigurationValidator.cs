namespace PersonalTradingBot.Application.Configuration;

public static class TradingConfigurationValidator
{
    public static void Validate(TradingConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        if (configuration.InitialCapital <= 0)
            throw new ArgumentException(
                "Initial capital must be greater than zero.");

        if (configuration.RiskPerTrade <= 0 ||
            configuration.RiskPerTrade > 0.05m)
            throw new ArgumentException(
                "Risk per trade must be between 0 and 5%.");

        if (configuration.MaxOpenPositions <= 0)
            throw new ArgumentException(
                "Maximum open positions must be greater than zero.");

        if (configuration.AtrStopMultiplier <= 0)
            throw new ArgumentException(
                "ATR stop multiplier must be greater than zero.");

        if (configuration.RsiPeriod <= 0)
            throw new ArgumentException(
                "RSI period must be greater than zero.");

        if (configuration.RsiEntryThreshold <= 0 ||
            configuration.RsiEntryThreshold >= 100)
            throw new ArgumentException(
                "RSI entry threshold must be between 0 and 100.");

        if (configuration.ShortSmaPeriod <= 0 ||
            configuration.LongSmaPeriod <= configuration.ShortSmaPeriod)
            throw new ArgumentException(
                "Long SMA period must be greater than short SMA period.");

        if (configuration.AtrPeriod <= 0)
            throw new ArgumentException("ATR period must be greater than zero.");
    }
}