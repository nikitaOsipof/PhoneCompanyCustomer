namespace TelecomBillingApp.Models;

public abstract class TariffPlan
{
    public string Name { get; protected set; } = "Абстрактный тариф";

    // Базовый тариф по типу звонка
    protected decimal GetBaseRate(CallType callType) => callType switch
    {
        CallType.City => 5m,   // 'Г'
        CallType.Mobile => 1m, // 'М'
        _ => throw new ArgumentOutOfRangeException(nameof(callType), "Неизвестный тип звонка")
    };

    protected void ValidateMinutes(int minutes)
    {
        if (minutes < 0)
            throw new ArgumentException("Длительность звонка не может быть отрицательной.", nameof(minutes));

        if (minutes > 1000)
            throw new ArgumentOutOfRangeException(nameof(minutes), "Выход за пределы допустимой длительности (макс. 1000 мин).");
    }

    public abstract decimal CalculateCost(CallType callType, int minutes);
}
