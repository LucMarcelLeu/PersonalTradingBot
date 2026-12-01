using Microsoft.AspNetCore.Mvc;
using PersonalTradingBot.Application.Interfaces;
using PersonalTradingBot.Application.DTOs;
using PersonalTradingBot.Application.Indicators;

namespace PersonalTradingBot.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MarketDataController : ControllerBase
{
    private readonly IMarketDataProvider _marketDataProvider;
    private readonly IInstrumentRepository _instrumentRepository;
    private readonly IPriceBarRepository _priceBarRepository;
    private readonly ILogger<MarketDataController> _logger;

    public MarketDataController(
        IMarketDataProvider marketDataProvider,
        IInstrumentRepository instrumentRepository,
        IPriceBarRepository priceBarRepository,
        ILogger<MarketDataController> logger)
    {
        _marketDataProvider = marketDataProvider;
        _instrumentRepository = instrumentRepository;
        _priceBarRepository = priceBarRepository;
        _logger = logger;
    }

    [HttpGet("{symbol}")]
    public async Task<IActionResult> GetDailyPrices(
        string symbol,
        [FromQuery] DateOnly from,
        [FromQuery] DateOnly to,
        CancellationToken cancellationToken)
    {
        if (from > to)
        {
            return BadRequest("The start date must not be after the end date.");
        }

        var instrument = await _instrumentRepository.GetBySymbolAsync(
            symbol,
            cancellationToken);

        if (instrument is null)
        {
            _logger.LogWarning(
                "Instrument {Symbol} was not found.",
                symbol);

            return NotFound(
                $"Instrument with symbol '{symbol}' was not found.");
        }

        _logger.LogInformation(
            "Market data requested for {Symbol} from {From} to {To}.",
            instrument.Symbol,
            from,
            to);

        var latestDate = await _priceBarRepository.GetLatestDateAsync(
            instrument.Id,
            cancellationToken);

        _logger.LogInformation(
            "Latest stored price date for {Symbol}: {LatestDate}.",
            instrument.Symbol,
            latestDate);

        var downloadFrom = from;

        if (latestDate.HasValue)
        {
            downloadFrom = latestDate.Value > from
                ? latestDate.Value
                : from;
        }

        if (downloadFrom <= to)
        {
            _logger.LogInformation(
                "Downloading prices for {Symbol} from {From} to {To}.",
                instrument.Symbol,
                downloadFrom,
                to);

            var downloadedPrices = await _marketDataProvider.GetDailyPricesAsync(
                instrument,
                downloadFrom,
                to,
                cancellationToken);

            _logger.LogInformation(
                "Received {Count} price bars for {Symbol}.",
                downloadedPrices.Count,
                instrument.Symbol);

            await _priceBarRepository.SaveAsync(
                downloadedPrices,
                cancellationToken);
        }
        else
        {
            _logger.LogInformation(
                "No download required for {Symbol}. Stored data already covers the requested period.",
                instrument.Symbol);
        }

        var savedPrices = await _priceBarRepository.GetByInstrumentAsync(
            instrument.Id,
            from,
            to,
            cancellationToken);

        _logger.LogInformation(
            "Returning {Count} stored price bars for {Symbol}.",
            savedPrices.Count,
            instrument.Symbol);

        return Ok(savedPrices);
    }


    [HttpGet("{symbol}/indicators")]
    public async Task<IActionResult> GetIndicators(
        string symbol,
        CancellationToken cancellationToken)
    {
        var instrument = await _instrumentRepository.GetBySymbolAsync(
            symbol,
            cancellationToken);

        if (instrument is null)
        {
            return NotFound(
                $"Instrument with symbol '{symbol}' was not found.");
        }

        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var from = today.AddYears(-5);

        var priceBars = await _priceBarRepository.GetByInstrumentAsync(
            instrument.Id,
            from,
            today,
            cancellationToken);

        if (priceBars.Count == 0)
        {
            return NotFound(
                $"No price data found for instrument '{symbol}'.");
        }

        var latestBar = priceBars
            .OrderByDescending(x => x.Date)
            .First();

        var result = new TechnicalIndicatorsData
        {
            Symbol = instrument.Symbol,
            Date = latestBar.Date,
            Close = latestBar.AdjustedClose,
            Sma50 = TechnicalIndicators.CalculateSma(priceBars, 50),
            Sma200 = TechnicalIndicators.CalculateSma(priceBars, 200),
            Rsi14 = TechnicalIndicators.CalculateRsi(priceBars, 14),
            Atr14 = TechnicalIndicators.CalculateAtr(priceBars, 14)
        };

        return Ok(result);
    }
}