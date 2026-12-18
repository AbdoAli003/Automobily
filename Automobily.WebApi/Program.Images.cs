using Automobily.WebApi.Repositories;
using Automobily.Entities;
static partial class Program
{
    internal static void MapImages(this WebApplication app)
    {
        app.MapGet(pattern: "images/{carId}", handler: async (IImageRepository repo, string carId) =>
        {
            return await repo.GetCarImagesUrlAsync(carId);
        });

    }
}