using Automobily.Entities;
using Automobily.Data;
using Automobily.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace Automobily.WebApi.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly AutomobilyDbContext _db;
    public CustomerRepository(AutomobilyDbContext db)
    {
        _db = db;
    }
    public async Task<Customer?> GetCustomerAsync(string id)
    {
        return await _db.Customers.FirstOrDefaultAsync(c => c.CustomerId == id);

    }
    public async Task CreateCustomerAsync(Customer customer)
    {
        await _db.Customers.AddAsync(customer);
        await _db.SaveChangesAsync();
    }
}
