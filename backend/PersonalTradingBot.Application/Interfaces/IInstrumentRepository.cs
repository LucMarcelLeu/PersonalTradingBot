using PersonalTradingBot.Domain.Entities;

namespace PersonalTradingBot.Application.Interfaces;

public interface IInstrumentRepository
{
    Task<Instrument?> GetBySymbolAsync(
        string symbol,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Instrument>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Instrument instrument,
        CancellationToken cancellationToken = default);
}