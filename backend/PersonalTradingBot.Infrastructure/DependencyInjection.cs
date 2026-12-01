using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PersonalTradingBot.Application.Interfaces;
using PersonalTradingBot.Infrastructure.MarketData.YahooFinance;
using PersonalTradingBot.Infrastructure.Persistence;
using PersonalTradingBot.Infrastructure.Persistence.Repositories;
using PersonalTradingBot.Application.Backtesting;
using PersonalTradingBot.Application.Configuration;
using PersonalTradingBot.Application.Strategies;
using PersonalTradingBot.Infrastructure;
using PersonalTradingBot.Application.Services;

namespace PersonalTradingBot.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string pythonExecutable,
        string scriptPath,
        string connectionString)
    {
        services.AddSingleton(
            new YahooFinanceProcessClient(
                pythonExecutable,
                scriptPath));

        services.AddScoped<
            IMarketDataProvider,
            YahooFinanceProvider>();

        services.AddDbContext<TradingDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<
            IInstrumentRepository,
            InstrumentRepository>();

        services.AddScoped<
            IPriceBarRepository,
            PriceBarRepository>();

        services.AddScoped<
            IPositionRepository,
            PositionRepository>();

        services.AddScoped<
            ITradingAccountRepository,
            TradingAccountRepository>();

        services.AddScoped<
            ITransactionRepository,
            TransactionRepository>();

        services.AddScoped<
            ITradingUnitOfWork,
            TradingUnitOfWork>();

        services.AddSingleton<TradingConfiguration>();
        services.AddSingleton<TrendPullbackStrategy>();
        services.AddScoped<BacktestService>();
        services.AddScoped<BuyAndHoldBacktestService>();
        services.AddScoped<TradingAccountService>();
        services.AddScoped<TradingService>();

        return services;
    }
}