using PersonalTradingBot.Infrastructure;
using PersonalTradingBot.Worker;

var builder = Host.CreateApplicationBuilder(args);

var pythonExecutable =
    builder.Configuration["MarketData:PythonExecutable"]
    ?? throw new InvalidOperationException(
        "MarketData:PythonExecutable is missing.");

var scriptPath =
    builder.Configuration["MarketData:ScriptPath"]
    ?? throw new InvalidOperationException(
        "MarketData:ScriptPath is missing.");

var connectionString =
    builder.Configuration.GetConnectionString("TradingDb")
    ?? throw new InvalidOperationException(
        "ConnectionStrings:TradingDb is missing.");

var contentRoot = builder.Environment.ContentRootPath;

pythonExecutable = Path.GetFullPath(
    Path.Combine(contentRoot, pythonExecutable));

scriptPath = Path.GetFullPath(
    Path.Combine(contentRoot, scriptPath));

builder.Services.AddInfrastructure(
    pythonExecutable,
    scriptPath,
    connectionString);

builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();