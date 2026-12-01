using Microsoft.AspNetCore.Mvc;
using PersonalTradingBot.Application.Services;

namespace PersonalTradingBot.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TradingAccountController : ControllerBase
{
    private readonly TradingAccountService _service;

    public TradingAccountController(TradingAccountService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get(
        CancellationToken cancellationToken)
    {
        var account = await _service.GetOrCreateDefaultAsync(
            cancellationToken);

        return Ok(account);
    }
}