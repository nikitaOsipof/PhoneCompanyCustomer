using System;
using System.Text;

interface /*class*/ TariffPlan
{
    public /*abstract*/ decimal CalculateCallCost(string callType, int minutes);
}

class PerMinutePlan : TariffPlan
{
    public /*override*/ decimal CalculateCallCost(string callType, int minutes)
    {
        return callType == "городской" ? 5m * minutes : 1m * minutes;
    }
}

class CheaperAfter10Minutes : TariffPlan
{
    public /*override*/ decimal CalculateCallCost(string callType, int minutes)
    {
        if (callType != "городской")
            return 1m * minutes;

        if (minutes <= 10)
            return 5m * minutes;

        int paidMinutes = 10 + (minutes - 10) / 2 + (minutes - 10) % 2;
        return 5m * paidMinutes;
    }
}

class CheaperBefore5Minutes : TariffPlan
{
    public /*override*/ decimal CalculateCallCost(string callType, int minutes)
    {
        decimal rate = callType == "городской" ? 5m : 1m;
        if (minutes <= 5)
            return rate * minutes * 0.5m;
        else
            return rate * 5 * 0.5m + rate * (minutes - 5) * 2;
    }
}

class Customer
{
    public string Name { get; set; }
    public decimal Balance { get; private set; }
    public TariffPlan Plan { get; private set; }

    public Customer(string name, TariffPlan plan)
    {
        Name = name;
        Plan = plan;
        Balance = 0;
    }

    public void RecordPayment(decimal amount)
    {
        Balance += amount;
        Console.WriteLine($"{Name} пополнил счёт на {amount} руб. Новый баланс: {Balance} руб.");
    }

    public void RecordCall(string callType, int minutes)
    {
        decimal cost = Plan.CalculateCallCost(callType, minutes);
        if (cost > Balance)
        {
            Console.WriteLine($"{Name}: Недостаточно средств для звонка. Стоимость: {cost} руб., Баланс: {Balance} руб.");
        }
        else
        {
            Balance -= cost;
            Console.WriteLine($"{Name} совершил {callType} звонок на {minutes} мин. Стоимость: {cost} руб. Остаток: {Balance} руб.");
        }
    }

    public void ChangeTariffPlan(TariffPlan tp)
    {
        if (Balance > 0)
        {
            Plan = tp;
        }
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Customer anna = new Customer("Анна", new PerMinutePlan());
        anna.RecordPayment(100);
        anna.RecordCall("городской", 8);
        
        Customer ivan = new Customer("Иван", new CheaperAfter10Minutes());
        ivan.RecordPayment(100);
        ivan.RecordCall("городской", 15);

        Customer olga = new Customer("Ольга", new CheaperBefore5Minutes());
        olga.RecordPayment(50);
        olga.RecordCall("мобильный", 7);

        //  olga.Plan = new PerMinutePlan(); // смена тарифа - нет доступа
        olga.ChangeTariffPlan(new PerMinutePlan()); // смена тарифа - есть доступ
        olga.RecordCall("мобильный", 7);

    }
}
