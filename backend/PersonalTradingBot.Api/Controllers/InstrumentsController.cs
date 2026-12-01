using Microsoft.AspNetCore.Mvc;
using PersonalTradingBot.Api.DTOs;
using PersonalTradingBot.Application.Interfaces;
using PersonalTradingBot.Domain.Entities;

namespace PersonalTradingBot.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InstrumentsController : ControllerBase
{
    private readonly IInstrumentRepository _instrumentRepository;

    public InstrumentsController(
        IInstrumentRepository instrumentRepository)
    {
        _instrumentRepository = instrumentRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var instruments = await _instrumentRepository.GetAllAsync(
            cancellationToken);

        return Ok(instruments);
    }

    [HttpGet("{symbol}")]
    public async Task<IActionResult> GetBySymbol(
        string symbol,
        CancellationToken cancellationToken)
    {
        var instrument = await _instrumentRepository.GetBySymbolAsync(
            symbol,
            cancellationToken);

        if (instrument is null)
        {
            return NotFound();
        }

        return Ok(instrument);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateInstrumentRequest request,
        CancellationToken cancellationToken)
    {
        var symbol = request.Symbol.Trim().ToUpperInvariant();

        var existingInstrument =
            await _instrumentRepository.GetBySymbolAsync(
                symbol,
                cancellationToken);

        if (existingInstrument is not null)
        {
            return Conflict(
                $"Instrument with symbol '{symbol}' already exists.");
        }

        var instrument = new Instrument(
            symbol,
            request.Name.Trim(),
            request.Exchange.Trim(),
            request.Currency.Trim().ToUpperInvariant());

        await _instrumentRepository.AddAsync(
            instrument,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetBySymbol),
            new { symbol = instrument.Symbol },
            instrument);
    }
}