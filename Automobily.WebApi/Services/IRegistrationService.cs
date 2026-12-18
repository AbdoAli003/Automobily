using Automobily.Contracts.Authentication;
using Microsoft.AspNetCore.Identity;

namespace Automobily.WebApi.Services;

public interface IRegistrationService
{
    Task<IdentityResult> RegisterAsync(RegisterRequest registerRequest);
}
