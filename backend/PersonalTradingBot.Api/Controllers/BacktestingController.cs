using Microsoft.AspNetCore.Mvc;
using PersonalTradingBot.Application.Backtesting;

namespace PersonalTradingBot.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BacktestingController : ControllerBase
{
    private readonly BacktestService _backtestService;

    public BacktestingController(BacktestService backtestService)
    {
        _backtestService = backtestService;
    }

    [HttpPost]
    public async Task<IActionResult> Run(
        [FromQuery] Guid instrumentId,
        [FromQuery] DateOnly startDate,
        [FromQuery] DateOnly endDate,
        [FromQuery] bool exitBelowSma200 = false,
        CancellationToken cancellationToken = default)
    {
        var result = await _backtestService.RunAsync(
            instrumentId,
            startDate,
            endDate,
            cancellationToken,
            exitBelowSma200);

        return Ok(result);
    }
}