using PersonalTradingBot.Application.Configuration;

namespace PersonalTradingBot.Tests;

public class TradingConfigurationTests
{
    [Fact]
    public void Validate_DoesNotThrow_WhenConfigurationIsValid()
    {
        var configuration = new TradingConfiguration();

        TradingConfigurationValidator.Validate(configuration);
    }

    [Fact]
    public void Validate_Throws_WhenInitialCapitalIsZero()
    {
        var configuration = new TradingConfiguration
        {
            InitialCapital = 0
        };

        Assert.Throws<ArgumentException>(() =>
            TradingConfigurationValidator.Validate(configuration));
    }

    [Fact]
    public void Validate_Throws_WhenRiskPerTradeExceedsFivePercent()
    {
        var configuration = new TradingConfiguration
        {
            RiskPerTrade = 0.06m
        };

        Assert.Throws<ArgumentException>(() =>
            TradingConfigurationValidator.Validate(configuration));
    }

    [Fact]
    public void Validate_Throws_WhenLongSmaIsNotGreaterThanShortSma()
    {
        var configuration = new TradingConfiguration
        {
            ShortSmaPeriod = 200,
            LongSmaPeriod = 50
        };

        Assert.Throws<ArgumentException>(() =>
            TradingConfigurationValidator.Validate(configuration));
    }
}