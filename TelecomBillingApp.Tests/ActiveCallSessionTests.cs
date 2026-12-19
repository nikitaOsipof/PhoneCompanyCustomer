using TelecomBillingApp.Models;
using TelecomBillingApp.Repositories;
using TelecomBillingApp.Services;
using Xunit;

namespace TelecomBillingApp.Tests;

public class ActiveCallSessionTests
{
    [Fact]
    public async Task DisposeAsync_WhenExceptionOccursDuringCall_StillChargesCustomer()
    {
        var repository = new InMemoryCustomerRepository();
        var billingService = new BillingService(repository);
        var customer = new Customer("Алексей", balance: 100m);
        await repository.AddAsync(customer);

        await Assert.ThrowsAsync<InvalidOperationException>(async () =>
        {
            await using (var session = new ActiveCallSession("Алексей", billingService, pricePerSecond: 1.0m))
            {
                await Task.Delay(1100); // Имитация разговора ~1 сек.
                throw new InvalidOperationException("Потеря сигнала");
            }
        });

        var updated = await repository.GetByNameAsync("Алексей");
        Assert.NotNull(updated);
        Assert.True(updated.Balance < 100m); // Средства списаны
        Assert.Contains(updated.Transactions, t => t.Description.Contains("Защищенная линия АТС"));
    }
}
