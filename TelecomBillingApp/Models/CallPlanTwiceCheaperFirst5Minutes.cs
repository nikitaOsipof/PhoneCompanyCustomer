namespace TelecomBillingApp.Models;

public class CallPlanTwiceCheaperFirst5Minutes : TariffPlan
{
    public int LimitCheap { get; }

    public CallPlanTwiceCheaperFirst5Minutes(int limitCheap)
    {
        Name = $"Плати меньше до {limitCheap} мин.";
        LimitCheap = limitCheap;
    }

    public override decimal CalculateCost(CallType callType, int minutes)
    {
        ValidateMinutes(minutes);

        int cheapMinutes = Math.Min(minutes, LimitCheap);
        int expensiveMinutes = Math.Max(0, minutes - LimitCheap);

        // Сохранена ваша формула расчета тарифицируемых минут (используем decimal для точности)
        decimal effectiveMinutes = (cheapMinutes / 2m) + (expensiveMinutes * 2m);
        return effectiveMinutes * GetBaseRate(callType);
    }
}
