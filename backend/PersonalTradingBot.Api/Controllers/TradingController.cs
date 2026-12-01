using Microsoft.AspNetCore.Mvc;
using PersonalTradingBot.Api.Models;
using PersonalTradingBot.Application.Services;

namespace PersonalTradingBot.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TradingController : ControllerBase
{
    private readonly TradingService _tradingService;

    public TradingController(TradingService tradingService)
    {
        _tradingService = tradingService;
    }

    [HttpPost("buy")]
    public async Task<IActionResult> Buy(
        [FromBody] BuyRequest request,
        CancellationToken cancellationToken)
    {
        await _tradingService.BuyAsync(
            request.InstrumentId,
            request.Quantity,
            request.Price,
            request.Fees,
            request.PurchaseDate,
            cancellationToken);

        return Ok(new { message = "Kauf erfolgreich." });
    }

    [HttpPost("sell")]
    public async Task<IActionResult> Sell(
        [FromBody] SellRequest request,
        CancellationToken cancellationToken)
    {
        await _tradingService.SellAsync(
            request.PositionId,
            request.Quantity,
            request.Price,
            request.Fees,
            cancellationToken);

        return Ok(new { message = "Verkauf erfolgreich." });
    }

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary(
        CancellationToken cancellationToken)
    {
        var summary = await _tradingService.GetSummaryAsync(cancellationToken);
        return Ok(summary);
    }

    [HttpGet("transactions")]
    public async Task<IActionResult> GetTransactions(
        CancellationToken cancellationToken)
    {
        var transactions =
            await _tradingService.GetTransactionsAsync(cancellationToken);

        return Ok(transactions);
    }
}