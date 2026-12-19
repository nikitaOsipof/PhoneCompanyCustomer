using System.Collections.Concurrent;
using TelecomBillingApp.Models;

namespace TelecomBillingApp.Repositories;

public class InMemoryCustomerRepository : ICustomerRepository
{
    private readonly ConcurrentDictionary<string, Customer> _storage = new();

    public Task AddAsync(Customer customer)
    {
        if (!_storage.TryAdd(customer.Name, customer))
            throw new InvalidOperationException($"Клиент '{customer.Name}' уже зарегистрирован.");

        return Task.CompletedTask;
    }

    public Task<Customer?> GetByNameAsync(string name)
    {
        _storage.TryGetValue(name, out var customer);
        return Task.FromResult(customer);
    }

    public Task UpdateAsync(Customer customer)
    {
        _storage[customer.Name] = customer;
        return Task.CompletedTask;
    }
}
