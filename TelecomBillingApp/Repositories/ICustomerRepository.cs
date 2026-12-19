using TelecomBillingApp.Models;

namespace TelecomBillingApp.Repositories;

public interface ICustomerRepository
{
    Task AddAsync(Customer customer);
    Task<Customer?> GetByNameAsync(string name);
    Task UpdateAsync(Customer customer);
}
