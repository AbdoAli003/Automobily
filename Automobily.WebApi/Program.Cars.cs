using Automobily.Contracts;
using Automobily.Entities;
using Automobily.WebApi.Repositories;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
static partial class Program
{
    internal static async Task MapCars(this WebApplication app)
    {
        app.MapGet(pattern: "/cars", handler: async (ICarRepository repo) =>
        {
            return await repo.GetCarsAsync();
        });

        app.MapGet(pattern: "cars/search",
            handler: async (ICarRepository repo, int brandId, int? modelId, string? year) =>
            {
                return (await repo.GetCarsAsync(brandId, modelId, year));
            });

        app.MapGet(pattern: "cars/{carId}",
        handler: async (ICarRepository repo, string carId) =>
        {
            return (await repo.GetCarAsync(carId));
        });

        app.MapGet(pattern: "cars/mine",
        handler: async (ClaimsPrincipal user, ICarRepository repo) =>
        {
            var sellerId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if (sellerId is null) return Results.Unauthorized();

            return Results.Ok(await repo.GetCarsBySellerIdAsync(sellerId));
        }).RequireAuthorization();

        app.MapPost(pattern: "/cars",
        handler: async (ClaimsPrincipal user, ICarRepository repo, CarCreateRequest request) =>

        {
            var sellerId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if (sellerId is null)
                return Results.NotFound();

            var errors = new List<ValidationResult>();
            if (!Validator.TryValidateObject(request, new ValidationContext(request), errors, validateAllProperties: true))
            {
                return Results.BadRequest(errors.Select(e => e.ErrorMessage));
            }

            var carId = await repo.AddCarAsync(request, sellerId);
            return Results.Created($"/cars/{carId}", new CarCreatedResponse(carId));
        }).RequireAuthorization();

        app.MapPost(pattern: "/cars/{carId}/sold",
        handler: async (ClaimsPrincipal user, ICarRepository repo, string carId) =>

        {
            var sellerId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if (sellerId is null)
                return Results.Unauthorized();

            var updated = await repo.MarkAsSoldAsync(carId, sellerId);
            return updated ? Results.NoContent() : Results.NotFound();

        }).RequireAuthorization();

        app.MapPost(pattern: "/cars/{carId}/renew",
        handler: async (ClaimsPrincipal user, ICarRepository repo, string carId) =>

        {
            var sellerId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if (sellerId is null)
                return Results.Unauthorized();

            var renewed = await repo.RenewCarAsync(carId, sellerId);
            return renewed ? Results.NoContent() : Results.NotFound();

        }).RequireAuthorization();


    }
}