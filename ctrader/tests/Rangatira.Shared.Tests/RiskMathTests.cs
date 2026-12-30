using Rangatira.Shared;
using Xunit;

namespace Rangatira.Shared.Tests;

public class RiskMathTests
{
    public static TheoryData<double, double, double, double, double> VolumeCases => new()
    {
        // equity, riskPercent, stopLossPips, pipValuePerUnit, ожидаемый объём (юниты)
        { 10_000, 1.0, 50, 0.1, 20 },
        {  5_000, 2.0, 25, 0.2, 20 },
        { 10_000, 0.5, 100, 0.01, 50 },
        { 25_000, 0.2, 10, 0.5, 10 },
    };

    [Theory]
    [MemberData(nameof(VolumeCases))]
    public void VolumeForRisk_ComputesUnits(
        double equity, double riskPercent, double stopLossPips, double pipValue, double expected)
    {
        var volume = RiskMath.VolumeForRisk(equity, riskPercent, stopLossPips, pipValue);
        Assert.Equal(expected, volume, 9);
    }

    [Theory]
    [InlineData(0.0, 1.0, 50, 0.1)]      // нулевой капитал
    [InlineData(-100.0, 1.0, 50, 0.1)]   // отрицательный капитал
    [InlineData(10_000, 0.0, 50, 0.1)]   // нулевой риск
    [InlineData(10_000, 101.0, 50, 0.1)] // риск больше 100%
    [InlineData(10_000, 1.0, 0.0, 0.1)]  // нулевой стоп
    [InlineData(10_000, 1.0, 50, 0.0)]   // нулевая стоимость пипа
    public void VolumeForRisk_RejectsInvalidArguments(
        double equity, double riskPercent, double stopLossPips, double pipValue)
    {
        Assert.ThrowsAny<ArgumentException>(
            () => RiskMath.VolumeForRisk(equity, riskPercent, stopLossPips, pipValue));
    }

    [Fact]
    public void PipsFromPriceDistance_Converts()
    {
        Assert.Equal(50, RiskMath.PipsFromPriceDistance(0.0050, 0.0001), 9);
    }

    [Fact]
    public void PriceFromPips_IsInverseOfPipsFromPriceDistance()
    {
        const double pipSize = 0.0001;
        var price = RiskMath.PriceFromPips(37.5, pipSize);
        Assert.Equal(37.5, RiskMath.PipsFromPriceDistance(price, pipSize), 9);
    }

    [Fact]
    public void PriceFromPips_Converts()
    {
        Assert.Equal(0.00375, RiskMath.PriceFromPips(37.5, 0.0001), 9);
    }
}
