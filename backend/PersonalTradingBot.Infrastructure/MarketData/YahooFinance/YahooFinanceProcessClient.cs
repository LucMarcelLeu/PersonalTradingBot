using System.Diagnostics;
using System.Text.Json;
using PersonalTradingBot.Application.DTOs;

namespace PersonalTradingBot.Infrastructure.MarketData.YahooFinance;

public class YahooFinanceProcessClient
{
    private readonly string _pythonExecutable;
    private readonly string _scriptPath;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public YahooFinanceProcessClient(
        string pythonExecutable,
        string scriptPath)
    {
        _pythonExecutable = pythonExecutable;
        _scriptPath = scriptPath;
    }


    public async Task<IReadOnlyList<DailyPriceData>> GetDailyPricesAsync(
        string symbol,
        DateOnly from,
        DateOnly to,
        CancellationToken cancellationToken = default)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = _pythonExecutable,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        startInfo.ArgumentList.Add(_scriptPath);
        startInfo.ArgumentList.Add(symbol);
        startInfo.ArgumentList.Add(from.ToString("yyyy-MM-dd"));
        startInfo.ArgumentList.Add(to.ToString("yyyy-MM-dd"));

        using var process = new Process
        {
            StartInfo = startInfo
        };

        process.Start();

        var outputTask = process.StandardOutput.ReadToEndAsync(
            cancellationToken);

        var errorTask = process.StandardError.ReadToEndAsync(
            cancellationToken);

        await process.WaitForExitAsync(cancellationToken);

        var output = await outputTask;
        var error = await errorTask;

        if (process.ExitCode != 0)
        {
            throw new InvalidOperationException(
                $"Yahoo Finance request failed: {error}");
        }

        var prices = JsonSerializer.Deserialize<List<DailyPriceData>>(
            output,
            JsonOptions);

        return prices ?? [];
    }
}