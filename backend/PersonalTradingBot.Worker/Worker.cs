using PersonalTradingBot.Application.Interfaces;

namespace PersonalTradingBot.Worker;

public class Worker(
    ILogger<Worker> logger,
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration) : BackgroundService
{
    private static readonly TimeZoneInfo SwissTimeZone =
        TimeZoneInfo.FindSystemTimeZoneById("Europe/Zurich");

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        logger.LogInformation(
            "Trading Bot Worker started. Daily import scheduled for 23:30 Europe/Zurich.");

        if (configuration.GetValue<bool>("Schedule:RunOnStartup"))
        {
            logger.LogInformation(
                "RunOnStartup is enabled. Starting one-time import.");

            await ImportMarketDataAsync(stoppingToken);
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            var now = DateTimeOffset.UtcNow;

            var localNow = TimeZoneInfo.ConvertTime(now, SwissTimeZone);

            var nextRunLocal = new DateTime(
                localNow.Year,
                localNow.Month,
                localNow.Day,
                23,
                30,
                0,
                DateTimeKind.Unspecified);

            if (localNow.DateTime >= nextRunLocal)
                nextRunLocal = nextRunLocal.AddDays(1);

            var nextRun = new DateTimeOffset(
                nextRunLocal,
                SwissTimeZone.GetUtcOffset(nextRunLocal));

            var delay = nextRun - DateTimeOffset.UtcNow;

            logger.LogInformation(
                "Next market data import scheduled for {NextRun}.",
                nextRun);

            await Task.Delay(delay, stoppingToken);

            await ImportMarketDataAsync(stoppingToken);
        }
    }

    private async Task ImportMarketDataAsync(
        CancellationToken stoppingToken)
    {
        logger.LogInformation("Starting daily market data import.");

        await using var scope = scopeFactory.CreateAsyncScope();

        var instrumentRepository = scope.ServiceProvider
            .GetRequiredService<IInstrumentRepository>();

        var priceBarRepository = scope.ServiceProvider
            .GetRequiredService<IPriceBarRepository>();

        var marketDataProvider = scope.ServiceProvider
            .GetRequiredService<IMarketDataProvider>();

        var instruments = await instrumentRepository.GetAllAsync(
            stoppingToken);

        var activeInstruments = instruments
            .Where(x => x.IsActive)
            .ToList();

        logger.LogInformation(
            "Found {Count} active instruments.",
            activeInstruments.Count);

        var localToday = DateOnly.FromDateTime(
            TimeZoneInfo.ConvertTime(
                DateTimeOffset.UtcNow,
                SwissTimeZone).DateTime);

        foreach (var instrument in activeInstruments)
        {
            try
            {
                logger.LogInformation(
                    "Starting market data import for {Symbol}.",
                    instrument.Symbol);

                var targetStartDate = localToday.AddYears(-5);

                var earliestDate = await priceBarRepository.GetEarliestDateAsync(
                    instrument.Id, stoppingToken);

                var latestDate = await priceBarRepository.GetLatestDateAsync(
                    instrument.Id, stoppingToken);

                DateOnly from;

                if (earliestDate == null || earliestDate > targetStartDate)
                {
                    from = targetStartDate;

                    logger.LogInformation(
                        "Historical backfill required for {Symbol}, starting at {From}.",
                        instrument.Symbol, from);
                }
                else
                {
                    from = latestDate ?? targetStartDate;
                }

                var to = localToday;

                if (from > to)
                {
                    logger.LogInformation(
                        "No import required for {Symbol}.",
                        instrument.Symbol);

                    continue;
                }

                var prices = await marketDataProvider.GetDailyPricesAsync(
                    instrument,
                    from,
                    to,
                    stoppingToken);

                if (prices.Count == 0)
                {
                    logger.LogInformation(
                        "No new market data available for {Symbol} from {From} to {To}.",
                        instrument.Symbol,
                        from,
                        to);

                    continue;
                }

                await priceBarRepository.SaveAsync(
                    prices,
                    stoppingToken);

                logger.LogInformation(
                    "Imported {Count} price bars for {Symbol}.",
                    prices.Count,
                    instrument.Symbol);
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Market data import failed for {Symbol}.",
                    instrument.Symbol);
            }
        }

        logger.LogInformation("Daily market data import completed.");
    }
}