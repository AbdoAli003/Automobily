using Automobily.Data;
using Automobily.Data.Identity;
using Automobily.WebApi.Repositories;
using Microsoft.AspNetCore.Identity;
using Automobily.Contracts.Authentication;
using Automobily.Entities;

namespace Automobily.WebApi.Services;

public class RegistrationService : IRegistrationService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ICustomerRepository _customerRepository;
    private readonly AutomobilyDbContext _db;

    public RegistrationService(
        UserManager<ApplicationUser> userManager,
        ICustomerRepository customerRepository,
        AutomobilyDbContext db)
    {
        _userManager = userManager;
        _customerRepository = customerRepository;
        _db = db;
    }
    public async Task<IdentityResult> RegisterAsync(RegisterRequest registerRequest)
    {

        bool validRegistration;

        switch (registerRequest.RegistrationMethod)
        {
            case RegistrationMethod.Email:
                validRegistration = !string.IsNullOrWhiteSpace(registerRequest.Email);
                break;
            case RegistrationMethod.Phone:
                validRegistration = !string.IsNullOrWhiteSpace(registerRequest.Phone);
                break;
            default:
                validRegistration = false;
                break;
        }

        if (!validRegistration)
        {
            return IdentityResult.Failed(new IdentityError
            {
                Description = "Invalid registration method or missing required contact information."
            });
        }

        string userName;

        switch (registerRequest.RegistrationMethod)
        {
            case RegistrationMethod.Email:
                userName = registerRequest.Email!.Trim();
                break;
            case RegistrationMethod.Phone:
                userName = registerRequest.Phone!.Trim();
                break;
            default:
                throw new InvalidOperationException();
        }

        ApplicationUser user = new ApplicationUser
        {
            UserName = userName,
            RegistrationMethod = registerRequest.RegistrationMethod,
            Email = registerRequest.Email?.Trim(),
            PhoneNumber = registerRequest.Phone?.Trim(),
        };

        await using var transaction = await _db.Database.BeginTransactionAsync();

        var identityResult = await _userManager.CreateAsync(user, registerRequest.Password);

        if (!identityResult.Succeeded)
        {
            await transaction.RollbackAsync();
            return identityResult;
        }

        try
        {
            Customer customer = new Customer
            {
                CustomerId = user.Id,
                CustomerName = registerRequest.CustomerName,
                CustomerCity = registerRequest.CustomerCity,
                Phone = string.IsNullOrWhiteSpace(registerRequest.Phone) ? "غير محدد" : registerRequest.Phone.Trim()

            };

            await _customerRepository.CreateCustomerAsync(customer);
            await transaction.CommitAsync();

            return IdentityResult.Success;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

}
