using PersonalTradingBot.Domain.Entities;

namespace PersonalTradingBot.Application.Interfaces;

public interface IPositionRepository
{
    Task<IReadOnlyList<Position>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<Position?> GetByInstrumentIdAsync(
        Guid instrumentId,
        CancellationToken cancellationToken = default);

    Task<Position?> GetByIdAsync(
        Guid positionId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Position position,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task UpdateAsync(
        Position position,
        CancellationToken cancellationToken = default);

    Task<decimal> GetUnrealizedProfitLossAsync(
        CancellationToken cancellationToken = default);
}