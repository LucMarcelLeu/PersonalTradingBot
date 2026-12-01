namespace PersonalTradingBot.Application.Configuration;

public class TradingConfiguration
{
    public decimal InitialCapital { get; set; } = 10000m;

    public decimal RiskPerTrade { get; set; } = 0.005m;

    public int MaxOpenPositions { get; set; } = 5;

    public decimal AtrStopMultiplier { get; set; } = 2m;

    public int RsiPeriod { get; set; } = 14;

    public int AtrPeriod { get; set; } = 14;

    public decimal RsiEntryThreshold { get; set; } = 40m;

    public int ShortSmaPeriod { get; set; } = 50;

    public int LongSmaPeriod { get; set; } = 200;
}