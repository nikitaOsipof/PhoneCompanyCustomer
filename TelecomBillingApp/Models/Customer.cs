using TelecomBillingApp.Exceptions;

namespace TelecomBillingApp.Models;

public class Customer
{
    public string Name { get; }
    public decimal Balance { get; private set; }
    public TariffPlan Plan { get; private set; }
    public List<Call> CallHistory { get; } = new();
    public List<Transaction> Transactions { get; } = new();

    public Customer(string name, decimal balance = 100m, TariffPlan? callPlan = null)
    {
        Name = name;
        Balance = balance;
        Plan = callPlan ?? new CallPlanSimple();

        if (balance > 0)
        {
            Transactions.Add(new Transaction(TransactionType.Deposit, balance, "Начальный баланс"));
        }
    }

    public void RecordPayment(decimal amountPaid)
    {
        if (amountPaid <= 0)
            throw new ArgumentException("Сумма пополнения должна быть больше нуля.", nameof(amountPaid));

        Balance += amountPaid;
        Transactions.Add(new Transaction(TransactionType.Deposit, amountPaid, "Пополнение счета"));
    }

    public void DeductBalance(decimal amount, string reason)
    {
        if (amount < 0)
            throw new ArgumentException("Сумма списания не может быть отрицательной.", nameof(amount));

        if (Balance < amount)
            throw new InsufficientBalanceException(Balance, amount);

        Balance -= amount;
        if (amount > 0)
        {
            Transactions.Add(new Transaction(TransactionType.Charge, amount, reason));
        }
    }

    public void AddCall(Call call)
    {
        CallHistory.Add(call);
    }

    public void ChangeCallPlan(TariffPlan newPlan)
    {
        Plan = newPlan ?? throw new ArgumentNullException(nameof(newPlan));
    }

    public override string ToString() => $"Клиент: {Name} | Тариф: {Plan.Name} | Баланс: {Balance:C}";
}
