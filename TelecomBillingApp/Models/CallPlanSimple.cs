namespace TelecomBillingApp.Models;

public class CallPlanSimple : TariffPlan
{
    public CallPlanSimple()
    {
        Name = "Простой повременный";
    }

    public override decimal CalculateCost(CallType callType, int minutes)
    {
        ValidateMinutes(minutes);
        return minutes * GetBaseRate(callType);
    }
}
