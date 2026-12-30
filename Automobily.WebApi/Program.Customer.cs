using Automobily.WebApi.Repositories;
using Automobily.Entities;
using Automobily.WebApi.Services;
using Automobily.Contracts.Authentication;
using System.Security.Claims;
static partial class Program
{
    internal static void MapCustomer(this WebApplication app)
    {
        app.MapGet(pattern: "/customer/{id}", handler: async (ICustomerRepository repo, string id) =>
        {
            return await repo.GetCustomerAsync(id);
        });

        app.MapPost(pattern: "/customer/register", handler: async (IRegistrationService registrationService, RegisterRequest request) =>
        {
            var result = await registrationService.RegisterAsync(request);
            if (!result.Succeeded)
            {
                return Results.BadRequest(result.Errors);
            }

            return Results.Ok();
        });

        app.MapGet(pattern: "/customer/me", handler: async (ClaimsPrincipal user, ICustomerRepository repo) =>
        {
            var id = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if (id is null) return Results.Unauthorized();

            var customer = await repo.GetCustomerAsync(id);
            if (customer is null)
                return Results.NotFound();
            return Results.Ok(new CustomerMeResponse(customer.CustomerId, customer.CustomerName));
        }).RequireAuthorization();

    }
}