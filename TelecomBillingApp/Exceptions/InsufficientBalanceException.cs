namespace TelecomBillingApp.Exceptions;

public class InsufficientBalanceException : Exception
{
    public decimal CurrentBalance { get; }
    public decimal RequiredAmount { get; }

    public InsufficientBalanceException(decimal currentBalance, decimal requiredAmount)
        : base($"Недостаточно средств. На балансе: {currentBalance:C}, требуется: {requiredAmount:C}.")
    {
        CurrentBalance = currentBalance;
        RequiredAmount = requiredAmount;
    }
}

