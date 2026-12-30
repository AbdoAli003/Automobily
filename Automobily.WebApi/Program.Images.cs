using Automobily.WebApi.Repositories;
using Automobily.Entities;
using Microsoft.AspNetCore.Components.Forms;
using System.Security.Claims;
static partial class Program
{
    internal static void MapImages(this WebApplication app)
    {
        app.MapGet(pattern: "images/{carId}", handler: async (IImageRepository repo, string carId) =>
        {
            return await repo.GetCarImagesUrlAsync(carId);
        });

        app.MapPost(pattern: "images/{carId}", handler: async (ClaimsPrincipal user, IFormFileCollection files, IImageRepository repo, string carId) =>
        {
            var sellerId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if (sellerId is null) return Results.Unauthorized();

            if (files.Count is 0 or > 8)
                return Results.BadRequest("Number of images must be between 1 and 8.");

            string[] allowed = [".jpg", ".jpeg", ".png", ".webp"];
            if (files.Any(f => f.Length > 5 * 1024 * 1024
            || !allowed.Contains(Path.GetExtension(f.FileName).ToLowerInvariant())))
                return Results.BadRequest("Image must be jpg, jpeg, png or webp and less than 5 MB");

            var added = await repo.AddCarImagesAsync(carId, sellerId, files);
            return added ? Results.Ok() : Results.NotFound();
        }).RequireAuthorization().DisableAntiforgery();

    }
}