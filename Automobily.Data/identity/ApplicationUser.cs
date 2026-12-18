using Microsoft.AspNetCore.Identity;
using Automobily.Contracts.Authentication;

namespace Automobily.Data.Identity;

public class ApplicationUser : IdentityUser
{
   public RegistrationMethod RegistrationMethod { get; set; }
}


