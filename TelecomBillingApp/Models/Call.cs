namespace TelecomBillingApp.Models;

public class Call
{
    public CallType Type { get; }
    public int DurationMinutes { get; }
    public decimal Cost { get; }
    public DateTime Timestamp { get; }

    public Call(CallType type, int durationMinutes, decimal cost)
    {
        Type = type;
        DurationMinutes = durationMinutes;
        Cost = cost;
        Timestamp = DateTime.Now;
    }
}
