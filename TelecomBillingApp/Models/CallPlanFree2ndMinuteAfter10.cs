namespace TelecomBillingApp.Models;

public class CallPlanFree2ndMinuteAfter10 : TariffPlan
{
    private const int StandardMinute = 10;
    private const int CallRate = 2;

    public CallPlanFree2ndMinuteAfter10()
    {
        Name = "После 10 минут каждая вторая минута бесплатно";
    }

    public override decimal CalculateCost(CallType callType, int minutes)
    {
        ValidateMinutes(minutes);

        int bonusMinutes = minutes > StandardMinute
            ? (minutes - StandardMinute) / CallRate
            : 0;

        int billableMinutes = minutes - bonusMinutes;
        return billableMinutes * GetBaseRate(callType);
    }
}
