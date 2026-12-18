using Automobily.WebApi.Repositories;
using Automobily.Entities;
using Automobily.WebApi.Services;
using Automobily.Contracts.Authentication;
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



    }
}