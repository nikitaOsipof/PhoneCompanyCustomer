using System.Collections.Concurrent;
using TelecomBillingApp.Exceptions;
using TelecomBillingApp.Models;
using TelecomBillingApp.Repositories;

namespace TelecomBillingApp.Services;

public class BillingService : IBillingService
{
    private readonly ICustomerRepository _repository;
    private readonly ConcurrentDictionary<string, SemaphoreSlim> _customerLocks = new();

    public BillingService(ICustomerRepository repository)
    {
        _repository = repository;
    }

    public async Task DepositAsync(string customerName, decimal amount)
    {
        var semaphore = GetLock(customerName);
        await semaphore.WaitAsync();
        try
        {
            var customer = await GetRequiredCustomerAsync(customerName);
            customer.RecordPayment(amount);
            await _repository.UpdateAsync(customer);

            Console.WriteLine($"[Пополнение] {customer.Name}: +{amount:C}. Баланс: {customer.Balance:C}");
        }
        finally
        {
            semaphore.Release();
        }
    }

    public async Task ProcessCallAsync(string customerName, CallType callType, int minutes)
    {
        var semaphore = GetLock(customerName);
        await semaphore.WaitAsync();
        try
        {
            var customer = await GetRequiredCustomerAsync(customerName);

            // 1. Считаем стоимость по текущему тарифу (внутри валидируются минуты)
            decimal cost = customer.Plan.CalculateCost(callType, minutes);

            // 2. Проверяем достаточность средств ДО списания (бросит InsufficientBalanceException при нехватке)
            if (customer.Balance < cost)
                throw new InsufficientBalanceException(customer.Balance, cost);

            // 3. Списываем средства и фиксируем звонок
            string typeName = callType == CallType.City ? "Городской" : "Мобильный";
            customer.DeductBalance(cost, $"{typeName} звонок ({minutes} мин., тариф «{customer.Plan.Name}»)");
            customer.AddCall(new Call(callType, minutes, cost));

            await _repository.UpdateAsync(customer);
            Console.WriteLine($"[Звонок] {customer.Name} ({typeName}, {minutes} мин.): -{cost:C}. Остаток: {customer.Balance:C}");
        }
        finally
        {
            semaphore.Release();
        }
    }

    public async Task ChangePlanAsync(string customerName, TariffPlan newPlan)
    {
        var semaphore = GetLock(customerName);
        await semaphore.WaitAsync();
        try
        {
            var customer = await GetRequiredCustomerAsync(customerName);
            customer.ChangeCallPlan(newPlan);
            await _repository.UpdateAsync(customer);

            Console.WriteLine($"[Тариф] {customer.Name} переведен на тариф «{newPlan.Name}»");
        }
        finally
        {
            semaphore.Release();
        }
    }

    public async Task PrintStatementAsync(string customerName)
    {
        var semaphore = GetLock(customerName);
        await semaphore.WaitAsync();
        try
        {
            var customer = await GetRequiredCustomerAsync(customerName);
            Console.WriteLine($"\n=== Выписка: {customer} ===");
            foreach (var tx in customer.Transactions)
            {
                string sign = tx.Type == TransactionType.Deposit ? "+" : "-";
                Console.WriteLine($"  [{tx.Timestamp:HH:mm:ss}] {sign}{tx.Amount:C} — {tx.Description}");
            }
            Console.WriteLine("=========================================\n");
        }
        finally
        {
            semaphore.Release();
        }
    }

    private SemaphoreSlim GetLock(string customerName) =>
        _customerLocks.GetOrAdd(customerName, _ => new SemaphoreSlim(1, 1));

    private async Task<Customer> GetRequiredCustomerAsync(string customerName)
    {
        var customer = await _repository.GetByNameAsync(customerName);
        return customer ?? throw new KeyNotFoundException($"Клиент '{customerName}' не найден.");
    }

    public async Task<decimal> ProcessTimedSessionAsync(string customerName, long secondsUsed, decimal pricePerSecond)
    {
        var semaphore = GetLock(customerName);
        await semaphore.WaitAsync();
        try
        {
            var customer = await GetRequiredCustomerAsync(customerName);
            decimal totalCost = secondsUsed * pricePerSecond;

            // Списываем доступный остаток, если разговор прервался по исчерпании баланса
            decimal actualCharge = Math.Min(customer.Balance, totalCost);
            if (actualCharge > 0)
            {
                customer.DeductBalance(actualCharge, $"Защищенная линия АТС ({secondsUsed} сек.)");
                await _repository.UpdateAsync(customer);
            }

            return actualCharge;
        }
        finally
        {
            semaphore.Release();
        }
    }

}
