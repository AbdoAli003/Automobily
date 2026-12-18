using Automobily.Entities;

namespace Automobily.WebApi.Repositories;

public interface ICustomerRepository
{
    Task<Customer?> GetCustomerAsync(string id);
    Task CreateCustomerAsync(Customer customer);
}
