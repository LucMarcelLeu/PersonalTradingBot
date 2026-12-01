namespace PersonalTradingBot.Application.Interfaces;

public interface ITradingUnitOfWork
{
    Task ExecuteAsync(
        Func<Task> operation,
        CancellationToken cancellationToken = default);
}