using TelecomBillingApp.Exceptions;
using TelecomBillingApp.Models;
using TelecomBillingApp.Repositories;
using TelecomBillingApp.Services;
using Xunit;

namespace TelecomBillingApp.Tests;

public class BillingServiceTests
{
    private readonly ICustomerRepository _repository;
    private readonly IBillingService _billingService;

    public BillingServiceTests()
    {
        _repository = new InMemoryCustomerRepository();
        _billingService = new BillingService(_repository);
    }

    [Fact]
    public async Task ProcessCallAsync_SufficientBalance_DeductsBalanceAndRecordsTransaction()
    {
        var customer = new Customer("Иван", balance: 100m, new CallPlanSimple());
        await _repository.AddAsync(customer);

        await _billingService.ProcessCallAsync("Иван", CallType.City, 10); // 10 * 5 = 50 руб.

        var updated = await _repository.GetByNameAsync("Иван");
        Assert.NotNull(updated);
        Assert.Equal(50m, updated.Balance);
        Assert.Single(updated.CallHistory);
        Assert.Equal(2, updated.Transactions.Count); // Начальный депозит + списание
        Assert.Equal(TransactionType.Charge, updated.Transactions.Last().Type);
    }

    [Fact]
    public async Task ProcessCallAsync_InsufficientBalance_ThrowsAndDoesNotChangeBalance()
    {
        var customer = new Customer("Алина", balance: 20m, new CallPlanSimple());
        await _repository.AddAsync(customer);

        // Требуется 50 руб., на счете 20 руб.
        var ex = await Assert.ThrowsAsync<InsufficientBalanceException>(
            () => _billingService.ProcessCallAsync("Алина", CallType.City, 10));

        Assert.Equal(20m, ex.CurrentBalance);
        Assert.Equal(50m, ex.RequiredAmount);

        // Баланс и история звонков не должны измениться
        var unchanged = await _repository.GetByNameAsync("Алина");
        Assert.Equal(20m, unchanged!.Balance);
        Assert.Empty(unchanged.CallHistory);
    }

    [Fact]
    public async Task DepositAsync_IncreasesBalanceAndAddsDepositTransaction()
    {
        var customer = new Customer("Елена", balance: 10m);
        await _repository.AddAsync(customer);

        await _billingService.DepositAsync("Елена", 90m);

        var updated = await _repository.GetByNameAsync("Елена");
        Assert.Equal(100m, updated!.Balance);
        Assert.Equal(TransactionType.Deposit, updated.Transactions.Last().Type);
        Assert.Equal(90m, updated.Transactions.Last().Amount);
    }

    [Fact]
    public async Task ProcessCallAsync_ConcurrentCalls_PreventsRaceConditionAndNegativeBalance()
    {
        // На балансе 50 руб. Каждый звонок стоит 30 руб. (6 мин * 5 руб.)
        var customer = new Customer("Петр", balance: 50m, new CallPlanSimple());
        await _repository.AddAsync(customer);

        // Запускаем 5 параллельных звонков одновременно
        var tasks = Enumerable.Range(0, 5)
            .Select(_ => _billingService.ProcessCallAsync("Петр", CallType.City, 6))
            .ToArray();

        // Ожидаем завершения всех задач (4 из них должны упасть с InsufficientBalanceException)
        var exceptions = new List<Exception>();
        foreach (var task in tasks)
        {
            try
            {
                await task;
            }
            catch (InsufficientBalanceException ex)
            {
                exceptions.Add(ex);
            }
        }

        var resultCustomer = await _repository.GetByNameAsync("Петр");

        // Успешно пройти должен строго 1 звонок, 4 отклонены, остаток ровно 20 руб.
        Assert.Equal(4, exceptions.Count);
        Assert.Equal(20m, resultCustomer!.Balance);
        Assert.Single(resultCustomer.CallHistory);
    }
}
