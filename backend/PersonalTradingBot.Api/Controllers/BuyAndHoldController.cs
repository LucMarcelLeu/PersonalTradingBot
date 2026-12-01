using Microsoft.AspNetCore.Mvc;
using PersonalTradingBot.Application.Backtesting;

namespace PersonalTradingBot.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BuyAndHoldController : ControllerBase
{
    private readonly BuyAndHoldBacktestService _backtestService;

    public BuyAndHoldController(
        BuyAndHoldBacktestService backtestService)
    {
        _backtestService = backtestService;
    }

    [HttpPost]
    public async Task<IActionResult> Run(
        [FromQuery] Guid instrumentId,
        [FromQuery] DateOnly startDate,
        [FromQuery] DateOnly endDate,
        CancellationToken cancellationToken)
    {
        var result = await _backtestService.RunAsync(
            instrumentId,
            startDate,
            endDate,
            cancellationToken);

        return Ok(new
        {
            InstrumentId = instrumentId,
            StartDate = startDate,
            EndDate = endDate,
            InitialCapital = 10000m,
            FinalCapital = result.FinalCapital,
            TotalReturnPercent =
                (result.FinalCapital / 10000m - 1m) * 100m,
            MaxDrawdownPercent = result.MaxDrawdownPercent
        });
    }
}