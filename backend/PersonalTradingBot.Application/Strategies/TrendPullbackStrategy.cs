using PersonalTradingBot.Application.DTOs;

namespace PersonalTradingBot.Application.Strategies;

public class TrendPullbackStrategy
{
    public TradingSignal EvaluateTrend(
        decimal currentPrice,
        decimal? sma50,
        decimal? sma200)
    {
        if (sma50 == null || sma200 == null)
        {
            return new TradingSignal
            {
                ShouldBuy = false,
                Reason = "Insufficient data for trend analysis."
            };
        }

        if (sma50 <= sma200)
        {
            return new TradingSignal
            {
                ShouldBuy = false,
                Reason = "SMA50 is not above SMA200."
            };
        }

        if (currentPrice <= sma200)
        {
            return new TradingSignal
            {
                ShouldBuy = false,
                Reason = "Price is not above SMA200."
            };
        }

        return new TradingSignal
        {
            ShouldBuy = true,
            Reason = "Uptrend confirmed."
        };
    }

    public bool IsEntrySignal(
        decimal previousRsi,
        decimal currentRsi,
        bool pullbackDetected,
        decimal entryThreshold = 40m)
    {
        return pullbackDetected
            && previousRsi <= entryThreshold
            && currentRsi > entryThreshold;
    }

    public decimal? CalculateStopLoss(
      decimal entryPrice,
      decimal? atr14,
      decimal atrStopMultiplier = 2m)
    {
        if (atr14 == null || atr14 <= 0)
            return null;

        if (atrStopMultiplier <= 0)
            throw new ArgumentException(
                "ATR stop multiplier must be greater than zero.",
                nameof(atrStopMultiplier));

        return entryPrice - (atrStopMultiplier * atr14.Value);
    }

    public decimal CalculatePositionSize(
        decimal riskAmount,
        decimal entryPrice,
        decimal stopLoss)
    {
        if (riskAmount <= 0)
            throw new ArgumentException(
                "Risk amount must be greater than zero.",
                nameof(riskAmount));

        if (entryPrice <= stopLoss)
            throw new ArgumentException(
                "Entry price must be greater than stop loss.");

        var riskPerShare = entryPrice - stopLoss;

        return Math.Floor(riskAmount / riskPerShare);
    }
}