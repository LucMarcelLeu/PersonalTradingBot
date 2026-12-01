using PersonalTradingBot.Application.Interfaces;
using PersonalTradingBot.Application.Configuration;
using PersonalTradingBot.Application.Strategies;
using PersonalTradingBot.Application.Indicators;
using PersonalTradingBot.Domain.Entities.Backtesting;

namespace PersonalTradingBot.Application.Backtesting;

public class BacktestService
{
    private readonly IPriceBarRepository _priceBarRepository;
    private readonly TradingConfiguration _configuration;
    private readonly TrendPullbackStrategy _strategy;

    public BacktestService(
        IPriceBarRepository priceBarRepository,
        TradingConfiguration configuration,
        TrendPullbackStrategy strategy)
    {
        _priceBarRepository = priceBarRepository;
        _configuration = configuration;
        _strategy = strategy;
    }

    public async Task<BacktestResult> RunAsync(
        Guid instrumentId,
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken cancellationToken = default,
        bool exitBelowSma200 = false)
    {
        if (startDate >= endDate)
            throw new ArgumentException(
                "Start date must be before end date.");

        TradingConfigurationValidator.Validate(_configuration);

        // Load additional historical data for indicator calculations.
        var dataStartDate = startDate.AddDays(-365);

        var priceBars = await _priceBarRepository.GetByInstrumentAsync(
            instrumentId,
            dataStartDate,
            endDate,
            cancellationToken);

        if (priceBars.Count == 0)
            throw new InvalidOperationException(
                "No historical price data found.");

        // Restrict actual trading to the requested period.
        var tradingBars = priceBars
            .Where(x => x.Date >= startDate && x.Date <= endDate)
            .OrderBy(x => x.Date)
            .ToList();

        if (tradingBars.Count == 0)
            throw new InvalidOperationException(
                "No price data found in the requested backtest period.");

        // Remember whether an RSI pullback has occurred.
        var pullbackDetected = false;

        // Simulated trades.
        var trades = new List<BacktestTrade>();

        // Available cash for new positions.
        var availableCapital = _configuration.InitialCapital;

        // Pending entry signal from the previous trading day.
        var pendingEntry = false;
        decimal? pendingAtr = null;

        var pendingExit = new List<BacktestTrade>();

        // Track daily portfolio values for drawdown calculation.
        var portfolioValues = new List<decimal>();

        foreach (var currentBar in tradingBars)
        {

            // Execute pending exits at the next trading day's open.
            foreach (var trade in pendingExit.Where(x => x.IsOpen).ToList())
            {
                trade.Close(currentBar.Date, currentBar.Open);

                availableCapital += currentBar.Open * trade.Quantity;
            }

            pendingExit.Clear();

            // Execute a pending entry signal at the next trading day's open.
            if (pendingEntry && pendingAtr.HasValue)
            {
                var entryPrice = currentBar.Open;

                var stopLoss = _strategy.CalculateStopLoss(
                    entryPrice,
                    pendingAtr.Value,
                    _configuration.AtrStopMultiplier);

                if (stopLoss.HasValue)
                {
                    var openTrades = trades.Count(x => x.IsOpen);

                    if (openTrades < _configuration.MaxOpenPositions)
                    {
                        var riskAmount =
                            availableCapital * _configuration.RiskPerTrade;

                        var quantity = _strategy.CalculatePositionSize(
                            riskAmount,
                            entryPrice,
                            stopLoss.Value);

                        var positionCost = quantity * entryPrice;

                        if (quantity > 0 && positionCost <= availableCapital)
                        {
                            var trade = new BacktestTrade(
                                instrumentId,
                                currentBar.Date,
                                entryPrice,
                                stopLoss.Value,
                                quantity);

                            trades.Add(trade);

                            availableCapital -= positionCost;
                        }
                    }
                }

                pendingEntry = false;
                pendingAtr = null;
            }

            // Check stop-loss levels for open trades.
            foreach (var trade in trades.Where(x => x.IsOpen).ToList())
            {
                if (currentBar.Open <= trade.StopLoss)
                {
                    trade.Close(currentBar.Date, currentBar.Open);

                    availableCapital +=
                        currentBar.Open * trade.Quantity;
                }
                else if (currentBar.Low <= trade.StopLoss)
                {
                    trade.Close(currentBar.Date, trade.StopLoss);

                    availableCapital +=
                        trade.StopLoss * trade.Quantity;
                }
            }

            // Only use historical data up to the current trading day.
            var historicalBars = priceBars
                .Where(x => x.Date <= currentBar.Date)
                .OrderBy(x => x.Date)
                .ToList();

            var sma50 = TechnicalIndicators.CalculateSma(
                historicalBars,
                _configuration.ShortSmaPeriod);

            var sma200 = TechnicalIndicators.CalculateSma(
                historicalBars,
                _configuration.LongSmaPeriod);

            // Schedule an exit if the closing price is below SMA200.
            if (exitBelowSma200 &&
                sma200.HasValue &&
                currentBar.AdjustedClose < sma200.Value)
            {
                foreach (var trade in trades.Where(x => x.IsOpen))
                {
                    if (!pendingExit.Contains(trade))
                    {
                        pendingExit.Add(trade);
                    }
                }
            }

            var rsi = TechnicalIndicators.CalculateRsi(
                historicalBars,
                _configuration.RsiPeriod);

            var atr = TechnicalIndicators.CalculateAtr(
                historicalBars,
                _configuration.AtrPeriod);

            // Calculate RSI of the previous trading day.
            var previousBars = priceBars
                .Where(x => x.Date < currentBar.Date)
                .OrderBy(x => x.Date)
                .ToList();

            var previousRsi = TechnicalIndicators.CalculateRsi(
                previousBars,
                _configuration.RsiPeriod);

            // Detect an RSI pullback.
            if (rsi.HasValue &&
                rsi.Value <= _configuration.RsiEntryThreshold)
            {
                pullbackDetected = true;
            }

            // Check whether the RSI crosses above the entry threshold.
            var entrySignal = previousRsi.HasValue &&
                              rsi.HasValue &&
                              _strategy.IsEntrySignal(
                                    previousRsi.Value,
                                    rsi.Value,
                                    pullbackDetected,
                                    _configuration.RsiEntryThreshold);

            if (entrySignal)
            {
                // Confirm the long-term trend.
                var trendSignal = _strategy.EvaluateTrend(
                    currentBar.AdjustedClose,
                    sma50,
                    sma200);

                if (trendSignal.ShouldBuy && atr.HasValue)
                {
                    // Schedule entry for the next trading day.
                    pendingEntry = true;
                    pendingAtr = atr.Value;
                }

                pullbackDetected = false;
            }

            // Record daily portfolio value.
            var dailyOpenPositionValue = trades
                .Where(x => x.IsOpen)
                .Sum(x => currentBar.Close * x.Quantity);

            var portfolioValue =
                availableCapital + dailyOpenPositionValue;

            portfolioValues.Add(portfolioValue);
        }

        // Calculate maximum drawdown.
        var peakPortfolioValue = _configuration.InitialCapital;
        var maxDrawdownPercent = 0m;

        foreach (var portfolioValue in portfolioValues)
        {
            if (portfolioValue > peakPortfolioValue)
            {
                peakPortfolioValue = portfolioValue;
            }

            var drawdownPercent =
                (peakPortfolioValue - portfolioValue)
                / peakPortfolioValue * 100m;

            if (drawdownPercent > maxDrawdownPercent)
            {
                maxDrawdownPercent = drawdownPercent;
            }
        }

        // Calculate the market value of all open positions.
        var openPositionValue = trades
            .Where(x => x.IsOpen)
            .Sum(x => tradingBars.Last().AdjustedClose * x.Quantity);

        // Calculate final capital including open positions.
        var finalCapital = availableCapital + openPositionValue;

        // Get all closed trades.
        var closedTrades = trades
            .Where(x => !x.IsOpen)
            .ToList();

        var totalTrades = closedTrades.Count;

        var winningTrades = closedTrades
            .Count(x => x.ProfitLoss > 0);

        var losingTrades = closedTrades
            .Count(x => x.ProfitLoss < 0);

        // Create backtest result.
        var result = new BacktestResult(
            instrumentId,
            startDate,
            endDate,
            _configuration.InitialCapital);

        var breakEvenTrades = closedTrades
            .Count(x => x.ProfitLoss == 0);

        result.SetResults(
            finalCapital,
            totalTrades,
            winningTrades,
            losingTrades,
            breakEvenTrades,
            maxDrawdownPercent);

        result.SetTrades(trades);

        return result;
    }
}