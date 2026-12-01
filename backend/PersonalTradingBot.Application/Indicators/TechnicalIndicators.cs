using PersonalTradingBot.Domain.Entities;

namespace PersonalTradingBot.Application.Indicators;

public static class TechnicalIndicators
{
    public static decimal? CalculateSma(
        IReadOnlyList<PriceBar> priceBars,
        int period)
    {
        if (period <= 0)
            throw new ArgumentException(
                "Period must be greater than zero.",
                nameof(period));

        if (priceBars.Count < period)
            return null;

        var prices = priceBars
            .OrderByDescending(x => x.Date)
            .Take(period)
            .Select(x => x.AdjustedClose);

        return prices.Average();
    }

    public static decimal? CalculateRsi(
        IReadOnlyList<PriceBar> priceBars,
        int period)
    {
        if (period <= 0)
            throw new ArgumentException(
                "Period must be greater than zero.",
                nameof(period));

        if (priceBars.Count <= period)
            return null;

        var prices = priceBars
            .OrderBy(x => x.Date)
            .Select(x => x.AdjustedClose)
            .ToList();

        decimal totalGain = 0;
        decimal totalLoss = 0;

        for (var i = 1; i <= period; i++)
        {
            var change = prices[i] - prices[i - 1];

            if (change > 0)
                totalGain += change;
            else
                totalLoss -= change;
        }

        var averageGain = totalGain / period;
        var averageLoss = totalLoss / period;

        for (var i = period + 1; i < prices.Count; i++)
        {
            var change = prices[i] - prices[i - 1];

            var gain = Math.Max(change, 0);
            var loss = Math.Max(-change, 0);

            averageGain =
                (averageGain * (period - 1) + gain) / period;

            averageLoss =
                (averageLoss * (period - 1) + loss) / period;
        }

        if (averageLoss == 0)
            return averageGain == 0 ? 50m : 100m;

        var relativeStrength = averageGain / averageLoss;

        return 100m - (100m / (1m + relativeStrength));
    }

    public static decimal? CalculateAtr(
        IReadOnlyList<PriceBar> priceBars,
        int period)
    {
        if (period <= 0)
            throw new ArgumentException(
                "Period must be greater than zero.",
                nameof(period));

        var orderedBars = priceBars
            .OrderBy(x => x.Date)
            .ToList();

        if (orderedBars.Count <= period)
            return null;

        var trueRanges = new List<decimal>();

        for (var i = 1; i < orderedBars.Count; i++)
        {
            var current = orderedBars[i];
            var previous = orderedBars[i - 1];

            var highLow = current.High - current.Low;
            var highPreviousClose = Math.Abs(
                current.High - previous.Close);
            var lowPreviousClose = Math.Abs(
                current.Low - previous.Close);

            var trueRange = Math.Max(
                highLow,
                Math.Max(highPreviousClose, lowPreviousClose));

            trueRanges.Add(trueRange);
        }

        var atr = trueRanges
            .Take(period)
            .Average();

        for (var i = period; i < trueRanges.Count; i++)
        {
            atr = (
                atr * (period - 1) + trueRanges[i]
            ) / period;
        }

        return atr;
    }

}