namespace TelecomBillingApp.Models;

public enum TransactionType
{
    Deposit,
    Charge
}

public class Transaction
{
    public DateTime Timestamp { get; }
    public TransactionType Type { get; }
    public decimal Amount { get; }
    public string Description { get; }

    public Transaction(TransactionType type, decimal amount, string description)
    {
        Timestamp = DateTime.Now;
        Type = type;
        Amount = amount;
        Description = description;
    }
}
