using TelecomBillingApp.Models;
using Xunit;

namespace TelecomBillingApp.Tests;

public class TariffPlanTests
{
    [Theory]
    [InlineData(CallType.City, 10, 50)]   // 10 мин * 5 руб = 50
    [InlineData(CallType.Mobile, 15, 15)] // 15 мин * 1 руб = 15
    [InlineData(CallType.City, 0, 0)]     // 0 мин = 0
    public void CallPlanSimple_CalculatesCorrectCost(CallType type, int minutes, decimal expected)
    {
        var plan = new CallPlanSimple();

        decimal actual = plan.CalculateCost(type, minutes);

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(CallType.City, 10, 50)]   // До 10 мин бонусов нет: 10 * 5 = 50
    [InlineData(CallType.City, 20, 75)]   // 10 обычных + (10 / 2 = 5 бонусных) = 15 оплачиваемых * 5 = 75
    [InlineData(CallType.Mobile, 15, 13)] // 10 обычных + (5 / 2 = 2 бонусных) = 13 оплачиваемых * 1 = 13
    public void CallPlanFree2ndMinuteAfter10_CalculatesWithBonuses(CallType type, int minutes, decimal expected)
    {
        var plan = new CallPlanFree2ndMinuteAfter10();

        decimal actual = plan.CalculateCost(type, minutes);

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(CallType.Mobile, 10, 5)]  // В пределах лимита 20 мин: 10 / 2 * 1 = 5
    [InlineData(CallType.Mobile, 25, 20)] // 20 / 2 + 5 * 2 = 10 + 10 = 20
    public void CallPlanTwiceCheaperFirst5Minutes_CalculatesCorrectly(CallType type, int minutes, decimal expected)
    {
        var plan = new CallPlanTwiceCheaperFirst5Minutes(limitCheap: 20);

        decimal actual = plan.CalculateCost(type, minutes);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void CalculateCost_NegativeMinutes_ThrowsArgumentException()
    {
        var plan = new CallPlanSimple();

        Assert.Throws<ArgumentException>(() => plan.CalculateCost(CallType.City, -5));
    }

    [Fact]
    public void CalculateCost_Over1000Minutes_ThrowsArgumentOutOfRangeException()
    {
        var plan = new CallPlanSimple();

        Assert.Throws<ArgumentOutOfRangeException>(() => plan.CalculateCost(CallType.City, 1001));
    }
}
